using AutoMapper;
using BL.DTOs;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            // source -> destination mappings

            CreateMap<Kategorija, KategorijaReadDto>();
            CreateMap<KategorijaCreateUpdateDto, Kategorija>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()); 


            CreateMap<Alergen, AlergenReadDto>()
                .ForMember(dest => dest.Hrana, opt => opt.MapFrom(src => src.Hranas.Select(h => new HranaInfoDto
                {
                    Id = h.Id,
                    Naziv = h.Naziv,
                }).ToList()));

            CreateMap<AlergenCreateUpdateDto, Alergen>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()); 

 

            CreateMap<Hrana, HranaReadDto>()
            .ForMember(dest => dest.KategorijaNaziv, opt => opt.MapFrom(src => src.Kategorija.Naziv))
            .ForMember(dest => dest.Alergeni, opt => opt.MapFrom(src => src.Alergens.Select(a => a.Naziv).ToList()))
            .ForMember(dest => dest.AlergeniIds, opt => opt.MapFrom(src => src.Alergens.Select(a => a.Id).ToList()));


            CreateMap<HranaCreateUpdateDto, Hrana>()
                .ForMember(dest => dest.Alergens, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Log, LogDto>();

            CreateMap<KorisnikRegisterDto, Korisnik>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) 
                .ForMember(dest => dest.LozinkaHash, opt => opt.Ignore())
                .ForMember(dest => dest.LozinkaSalt, opt => opt.Ignore())
                .ForMember(dest => dest.UserRoleId, opt => opt.Ignore())
                .ForMember(dest => dest.UserRole, opt => opt.Ignore())
                .ForMember(dest => dest.Narudzbas, opt => opt.Ignore());

            CreateMap<Korisnik, KorisnikDto>()
                .ForMember(dest => dest.Uloga, opt => opt.MapFrom(src => src.UserRole.Naziv))
                .ForMember(dest => dest.Narudzbe, opt => opt.MapFrom(src => src.Narudzbas));


            CreateMap<KorisnikUpdateDto, Korisnik>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.LozinkaHash, opt => opt.Ignore())
                .ForMember(dest => dest.LozinkaSalt, opt => opt.Ignore())
                .ForMember(dest => dest.UserRoleId, opt => opt.Ignore())
                .ForMember(dest => dest.UserRole, opt => opt.Ignore())
                .ForMember(dest => dest.Narudzbas, opt => opt.Ignore());


            CreateMap<Narudzba, NarudzbaDto>()
                .ForMember(dest => dest.KorisnickoIme, opt => opt.MapFrom(src => src.Korisnik.KorisnickoIme))
                .ForMember(dest => dest.Stavke, opt => opt.MapFrom(src => src.NarudzbaStavkas));

            CreateMap<NarudzbaStavka, NarudzbaStavkaDto>()
                .ForMember(dest => dest.Naziv, opt => opt.MapFrom(src => src.Hrana.Naziv))
                .ForMember(dest => dest.Cijena, opt => opt.MapFrom(src => src.Hrana.Cijena));

            CreateMap<NarudzbaCreateUpdateStavkaDto, NarudzbaStavka>();





        }

    }
}
