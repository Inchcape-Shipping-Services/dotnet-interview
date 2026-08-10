namespace TodoApi.Services
{
    public interface ICacheKeyProvider
    {
        Task<string> GetListKeyAsync();
        Task<string> GetItemKeyAsync(int id);
    }
}
