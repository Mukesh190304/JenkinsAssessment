using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using CaptchaManagement;

namespace CaptchaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CaptchaController : ControllerBase
    {
        private static List<CaptchaInfo> captchas = new List<CaptchaInfo>();

        // GET: api/captcha
        [HttpGet]
        public ActionResult<IEnumerable<CaptchaInfo>> GetAll()
        {
            return Ok(captchas);
        }

        // GET: api/captcha/{id}
        [HttpGet("{id}")]
        public ActionResult<CaptchaInfo> GetById(int id)
        {
            var captcha = captchas.FirstOrDefault(c => c.Id == id);
            if (captcha == null) return NotFound();
            return Ok(captcha);
        }

        // POST: api/captcha
        [HttpPost]
        public ActionResult<CaptchaInfo> Create(CaptchaInfo captcha)
        {
            captcha.Id = captchas.Count > 0 ? captchas.Max(c => c.Id) + 1 : 1;
            captchas.Add(captcha);
            return CreatedAtAction(nameof(GetById), new { id = captcha.Id }, captcha);
        }

        // PUT: api/captcha/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, CaptchaInfo updatedCaptcha)
        {
            var captcha = captchas.FirstOrDefault(c => c.Id == id);
            if (captcha == null) return NotFound();

            captcha.CaptchaToken = updatedCaptcha.CaptchaToken;
            captcha.Status = updatedCaptcha.Status;
            captcha.Provider = updatedCaptcha.Provider;

            return NoContent();
        }

        // DELETE: api/captcha/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var captcha = captchas.FirstOrDefault(c => c.Id == id);
            if (captcha == null) return NotFound();

            captchas.Remove(captcha);
            return NoContent();
        }
    }
}
