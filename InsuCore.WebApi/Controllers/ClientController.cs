using AutoMapper;
using InsuCore.Application.DTOs;
using InsuCore.Application.Services;
using InsuCore.Application.Services.Clients;
using InsuCore.Domain.Entities.Clients;
using InsuCore.Infrastructure.Repositories;
using InsuCore.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace InsuCore.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClientController : ControllerBase
    { 
       
        private readonly IMapper _mapper;
        private LogRepository _logRepository;
        private ClientService _clientService;



        public ClientController(IMapper mapper)
        {
            _mapper = mapper; 
             _logRepository=new LogRepository();
            _clientService=new ClientService();
        }


        [HttpPost]
        public async Task<IActionResult> Save(ClientDto clientDto) 
        {
            
            try
            {
                var authHeader = Request.Headers["Authorization"].FirstOrDefault();
                var user = new AuditorAware().Audit(authHeader);
                var client = _mapper.Map<Client>(clientDto);
                client.CreatorId = user.Id;
                client.Creator = null;
                var createdClient= _clientService.Save(client);
                var createdClientDto = _mapper.Map<ClientDto>(createdClient);

                return Ok(ApiResponse<ClientDto>.SuccessResponse(createdClientDto));
            }
            catch (Exception ex)
            {
                _logRepository.Save(ex, "ClientController");
                return Ok(ApiResponse<ClientDto>.ErrorResponse(message: "Falha ao criar o cliente"));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Clients()
        {

            try
            {
                //var authHeader = Request.Headers["Authorization"].FirstOrDefault();
                //var user = new AuditorAware().Audit(authHeader);
                var clients=_clientService.GetClients();
                 
                var clientsDto = _mapper.Map<List<ClientDto>>(clients);

                return Ok(ApiResponse<List<ClientDto>>.SuccessResponse(clientsDto));
            }
            catch (Exception ex)
            {
                _logRepository.Save(ex, "ClientController");
                return Ok(ApiResponse<ClientDto>.ErrorResponse(message: "Falha ao obter os clientes"));
            }
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Client(int id)
        {

            try
            {
                //var authHeader = Request.Headers["Authorization"].FirstOrDefault();
                //var user = new AuditorAware().Audit(authHeader);
                var client = _clientService.GetClient(id);

                var clientDto = _mapper.Map<ClientDto>(client);

                return Ok(ApiResponse<ClientDto>.SuccessResponse(clientDto));
            }
            catch (Exception ex)
            {
                _logRepository.Save(ex, "ClientController");
                return Ok(ApiResponse<ClientDto>.ErrorResponse(message: "Falha ao obter o cliente"));
            }
        }


        [HttpGet("test-mapping")]
        public ActionResult<ClientDto> TestMapping()
        {
            // Fake entity to simulate DB result
            var entity = new Client();
            //{
            //    Id = 1,
            //    FullName = "Romário Alexandre",
            //    AcademicTitle = "Dr.",
            //    Nationality = "Mozambican",
            //    ProfessionId = 1,
            //    //Address = "Av. Eduardo Mondlane, Maputo",
            //    //Contact1 = "+258841234567",
            //    //Contact2 = "+258871234567",
            //    //Contact3 = "+258821234567",
            //    Email = "romario@example.com",
            //    Height = 1.82,
            //    Weight = 75.5,
            //    OccupationDescription = "Full-time developer",
            //    EmployeeId = 1,
            //    CreatedAt = DateTime.Now,
            //    UpdatedAt = DateTime.Now,

            //    Document = new Document
            //    {
            //        Id = 10,
            //        IdNumber = "12345678",
            //        PlaceOfIssue = "Maputo",
            //        IssueDate = new DateTime(2015, 1, 10),
            //        ExpiryDate = new DateTime(2025, 1, 10),
            //        BirthDate = new DateTime(1990, 5, 1),
            //        PlaceOfBirth = "Maputo",
            //        Gender = "M",
            //        MaritalStatus = "Single",
            //        NUIT = "102030405",
            //        ClientId = 1
            //    },

            //    Lifestyle = new Lifestyle
            //    {
            //        Id = 20,
            //        ClientId = 1,
            //        Smokes = true,
            //        CigarettesPerDay = 5,
            //        DrinksAlcohol = true,
            //        AlcoholDetails = "Occasionally on weekends",
            //        PracticesSports = true,
            //        SportType = "Football"
            //    },

            //    FamilyHistory = new FamilyHistory
            //    {
            //        Id = 30,
            //        ClientId = 1,
            //        HasDiabetes = true,
            //        HasHeartDisease = false,
            //        HasHypertension = true,
            //        HasCancer = false,
            //        HasHereditaryDisease = true,
            //        DegreeOfKinship = "Father"
            //    },

            //    PersonalHistory = new PersonalHistory
            //    {
            //        Id = 40,
            //        ClientId = 1,
            //        HadSurgery = true,
            //        SurgeryDetails = "Appendectomy",
            //        HasDiabetes = false,
            //        HasBloodPressure = true,
            //        BloodPressureContract = "140",
            //        BloodPressureRelaxed = "90",
            //        HasCancer = false,
            //        HasAnemia = false,
            //        HasHIV = true,
            //        OnART = true,
            //        HasHIVOpportunisticDiseases = true,
            //        OpportunisticDiseases = "Tuberculosis",
            //        HasRespiratoryDiseases = false,
            //        RespiratoryDetails = null,
            //        HasDisability = false,
            //        DisabilityDetails = null
            //    },

            //    FemaleOnly = new FemaleOnlySection
            //    {
            //        Id = 50,
            //        ClientId = 1,
            //        IsPregnant = false,
            //        MonthsPregnant = null,
            //        WasPregnant = true,
            //        PregnancyOutcome = "Live birth",
            //        HadAbortionOrPrematureBirth = false,
            //        AbortionOrPrematureMonths = null,
            //        PregnancyDetails = "Healthy delivery in 2020"
            //    },

            //    InsuranceDetails = new LifeCreditInsurance
            //    {
            //        Id = 60,
            //        ClientId = 1,
            //        InsuredCapital = 500_000,
            //        DurationInMonths = 36,

            //        Beneficiary = "Ana Claudia Monjane",
            //        PolicyHolder = "Romário Alexandre",
            //        StartDate = new DateTime(2023, 6, 1),
            //        EndDate = new DateTime(2026, 6, 1),
                   
            //        PolicyNumber = "LIFE-000123456",
            //        SimplePremium = 1500,
            //        TotalPremium = 18000,
            //        PaymentFrequency = PaymentFrequency.Unico,
            //        ProfessionalOccupation = "Software Engineer"
            //    }
            //};


            // Map to DTO
            var dto = _mapper.Map<ClientDto>(entity);

            return Ok(dto);
        }

    }
}
