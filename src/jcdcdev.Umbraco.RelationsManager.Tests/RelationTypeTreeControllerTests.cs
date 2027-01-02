using jcdcdev.Umbraco.RelationsManager.Web.Controllers;
using jcdcdev.Umbraco.RelationsManager.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Umbraco.Cms.Api.Common.ViewModels.Pagination;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;

namespace jcdcdev.Umbraco.RelationsManager.Tests;

public class RelationTypeTreeControllerTests
{
    [Fact]
    public async Task GetRoot_ReturnsMappedRelationTypes()
    {
        var key1 = Guid.NewGuid();
        var key2 = Guid.NewGuid();
        var type1 = TestHelpers.CreateRelationType(
            id: 1,
            key: key1,
            name: "Related Documents",
            parentObjectType: global::Umbraco.Cms.Core.Constants.ObjectTypes.Document,
            childObjectType: global::Umbraco.Cms.Core.Constants.ObjectTypes.Media).Object;
        var type2 = TestHelpers.CreateRelationType(id: 2, key: key2, name: "Related Members").Object;

        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetAllRelationTypes()).Returns([type1, type2]);

        var controller = new GetRelationTypeTreeRootV1ApiController(relationService.Object);

        var action = await controller.GetRoot();

        var ok = Assert.IsType<OkObjectResult>(action.Result);
        var paged = Assert.IsType<PagedViewModel<RelationTypeTreeItemResponseModel>>(ok.Value);
        Assert.Equal(2, paged.Total);
        Assert.Collection(
            paged.Items,
            item =>
            {
                Assert.Equal(key1, item.Id);
                Assert.Equal("Related Documents", item.Name);
                Assert.Equal(global::Umbraco.Cms.Core.Constants.ObjectTypes.Document, item.ParentObjectType);
                Assert.Equal(global::Umbraco.Cms.Core.Constants.ObjectTypes.Media, item.ChildObjectType);
                Assert.False(item.HasChildren);
            },
            item =>
            {
                Assert.Equal(key2, item.Id);
                Assert.Equal("Related Members", item.Name);
                Assert.Null(item.ParentObjectType);
                Assert.Null(item.ChildObjectType);
                Assert.False(item.HasChildren);
            });
    }

    [Fact]
    public async Task GetRoot_AppliesSkipAndTake()
    {
        var types = Enumerable.Range(1, 5)
            .Select(i => TestHelpers.CreateRelationType(id: i, key: Guid.NewGuid(), name: $"Type {i}").Object)
            .ToArray();
        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetAllRelationTypes()).Returns(types);

        var controller = new GetRelationTypeTreeRootV1ApiController(relationService.Object);

        var action = await controller.GetRoot(skip: 1, take: 2);

        var ok = Assert.IsType<OkObjectResult>(action.Result);
        var paged = Assert.IsType<PagedViewModel<RelationTypeTreeItemResponseModel>>(ok.Value);
        Assert.Equal(["Type 2", "Type 3"], paged.Items.Select(x => x.Name));
        Assert.Equal(2, paged.Total);
    }

    [Fact]
    public void GetChildren_ReturnsItemsWithHasChildrenFromRelationCounts()
    {
        var key1 = Guid.NewGuid();
        var key2 = Guid.NewGuid();
        var type1 = TestHelpers.CreateRelationType(id: 1, key: key1, name: "With Relations").Object;
        var type2 = TestHelpers.CreateRelationType(id: 2, key: key2, name: "Without Relations").Object;

        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetAllRelationTypes()).Returns([type1, type2]);
        relationService.Setup(x => x.GetByRelationTypeId(1)).Returns([TestHelpers.CreateRelation().Object]);
        relationService.Setup(x => x.GetByRelationTypeId(2)).Returns([]);

        var controller = new GetRelationTypeTreeChildrenV1ApiController(relationService.Object);

        var action = controller.GetChildren();

        var ok = Assert.IsType<OkObjectResult>(action.Result);
        var paged = Assert.IsType<PagedViewModel<RelationTypeTreeItemResponseModel>>(ok.Value);
        Assert.Equal(2, paged.Total);
        Assert.Collection(
            paged.Items,
            item =>
            {
                Assert.Equal(key1, item.Id);
                Assert.Equal("With Relations", item.Name);
                Assert.True(item.HasChildren);
            },
            item =>
            {
                Assert.Equal(key2, item.Id);
                Assert.Equal("Without Relations", item.Name);
                Assert.False(item.HasChildren);
            });
    }

    [Fact]
    public void GetChildren_AppliesSkipAndTake()
    {
        var types = Enumerable.Range(1, 4)
            .Select(i => TestHelpers.CreateRelationType(id: i, key: Guid.NewGuid(), name: $"Type {i}").Object)
            .ToArray();
        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetAllRelationTypes()).Returns(types);
        relationService.Setup(x => x.GetByRelationTypeId(It.IsAny<int>())).Returns([]);

        var controller = new GetRelationTypeTreeChildrenV1ApiController(relationService.Object);

        var action = controller.GetChildren(skip: 1, take: 2);

        var ok = Assert.IsType<OkObjectResult>(action.Result);
        var paged = Assert.IsType<PagedViewModel<RelationTypeTreeItemResponseModel>>(ok.Value);
        Assert.Equal(["Type 2", "Type 3"], paged.Items.Select(x => x.Name));
        Assert.Equal(2, paged.Total);
    }
}
