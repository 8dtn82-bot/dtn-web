using Demeshkevich.Domain.Entities;
using Demeshkevich.Domain.Models;

namespace Demeshkevich.UI.Services;

public interface ICategoryService
{
    /// <summary>
    /// Получение списка всех категорий
    /// </summary>
    /// <returns></returns>
    public Task<ResponseData<List<Category>>> GetCategoryListAsync();
}
