using AutoMapper;
using JobTracker.Application.DTOs.City;
using JobTracker.Application.DTOs.Company;
using JobTracker.Application.DTOs.Country;
using JobTracker.Application.DTOs.Dashboard;
using JobTracker.Application.DTOs.InterviewQuestion;
using JobTracker.Application.DTOs.JobAdvertisement;
using JobTracker.Application.DTOs.JobNote;
using JobTracker.Application.DTOs.JobSource;
using JobTracker.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Country
            CreateMap<Country, CountryDto>()
                .ForMember(d => d.CityCount, o => o.MapFrom(s => s.Cities.Count));
            CreateMap<CreateCountryDto, Country>();
            CreateMap<UpdateCountryDto, Country>();

            // City
            CreateMap<City, CityDto>()
                .ForMember(d => d.CountryName, o => o.MapFrom(s => s.Country.Name));
            CreateMap<CreateCityDto, City>();
            CreateMap<UpdateCityDto, City>();

            // Company
            CreateMap<Company, CompanyDto>()
                .ForMember(d => d.CityName, o => o.MapFrom(s => s.City.Name))
                .ForMember(d => d.CountryName, o => o.MapFrom(s => s.City.Country.Name));
            CreateMap<CreateCompanyDto, Company>();
            CreateMap<UpdateCompanyDto, Company>();

            // JobSource
            CreateMap<JobSource, JobSourceDto>();
            CreateMap<CreateJobSourceDto, JobSource>();
            CreateMap<UpdateJobSourceDto, JobSource>();

            // JobAdvertisement
            CreateMap<JobAdvertisement, JobAdvertisementDto>()
                .ForMember(d => d.CompanyName, o => o.MapFrom(s => s.Company.Name))
                .ForMember(d => d.CityName, o => o.MapFrom(s => s.City.Name))
                .ForMember(d => d.CountryName, o => o.MapFrom(s => s.City.Country.Name))
                .ForMember(d => d.NoteCount, o => o.MapFrom(s => s.Notes.Count));
            CreateMap<CreateJobAdvertisementDto, JobAdvertisement>();
            CreateMap<UpdateJobAdvertisementDto, JobAdvertisement>();

            // JobAdvertisementSource
            CreateMap<JobAdvertisementSource, JobAdSourceDto>()
                .ForMember(d => d.SourceName, o => o.MapFrom(s => s.JobSource.Name));
            CreateMap<JobAdSourceInputDto, JobAdvertisementSource>();

            // JobNote
            CreateMap<JobNote, JobNoteDto>();
            CreateMap<CreateJobNoteDto, JobNote>();

            // InterviewQuestion
            CreateMap<InterviewQuestion, InterviewQuestionDto>();
            CreateMap<CreateInterviewQuestionDto, InterviewQuestion>()
                .ForMember(d => d.IsBuiltIn, o => o.MapFrom(_ => false));
            CreateMap<UpdateInterviewQuestionDto, InterviewQuestion>()
                .ForMember(d => d.IsBuiltIn, o => o.Ignore());

        }
    }
}
