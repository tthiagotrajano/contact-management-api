using AutoMapper;
using ContactManagement.Model;
using ContactManagement.ViewModel;

namespace ContactManagement.Mappings
{
    public class ContactProfile : Profile
    {
        public ContactProfile()
        {
            CreateMap<ContactViewModel, Contact>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreateDate, opt => opt.Ignore());
        }
    }
}
