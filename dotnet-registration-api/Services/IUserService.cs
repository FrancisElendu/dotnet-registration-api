using dotnet_registration_api.Data.Entities;
using dotnet_registration_api.Data.Models;

namespace dotnet_registration_api.Services
{
    public interface IUserService
    {
        Task Delete(int id);
        Task<List<User>> GetAll();
        Task<User> GetById(int id);
        Task<User> Login(LoginRequest login);
        Task<User> Register(RegisterRequest register);
        Task<User> Update(int id, UpdateRequest updateRequest);
    }
}