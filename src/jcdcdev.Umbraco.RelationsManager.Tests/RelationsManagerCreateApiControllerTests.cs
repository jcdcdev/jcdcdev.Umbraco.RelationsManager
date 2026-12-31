using jcdcdev.Umbraco.RelationsManager.Models;
using jcdcdev.Umbraco.RelationsManager.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.Entities;
using Umbraco.Cms.Core.Services;

namespace jcdcdev.Umbraco.RelationsManager.Tests;

public class RelationsManagerCreateApiControllerTests
{
    [Fact]
    public void Create_WithValidRequest_SavesRelationAndReturnsCreated()
    {
        var relationTypeKey = Guid.NewGuid();
        var relationType = TestHelpers.CreateRelationType(id: 5, key: relationTypeKey).Object;
        var parentKey = Guid.NewGuid();
        var childKey = Guid.NewGuid();

        var entityService = new Mock<IEntityService>();
        entityService.Setup(x => x.Get(parentKey)).Returns(TestHelpers.CreateContentEntity(10).Object);
        entityService.Setup(x => x.Get(childKey)).Returns(TestHelpers.CreateContentEntity(20).Object);

        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetRelationTypeById(relationTypeKey)).Returns(relationType);
        relationService.Setup(x => x.GetByParentAndChildId(10, 20, relationType)).Returns((IRelation?)null);

        var controller = new RelationsManagerCreateApiController(relationService.Object, entityService.Object);

        var action = controller.Create(new CreateRequestModel
        {
            ParentId = parentKey,
            ChildId = childKey,
            RelationType = relationTypeKey,
            Comment = "Test comment"
        });

        var created = Assert.IsType<CreatedResult>(action);
        Assert.Equal(0, created.Value);
        relationService.Verify(
            x => x.Save(It.Is<IRelation>(relation =>
                relation.ParentId == 10 &&
                relation.ChildId == 20 &&
                relation.RelationType == relationType &&
                relation.Comment == "Test comment")),
            Times.Once);
    }

    [Fact]
    public void Create_WhenRelationTypeNotFound_ReturnsBadRequest()
    {
        var relationService = new Mock<IRelationService>();
        var controller = new RelationsManagerCreateApiController(relationService.Object, Mock.Of<IEntityService>());

        var action = controller.Create(new CreateRequestModel
        {
            ParentId = Guid.NewGuid(),
            ChildId = Guid.NewGuid(),
            RelationType = Guid.NewGuid()
        });

        Assert.IsType<BadRequestObjectResult>(action);
        relationService.Verify(x => x.Save(It.IsAny<IRelation>()), Times.Never);
    }

    [Fact]
    public void Create_WhenParentNotFound_ReturnsBadRequest()
    {
        var relationTypeKey = Guid.NewGuid();
        var relationType = TestHelpers.CreateRelationType(key: relationTypeKey).Object;
        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetRelationTypeById(relationTypeKey)).Returns(relationType);

        var entityService = new Mock<IEntityService>();
        entityService.Setup(x => x.Get(It.IsAny<Guid>())).Returns((IEntitySlim?)null);

        var controller = new RelationsManagerCreateApiController(relationService.Object, entityService.Object);
        var action = controller.Create(new CreateRequestModel
        {
            ParentId = Guid.NewGuid(),
            ChildId = Guid.NewGuid(),
            RelationType = relationTypeKey
        });

        Assert.IsType<BadRequestObjectResult>(action);
        relationService.Verify(x => x.Save(It.IsAny<IRelation>()), Times.Never);
    }

    [Fact]
    public void Create_WhenChildNotFound_ReturnsBadRequest()
    {
        var relationTypeKey = Guid.NewGuid();
        var relationType = TestHelpers.CreateRelationType(key: relationTypeKey).Object;
        var parentKey = Guid.NewGuid();
        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetRelationTypeById(relationTypeKey)).Returns(relationType);

        var entityService = new Mock<IEntityService>();
        entityService.Setup(x => x.Get(parentKey)).Returns(TestHelpers.CreateContentEntity(10).Object);
        entityService.Setup(x => x.Get(It.Is<Guid>(g => g != parentKey))).Returns((IEntitySlim?)null);

        var controller = new RelationsManagerCreateApiController(relationService.Object, entityService.Object);
        var action = controller.Create(new CreateRequestModel
        {
            ParentId = parentKey,
            ChildId = Guid.NewGuid(),
            RelationType = relationTypeKey
        });

        Assert.IsType<BadRequestObjectResult>(action);
        relationService.Verify(x => x.Save(It.IsAny<IRelation>()), Times.Never);
    }

    [Fact]
    public void Create_WhenRelationAlreadyExists_ReturnsBadRequest()
    {
        var relationTypeKey = Guid.NewGuid();
        var relationType = TestHelpers.CreateRelationType(key: relationTypeKey).Object;
        var parentKey = Guid.NewGuid();
        var childKey = Guid.NewGuid();
        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetRelationTypeById(relationTypeKey)).Returns(relationType);
        relationService.Setup(x => x.GetByParentAndChildId(10, 20, relationType)).Returns(TestHelpers.CreateRelation().Object);

        var entityService = new Mock<IEntityService>();
        entityService.Setup(x => x.Get(parentKey)).Returns(TestHelpers.CreateContentEntity(10).Object);
        entityService.Setup(x => x.Get(childKey)).Returns(TestHelpers.CreateContentEntity(20).Object);

        var controller = new RelationsManagerCreateApiController(relationService.Object, entityService.Object);
        var action = controller.Create(new CreateRequestModel
        {
            ParentId = parentKey,
            ChildId = childKey,
            RelationType = relationTypeKey
        });

        Assert.IsType<BadRequestObjectResult>(action);
        relationService.Verify(x => x.Save(It.IsAny<IRelation>()), Times.Never);
    }
}
