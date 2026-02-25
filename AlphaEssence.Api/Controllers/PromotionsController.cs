using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Application.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace AlphaEssence.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PromotionsController : ControllerBase
    {
        private readonly IPromotionsService _promotionsService;

        public PromotionsController(IPromotionsService promotionsService)
        {
            _promotionsService = promotionsService;
        }

        [HttpGet("coupons")]
        public async Task<IActionResult> GetCoupons()
        {
            var result = await _promotionsService.GetCouponsAsync();
            return Ok(result);
        }

        [HttpGet("coupons/{codigo}")]
        public async Task<IActionResult> GetCoupon(string codigo)
        {
            var result = await _promotionsService.GetCouponAsync(codigo);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost("coupons")]
        [Authorize(Roles = "Administrador,Gerente")]
        public async Task<IActionResult> AddOrUpdateCoupon([FromBody] CouponVm model)
        {
            var success = await _promotionsService.AddOrUpdateCouponAsync(model);
            if (!success) return BadRequest("Could not save coupon");
            return Ok();
        }

        [HttpDelete("coupons/{codigo}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteCoupon(string codigo)
        {
            var success = await _promotionsService.DeleteCouponAsync(codigo);
            if (!success) return NotFound();
            return Ok();
        }

        [HttpGet("banner")]
        public async Task<IActionResult> GetHomeBanner()
        {
            var result = await _promotionsService.GetHomeBannerAsync();
            return Ok(result);
        }

        [HttpPost("banner")]
        [Authorize(Roles = "Administrador,Gerente")]
        public async Task<IActionResult> SaveHomeBanner([FromBody] HomeBannerSettings settings)
        {
            var success = await _promotionsService.SaveHomeBannerAsync(settings);
            if (!success) return BadRequest();
            return Ok();
        }
    }
}
