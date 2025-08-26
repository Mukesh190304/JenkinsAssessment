using NUnit.Framework;
using CaptchaApi.Controllers;
using CaptchaManagement;
using Microsoft.AspNetCore.Mvc;

namespace CaptchaApi.Tests
{
    [TestFixture]
    public class CaptchaControllerTests
    {
        private CaptchaController _controller;

        [SetUp]
        public void Setup()
        {
            _controller = new CaptchaController();
        }

        [Test]
        public void Create_ShouldAddCaptchaSuccessfully()
        {
            var newCaptcha = new CaptchaInfo
            {
                CaptchaToken = "abc123",
                Status = "Pending",
                Provider = "reCAPTCHA"
            };

            var result = _controller.Create(newCaptcha);
            Assert.IsInstanceOf<CreatedAtActionResult>(result.Result);

            var createdCaptcha = (result.Result as CreatedAtActionResult).Value as CaptchaInfo;
            Assert.AreEqual("abc123", createdCaptcha.CaptchaToken);
        }

        [Test]
        public void GetById_ShouldReturnNotFound_WhenCaptchaDoesNotExist()
        {
            var result = _controller.GetById(999);
            Assert.IsInstanceOf<NotFoundResult>(result.Result);
        }

        [Test]
        public void Update_ShouldModifyCaptchaSuccessfully()
        {
            var created = _controller.Create(new CaptchaInfo
            {
                CaptchaToken = "oldToken",
                Status = "Pending",
                Provider = "hCaptcha"
            });

            var captcha = (created.Result as CreatedAtActionResult).Value as CaptchaInfo;

            var updatedCaptcha = new CaptchaInfo
            {
                CaptchaToken = "newToken",
                Status = "Verified",
                Provider = "reCAPTCHA"
            };

            var result = _controller.Update(captcha.Id, updatedCaptcha);
            Assert.IsInstanceOf<NoContentResult>(result);

            var updated = _controller.GetById(captcha.Id);
            var updatedValue = (updated.Result as OkObjectResult).Value as CaptchaInfo;
            Assert.AreEqual("newToken", updatedValue.CaptchaToken);
        }

        [Test]
        public void Delete_ShouldRemoveCaptchaSuccessfully()
        {
            var created = _controller.Create(new CaptchaInfo
            {
                CaptchaToken = "deleteMe",
                Status = "Failed",
                Provider = "reCAPTCHA"
            });

            var captcha = (created.Result as CreatedAtActionResult).Value as CaptchaInfo;

            var result = _controller.Delete(captcha.Id);
            Assert.IsInstanceOf<NoContentResult>(result);

            var deleted = _controller.GetById(captcha.Id);
            Assert.IsInstanceOf<NotFoundResult>(deleted.Result);
        }
    }
}
