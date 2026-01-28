using AutoMapper;
using CoreApp.Models;
using CoreApp.DTO;
using CoreApp.Helper;
using System.Security.Cryptography;

namespace ApiMyMine.Profiles
{
    public class McuProfile : Profile
    {
        public McuProfile()
        {
            // CreateMap<Mcu, McuDto>().ReverseMap();
            CreateMap<Mcu, McuDto>()
                .ForMember(dest => dest.UrlPath, opt => opt.MapFrom(src => "/home/onedb_kary/karyawan/" + EncryptionHelper.ToMD5(src.IdPersonal.ToString()) + "/" + src.UrlFile))
                .ReverseMap();

            /*CreateMap<Personal, EmployeeDto>().ForMember(dest => dest.UrlFile, opt => opt.MapFrom(src => "/home/onedb_kary/karyawan/" + EncryptionHelper.ToMD5(src.IdPersonal.ToString()) + "/" + src.UrlPendukung))
                .ReverseMap();*/
        }
    }
}
