using global::AutoMapper;
using InsuCore.Application.DTOs;
using InsuCore.Domain.Entities;
using InsuCore.Domain.Entities.Clients;
using InsuCore.Domain.Entities.Insurances;
using InsuCore.Domain.Entities.PaymentConfig;

namespace InsuCore.Application.AutoMapper
{
    public class ObjectProfile : Profile
    {
        public ObjectProfile()
        {
            
            CreateMap<Client, ClientDto>().ReverseMap();

          
            CreateMap<ClientIdentityDocument, ClientIdentityDocumentDto>().ReverseMap();
           
             
            CreateMap<Employee, EmployeeDto>().ReverseMap();
          
           CreateMap<ClientDocumentMetadata, ClientDocumentMetadaDto>()
           .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
           .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src.Data))
           .ForMember(dest => dest.DocumentTypeId, opt => opt.MapFrom(src => src.DocumentTypeId))
           .ReverseMap();
            CreateMap<PhoneNumber, PhoneNumberDTO>().ReverseMap();

            CreateMap<EmployeeRole, EmployeeRoleDTO>().ReverseMap();
             
            CreateMap<Branch, BranchDto>().ReverseMap(); 
            CreateMap<Partner, PartnerDto>().ReverseMap();
            
            CreateMap<Payment, PaymentDto>().ReverseMap();
            CreateMap<ClientAddress, ClientAddressDto>().ReverseMap();
            CreateMap<Insurance, InsuranceDto>().ReverseMap();
            CreateMap<InsuranceType, InsuranceTypeDto>().ReverseMap();
        }
        

    }
    





}
