using Application.Common;
using Application.DTOs.Course;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class CourseService(ICourseRepository repository, IMemoryCache cache) : ICourseService
{
    private readonly ICourseRepository _repository = repository;
    private readonly IMemoryCache _cache = cache;

    public async Task<PagedResponse<GetCourseDto>> GetAllAsync(CourseFilter filter)
    {
        if (string.IsNullOrWhiteSpace(filter.Search)
            && !filter.IsActive.HasValue
            && filter.PageNumber == 1
            && filter.PageSize == 10)
        {
            var cached = await _cache.GetOrCreateAsync(CacheKeys.CoursesAll, async entry =>
            {
                entry.SetOptions(CacheKeys.DefaultOptions);
                var (items, total) = await _repository.GetPagedAsync(filter);
                return PagedResponse<GetCourseDto>.Create(items, filter.PageNumber, filter.PageSize, total);
            });
            return cached!;
        }

        var (filteredItems, filteredTotal) = await _repository.GetPagedAsync(filter);
        return PagedResponse<GetCourseDto>.Create(filteredItems, filter.PageNumber, filter.PageSize, filteredTotal);
    }

    public async Task<GenericResponse<GetCourseDto>> GetByIdAsync(int id)
    {
        var course = await _cache.GetOrCreateAsync(CacheKeys.Course(id), async entry =>
        {
            entry.SetOptions(CacheKeys.DefaultOptions);
            return await _repository.GetByIdAsync(id);
        });

        return course is null
            ? GenericResponse<GetCourseDto>.Fail("Курс ёфт нашуд", 404)
            : GenericResponse<GetCourseDto>.Ok(course);
    }

    public async Task<GenericResponse<GetCourseDto>> CreateAsync(CreateCourseDto dto)
    {
        if (await _repository.NameExistsAsync(dto.Name))
            return GenericResponse<GetCourseDto>.Fail("Курсе бо ин ном аллакай вуҷуд дорад", 409);

        var course = new Course
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            DurationMonths = dto.DurationMonths,
            IsActive = dto.IsActive
        };

        await _repository.AddAsync(course);
        _cache.Remove(CacheKeys.CoursesAll);
        _cache.Remove(CacheKeys.Course(course.Id));

        var created = await _repository.GetByIdAsync(course.Id);
        return GenericResponse<GetCourseDto>.Ok(created!, "Курс сохта шуд", 201);
    }

    public async Task<GenericResponse<GetCourseDto>> UpdateAsync(int id, UpdateCourseDto dto)
    {
        var course = await _repository.FindEntityByIdAsync(id);
        if (course is null)
            return GenericResponse<GetCourseDto>.Fail("Курс ёфт нашуд", 404);
        if (await _repository.NameExistsAsync(dto.Name, id))
            return GenericResponse<GetCourseDto>.Fail("Курсе бо ин ном аллакай вуҷуд дорад", 409);

        course.Name = dto.Name.Trim();
        course.Description = dto.Description?.Trim();
        course.Price = dto.Price;
        course.DurationMonths = dto.DurationMonths;
        course.IsActive = dto.IsActive;
        await _repository.UpdateAsync(course);

        _cache.Remove(CacheKeys.CoursesAll);
        _cache.Remove(CacheKeys.Course(id));

        var updated = await _repository.GetByIdAsync(id);
        return GenericResponse<GetCourseDto>.Ok(updated!, "Курс навсозӣ шуд");
    }

    public async Task<GenericResponse<GetCourseDto>> SetActiveAsync(int id, bool isActive)
    {
        var course = await _repository.FindEntityByIdAsync(id);
        if (course is null)
            return GenericResponse<GetCourseDto>.Fail("Курс ёфт нашуд", 404);

        course.IsActive = isActive;
        await _repository.UpdateAsync(course);
        _cache.Remove(CacheKeys.CoursesAll);
        _cache.Remove(CacheKeys.Course(id));

        var dto = await _repository.GetByIdAsync(id);
        return GenericResponse<GetCourseDto>.Ok(dto!, isActive ? "Курс фаъол шуд" : "Курс ғайрифаъол шуд");
    }

    public async Task<GenericResponse<bool>> DeleteAsync(int id)
    {
        var course = await _repository.FindEntityByIdAsync(id);
        if (course is null)
            return GenericResponse<bool>.Fail("Курс ёфт нашуд", 404);
        if (await _repository.HasGroupsAsync(id))
            return GenericResponse<bool>.Fail("Курс гурӯҳ дорад, аввал онро ғайрифаъол кунед", 409);

        await _repository.DeleteAsync(course);
        _cache.Remove(CacheKeys.CoursesAll);
        _cache.Remove(CacheKeys.Course(id));
        return GenericResponse<bool>.Ok(true, "Курс нест шуд");
    }
}
