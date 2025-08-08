using AutoMapper;
using System.Linq;
using TodoListApi.Models;
using TodoListApi.DTOs;

namespace TodoListApi.Mappings
{
    /// <summary>
    /// AutoMapper-профиль для всех Entity ↔ DTO.
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entity → DTO
            CreateMap<TodoItem, TodoItemDto>()
                .ForMember(
                    dest => dest.Tags,
                    opt  => opt.MapFrom(src => src.Tags.Select(t => t.Name).ToList())
                );

            CreateMap<Category, CategoryDto>();
            CreateMap<Tag, TagDto>();

            // DTO → Entity
            CreateMap<CreateTodoItemDto, TodoItem>();
            CreateMap<UpdateTodoItemDto, TodoItem>();
            CreateMap<CreateCategoryDto, Category>();
        }
    }
}