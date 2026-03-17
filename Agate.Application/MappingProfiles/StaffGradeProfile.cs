using AutoMapper;
using Agate.Domain;
using Agate.Application.Dtos.StaffGrade;

public class StaffGradeProfile : Profile
{
    public StaffGradeProfile()
    {
        CreateMap<StaffGrade, StaffGradeDto>();
    }
}
