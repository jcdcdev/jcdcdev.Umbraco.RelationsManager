using jcdcdev.Umbraco.RelationsManager.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;

namespace jcdcdev.Umbraco.RelationsManager.Tests;

public class RelationsManagerDeleteApiControllerTests
{
    [Fact]
    public void Delete_WhenRelationExists_DeletesAndReturnsOk()
    {
        var relation = TestHelpers.CreateRelation(id: 7).Object;
        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetById(7)).Returns(relation);

        var controller = new RelationsManagerDeleteApiController(relationService.Object);

        var action = controller.Delete(7);

        Assert.IsType<OkResult>(action);
        relationService.Verify(x => x.Delete(relation), Times.Once);
    }

    [Fact]
    public void Delete_WhenRelationNotFound_ReturnsNoContent()
    {
        var relationService = new Mock<IRelationService>();
        relationService.Setup(x => x.GetById(7)).Returns((IRelation?)null);

        var controller = new RelationsManagerDeleteApiController(relationService.Object);

        var action = controller.Delete(7);

        Assert.IsType<NoContentResult>(action);
        relationService.Verify(x => x.Delete(It.IsAny<IRelation>()), Times.Never);
    }
}
