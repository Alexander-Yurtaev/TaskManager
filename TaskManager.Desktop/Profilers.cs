using AutoMapper;

namespace TaskManager.Desktop;

public class Profilers : Profile
{
    public Profilers()
    {
        CreateMap<Models.TaskItem, Data.Entities.TaskItem>()
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
            .ReverseMap();
    }
}