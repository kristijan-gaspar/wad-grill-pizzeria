using AutoMapper;
using BL.DTOs;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApp.ViewModels;

namespace WebApp.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Kategorija mappings
            CreateMap<KategorijaReadDto, KategorijaViewModel>();
            CreateMap<KategorijaCreateUpdateDto, KategorijaViewModel>().ReverseMap();

            // Alergen mappings
            CreateMap<AlergenReadDto, AlergenViewModel>();
            CreateMap<AlergenCreateUpdateDto, AlergenViewModel>().ReverseMap();

           // CreateMap<AlergenReadDto, AlergenViewModel>();
            CreateMap<HranaInfoDto, HranaInfoViewModel>();


            // Hrana mappings
            CreateMap<HranaReadDto, HranaDetailsViewModel>();
            CreateMap<HranaReadDto, HranaViewModel>()
               .ForMember(dest => dest.OdabraniAlergeniIds, opt => opt.MapFrom(src => src.AlergeniIds))
               .ForMember(dest => dest.AlergenOpcije, opt => opt.Ignore()) 
               .ForMember(dest => dest.Kategorije, opt => opt.Ignore());

            CreateMap<HranaViewModel, HranaCreateUpdateDto>()
                .ForMember(dest => dest.AlergeniIds, opt => opt.MapFrom(src => src.OdabraniAlergeniIds));


            // Register and Login mappings
            CreateMap<RegisterViewModel, KorisnikRegisterDto>();
            CreateMap<KorisnikDto, KorisnikProfilViewModel>();
            CreateMap<KorisnikProfilViewModel, KorisnikUpdateDto>();
            CreateMap<LoginViewModel, KorisnikLoginDto>()
                .ForMember(dest => dest.KorisnickoIme, opt => opt.MapFrom(src => src.KorisnickoIme.Trim()))
                .ForMember(dest => dest.Lozinka, opt => opt.MapFrom(src => src.Lozinka.Trim()));

            CreateMap<KorisnikDto, KorisnikViewModel>()
                .ForMember(dest => dest.Narudzbe, opt => opt.MapFrom(src => src.Narudzbe));


            // Narudzba mappings
            CreateMap<NarudzbaDto, NarudzbaViewModel>();
            CreateMap<NarudzbaStavkaDto, NarudzbaStavkaViewModel>();
           









        }

    }
}
