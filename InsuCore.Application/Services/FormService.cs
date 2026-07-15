using InsuCore.Infrastructure.Repositories;
using InsuCore.Shared.Enums;
using InsuCore.Shared.Models;

namespace InsuCore.Application.Services
{
    public class FormService
    {

        private SelectRepository _selectRepository;
        private LogRepository _logRepository;
        public FormService()
        {
            _selectRepository = new SelectRepository();
            _logRepository = new LogRepository();
        }
        public List<Selection> GetSelections(string selectionType)
        {
            try
            {
                switch (selectionType)
                {
                    case SelectDataTypes.Profession:

                        var professions = _selectRepository.GetProfessions();
                        return professions.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });

                    case SelectDataTypes.Occupation:
                        var occupations = _selectRepository.GetOccupations();
                        return occupations.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });

                     
                    case SelectDataTypes.Partners:
                        var partners = _selectRepository.GetPartners();
                        return partners.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });
                    case SelectDataTypes.InsuranceTypes:
                        var insuranceTypes = _selectRepository.GetInsuranceType();
                        return insuranceTypes.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });

                    case SelectDataTypes.DegreeTitle:
                        var degreeTitles = _selectRepository.GetDegreeTitles();
                        return degreeTitles.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });

                    case SelectDataTypes.Nationalitie:
                        var nationalities = _selectRepository.GetNationalities();
                        return nationalities.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });

                    case SelectDataTypes.Province:
                        var provinces = _selectRepository.GetProvinces();
                        return provinces.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });

                    case SelectDataTypes.RelationshipDegree:
                        var relationshipDegrees = _selectRepository.GetRelationshipDegrees();
                        return relationshipDegrees.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });

                    case SelectDataTypes.DocumentType:
                        var documentTypes = _selectRepository.GetDocumentTypes();
                        return documentTypes.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });
                    case SelectDataTypes.ClientSegments:
                        var clientSegments = _selectRepository.ClientSegments();
                        return clientSegments.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });
                    case SelectDataTypes.PaymentModes:
                        var PaymentModes = _selectRepository.PaymentModes();
                        return PaymentModes.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });
  
                    case SelectDataTypes.PaymentChannels:
                        var PaymentChannels = _selectRepository.PaymentChannels();
                        return PaymentChannels.ConvertAll(x => new Selection
                        {
                            Id = x.Id,
                            Name = x.Name
                        });
                    
                    default:
                        return new List<Selection>();
                }

            }
            catch (Exception ex)
            {
                _logRepository.Save(ex.ToString(), "FormService");
                return new List<Selection>();
            }
             

        }
        public List<Selection> GetQueriedSelections(string selectionType, int selectedId)
        {
            
            switch (selectionType)
            {


                case SelectDataTypes.District:
                    var districts = _selectRepository.GetDistricts(selectedId);
                    return districts.ConvertAll(x => new Selection
                    {
                        Id = x.Id,
                        Name = x.Name
                    });

                default:
                    return new List<Selection>();
            }
        }





    }
}
