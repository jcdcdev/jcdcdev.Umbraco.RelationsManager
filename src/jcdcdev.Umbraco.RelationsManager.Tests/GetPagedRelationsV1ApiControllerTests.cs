using jcdcdev.Umbraco.RelationsManager.Models;
using jcdcdev.Umbraco.RelationsManager.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.Entities;
using Umbraco.Cms.Core.Services;

namespace jcdcdev.Umbraco.RelationsManager.Tests;

public class GetPagedRelationsV1ApiControllerTests
{
    [Fact]
    public void Get_WhenRelationTypeMissing_ReturnsNoContent()
    {
        var relationService = new Mock<IRelationService>();
        var controller = new GetPagedRelationsV1ApiController(relationService.Object, NullLogger<GetPagedRelationsV1ApiController>.Instance);

        var action = controller.Get(Guid.NewGuid());

        Assert.IsType<NoContentResult>(action);
    }

    [Fact]
    public void Get_ReturnsRelationsWithPagingAndEntityMapping()
    {
        var relationTypeKey = Guid.NewGuid();
        var relationType = TestHelpers.CreateRelationType(
            id: 5,
            key: relationTypeKey,
            name: "Related Media",
            alias: "relatedMedia",
            parentObjectType: global::Umbraco.Cms.Core.Constants.ObjectTypes.Document,
            childObjectType: global::Umbraco.Cms.Core.Constants.ObjectTypes.Media).Object;
        var relation1 = TestHelpers.CreateRelation(id: 1, parentId: 10, childId: 20, relationTypeId: 5, comment: "First").Object;
        var relation2 = TestHelpers.CreateRelation(id: 2, parentId: 11, childId: 21, relationTypeId: 5, comment: "Second").Object;
        var parentEntity = TestHelpers.CreateContentEntity(10, "Parent Document").Object;
        var childEntity = TestHelpers.CreateMediaEntity(20, "Child Media").Object;

        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetRelationTypeById(relationTypeKey)).Returns(relationType);
        relationService.Setup(x => x.GetByRelationTypeId(5)).Returns([relation1, relation2]);
        relationService.Setup(x => x.GetEntitiesFromRelation(relation1)).Returns(Tuple.Create<IUmbracoEntity, IUmbracoEntity>(parentEntity, childEntity));
        relationService.Setup(x => x.GetEntitiesFromRelation(relation2)).Returns(Tuple.Create<IUmbracoEntity, IUmbracoEntity>(
            TestHelpers.CreateContentEntity(11, "Second Parent").Object,
            TestHelpers.CreateMediaEntity(21, "Second Media").Object));

        var controller = new GetPagedRelationsV1ApiController(relationService.Object, NullLogger<GetPagedRelationsV1ApiController>.Instance);

        var action = controller.Get(relationTypeKey, page: 1, take: 10);

        var ok = Assert.IsType<OkObjectResult>(action);
        var model = Assert.IsType<RelationTypeModel>(ok.Value);
        Assert.Equal(5, model.Id);
        Assert.Equal("Related Media", model.Name);
        Assert.Equal("relatedMedia", model.Alias);
        Assert.Equal("document", model.ParentEntityType);
        Assert.Equal("media", model.ChildEntityType);
        Assert.Equal(2, model.Relations.TotalItems);
        Assert.Equal(1, model.Relations.TotalPages);
        Assert.Equal(1, model.Relations.CurrentPage);
        Assert.Equal(10, model.Relations.ItemsPerPage);
        var item = Assert.Single(model.Relations.Items, x => x.Id == 1);
        Assert.Equal(10, item.ParentId);
        Assert.Equal(20, item.ChildId);
        Assert.Equal("First", item.Comment);
        Assert.Equal("Parent Document", item.ParentName);
        Assert.Equal("Child Media", item.ChildName);
        Assert.Equal("document", item.ParentEntityType);
        Assert.Equal("media", item.ChildEntityType);
        Assert.Equal("/umbraco#/content/content/edit/10", item.ParentUrl);
        Assert.Equal("/umbraco#/media/media/edit/20", item.ChildUrl);
        Assert.Equal(5, item.RelationType);
    }

    [Fact]
    public void Get_WhenTakeIsMinusOne_ReturnsAllItems()
    {
        var relationTypeKey = Guid.NewGuid();
        var relationType = TestHelpers.CreateRelationType(id: 5, key: relationTypeKey).Object;
        var relations = Enumerable.Range(1, 12)
            .Select(i => TestHelpers.CreateRelation(id: i, parentId: i, childId: i + 100).Object)
            .ToArray();
        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetRelationTypeById(relationTypeKey)).Returns(relationType);
        relationService.Setup(x => x.GetByRelationTypeId(5)).Returns(relations);
        relationService.Setup(x => x.GetEntitiesFromRelation(It.IsAny<IRelation>())).Returns<IRelation>(relation =>
            Tuple.Create<IUmbracoEntity, IUmbracoEntity>(
                TestHelpers.CreateContentEntity(relation.ParentId, "Parent").Object,
                TestHelpers.CreateContentEntity(relation.ChildId, "Child").Object));

        var controller = new GetPagedRelationsV1ApiController(relationService.Object, NullLogger<GetPagedRelationsV1ApiController>.Instance);

        var action = controller.Get(relationTypeKey, page: 1, take: -1);

        var ok = Assert.IsType<OkObjectResult>(action);
        var model = Assert.IsType<RelationTypeModel>(ok.Value);
        Assert.Equal(12, model.Relations.TotalItems);
        Assert.Equal(12, model.Relations.Items.Count());
        Assert.Equal(1, model.Relations.TotalPages);
    }

    [Fact]
    public void Get_UsesPagination()
    {
        var relationTypeKey = Guid.NewGuid();
        var relationType = TestHelpers.CreateRelationType(id: 5, key: relationTypeKey).Object;
        var relations = Enumerable.Range(1, 5)
            .Select(i => TestHelpers.CreateRelation(id: i, parentId: i, childId: i + 100).Object)
            .ToArray();
        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetRelationTypeById(relationTypeKey)).Returns(relationType);
        relationService.Setup(x => x.GetByRelationTypeId(5)).Returns(relations);
        relationService.Setup(x => x.GetEntitiesFromRelation(It.IsAny<IRelation>())).Returns<IRelation>(relation =>
            Tuple.Create<IUmbracoEntity, IUmbracoEntity>(
                TestHelpers.CreateContentEntity(relation.ParentId, "Parent").Object,
                TestHelpers.CreateContentEntity(relation.ChildId, "Child").Object));

        var controller = new GetPagedRelationsV1ApiController(relationService.Object, NullLogger<GetPagedRelationsV1ApiController>.Instance);

        var action = controller.Get(relationTypeKey, page: 2, take: 2);

        var ok = Assert.IsType<OkObjectResult>(action);
        var model = Assert.IsType<RelationTypeModel>(ok.Value);
        Assert.Equal(5, model.Relations.TotalItems);
        Assert.Equal(3, model.Relations.TotalPages);
        Assert.Equal(2, model.Relations.CurrentPage);
        Assert.Equal(2, model.Relations.ItemsPerPage);
        Assert.Equal([3, 4], model.Relations.Items.Select(x => x.Id));
    }

    [Theory]
    [InlineData("parentName", true, new[] { 3, 2, 1 })]
    [InlineData("parentName", false, new[] { 1, 2, 3 })]
    [InlineData("childName", true, new[] { 3, 2, 1 })]
    [InlineData("childName", false, new[] { 1, 2, 3 })]
    [InlineData("createDate", true, new[] { 3, 2, 1 })]
    [InlineData("createDate", false, new[] { 1, 2, 3 })]
    public void Get_SortsByRequestedColumn(string sort, bool desc, int[] expectedOrder)
    {
        var relationTypeKey = Guid.NewGuid();
        var relationType = TestHelpers.CreateRelationType(id: 5, key: relationTypeKey).Object;
        var relations = new[]
        {
            TestHelpers.CreateRelation(id: 1, parentId: 1, childId: 1, comment: "B", createDate: new DateTime(2026, 1, 1)).Object,
            TestHelpers.CreateRelation(id: 2, parentId: 2, childId: 2, comment: "A", createDate: new DateTime(2026, 1, 2)).Object,
            TestHelpers.CreateRelation(id: 3, parentId: 3, childId: 3, comment: "C", createDate: new DateTime(2026, 1, 3)).Object
        };
        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetRelationTypeById(relationTypeKey)).Returns(relationType);
        relationService.Setup(x => x.GetByRelationTypeId(5)).Returns(relations);
        relationService.Setup(x => x.GetEntitiesFromRelation(It.IsAny<IRelation>())).Returns<IRelation>(relation =>
            Tuple.Create<IUmbracoEntity, IUmbracoEntity>(
                TestHelpers.CreateContentEntity(relation.ParentId, $"Parent {relation.ParentId}").Object,
                TestHelpers.CreateContentEntity(relation.ChildId, $"Child {relation.ChildId}").Object));

        var controller = new GetPagedRelationsV1ApiController(relationService.Object, NullLogger<GetPagedRelationsV1ApiController>.Instance);

        var action = controller.Get(relationTypeKey, page: 1, take: 10, sort: sort, desc: desc);

        var ok = Assert.IsType<OkObjectResult>(action);
        var model = Assert.IsType<RelationTypeModel>(ok.Value);
        Assert.Equal(expectedOrder, model.Relations.Items.Select(x => x.Id));
    }

    [Fact]
    public void Get_WhenRelatedEntityMissing_SkipsRelation()
    {
        var relationTypeKey = Guid.NewGuid();
        var relationType = TestHelpers.CreateRelationType(id: 5, key: relationTypeKey).Object;
        var relation = TestHelpers.CreateRelation(id: 1, parentId: 10, childId: 20).Object;
        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetRelationTypeById(relationTypeKey)).Returns(relationType);
        relationService.Setup(x => x.GetByRelationTypeId(5)).Returns([relation]);
        relationService.Setup(x => x.GetEntitiesFromRelation(relation))
            .Returns(Tuple.Create<IUmbracoEntity, IUmbracoEntity>(null!, null!));

        var controller = new GetPagedRelationsV1ApiController(relationService.Object, NullLogger<GetPagedRelationsV1ApiController>.Instance);

        var action = controller.Get(relationTypeKey);

        var ok = Assert.IsType<OkObjectResult>(action);
        var model = Assert.IsType<RelationTypeModel>(ok.Value);
        Assert.Equal(1, model.Relations.TotalItems);
        Assert.Empty(model.Relations.Items);
    }
}
