using AutoMapper;
using Hotel.PRODIGY.Core.Dtos.Basket;
using Hotel.PRODIGY.Core.Entities;
using Hotel.PRODIGY.Core.Repositories.Contract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.PRODIGY.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BasketController : BaseController
	{
		private readonly IBasketRepository _repository;
		private readonly IMapper _mapper;

		public BasketController(IBasketRepository repository, IMapper mapper)
		{
			_repository = repository;
			_mapper = mapper;
		}

		[HttpGet]
		public async Task<ActionResult<CustomerBasket?>> GetBasket(string id)
		{
			if (id == null) return BadRequest();
			var Basket = await _repository.GetBasketAsync(id);
			if (Basket is null) return
					await _repository.UpdateBasketAsync(new CustomerBasket() { Id = id, Items = new List<BasketIteams>() });
			return Ok(Basket);

		}

		[HttpPost]
		public async Task<ActionResult<CustomerBasket?>> CreateOrUpdateBasket(BasketDto? customer)
		{
			if (customer is null) return BadRequest();

			var Basket = await _repository.UpdateBasketAsync(_mapper.Map<CustomerBasket>(customer));
			if (Basket is null) return BadRequest();
			return Ok(Basket);
		}

		[HttpDelete]
		public async Task<IActionResult> DeleteBasket(string? id)
		{
			if (id is null) return BadRequest();

			var flage = await _repository.DeleteBasketAsync(id);

			if (flage is false) return BadRequest();

			return NoContent();
		}

	}
}
