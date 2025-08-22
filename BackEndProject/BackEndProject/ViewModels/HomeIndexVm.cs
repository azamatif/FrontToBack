using System.Collections.Generic;

namespace BackEndProject.ViewModels
{
    public class HomeIndexVm
    {
        public IEnumerable<BookVm> FeaturedBooks { get; set; } = new List<BookVm>();
    }
}