using Microsoft.AspNetCore.Mvc;
using TelusAuthorApi.Data;

namespace TelusAuthorApi.Controller;

[ApiController]
[Route("api/[controller]")]
public class AuthorController : ControllerBase
{
	private readonly DataFixed _data = new();

	[HttpGet]
	public ActionResult<IEnumerable<QuoteModel>> Get()
	{
		return Ok(_data.Quotes);
	}

	[HttpGet("{id:int}")]
	public ActionResult<QuoteModel> GetById(int id)
	{
		var quote = _data.Quotes.FirstOrDefault(q => q.Id == id);
		if (quote is null)
		{
			return NotFound();
		}

		return Ok(quote);
	}

	[HttpGet("author/{author}")]
	public ActionResult<IEnumerable<QuoteModel>> GetByAuthor(string author)
	{
		var quotes = _data.Quotes
			.Where(q => string.Equals(q.Author, author, StringComparison.OrdinalIgnoreCase))
			.ToList();

		return Ok(quotes);
	}
}
