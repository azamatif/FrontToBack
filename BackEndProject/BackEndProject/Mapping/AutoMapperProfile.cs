using AutoMapper;
using BackEndProject.Models;
using BackEndProject.ViewModels;

namespace BackEndProject.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Book, BookVm>();
            CreateMap<Book, BookDetailVm>();
        }
    }
}