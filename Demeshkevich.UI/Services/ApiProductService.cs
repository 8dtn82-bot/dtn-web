using System.Text.Json;
using Demeshkevich.Domain.Entities;
using Demeshkevich.Domain.Models;

namespace Demeshkevich.UI.Services;

public class ApiProductService(HttpClient httpClient) : IProductService
{
    public async Task<ResponseData<ProductListModel<Dish>>>
GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
    {
        var uri = httpClient.BaseAddress;

        var queryData = new Dictionary<string, string>();
        queryData.Add("pageNo", pageNo.ToString());
        if (!String.IsNullOrEmpty(categoryNormalizedName))
        {
            queryData.Add("category", categoryNormalizedName);
        }
        var query = QueryString.Create(queryData);

        var result = await httpClient.GetAsync(uri + query.Value);
        if (result.IsSuccessStatusCode)
        {
            return await result.Content
                   .ReadFromJsonAsync<ResponseData<ProductListModel<Dish>>>();
        };

        var response = new ResponseData<ProductListModel<Dish>>
        { Success = false, ErrorMessage = "Ошибка чтения API" };
        return response;
    }

    public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
    {
        var responseData = new ResponseData<Dish>();
        var response = await httpClient.GetAsync($"{httpClient.BaseAddress}{id}");
        if (response.IsSuccessStatusCode)
        {
            responseData.Data = await response.Content.ReadFromJsonAsync<Dish>();
            return responseData;
        }
        responseData.Success = false;
        responseData.ErrorMessage = "Ошибка чтения API";
        return responseData;
    }

    public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
    {
        throw new NotImplementedException();
    }

    public Task DeleteProductAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile?
formFile)
    {
        var serializerOptions = new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var responseData = new ResponseData<Dish>();

        var response = await httpClient.PostAsJsonAsync(httpClient.BaseAddress,
product);

        if (!response.IsSuccessStatusCode)
        {
            responseData.Success = false;
            responseData.ErrorMessage = $"Не удалось создать объект: {response.StatusCode}";
            return responseData;
        }
        if (formFile != null)
        {
            var dish = await response.Content.ReadFromJsonAsync<Dish>();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri($"{httpClient.BaseAddress.AbsoluteUri.TrimEnd('/')}/{dish.Id}")
            };

            var content = new MultipartFormDataContent();
            var streamContent = new StreamContent(formFile.OpenReadStream());
            content.Add(streamContent, "image", formFile.FileName);
            request.Content = content;
            response = await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                responseData.Success = false;
                responseData.ErrorMessage = $"Не удалось сохранить изображение: {response.StatusCode}";
            }
        }
        return responseData;
    }
}
