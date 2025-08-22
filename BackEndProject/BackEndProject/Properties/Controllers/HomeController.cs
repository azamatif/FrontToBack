using System.Reflection;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    private readonly IMapper _mapper;

    public HomeController(IMapper mapper)
    {
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public IActionResult TestMap()
    {
        var book = new BackEndProject.Models.Book { Id = 1, Title = "x", Author = "y", Price = 10m };
        var vm = _mapper.Map<BackEndProject.ViewModels.BookVm>(book);
        return Ok(vm);
    }
}