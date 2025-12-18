using dotnet_registration_api.Data.Entities;
using dotnet_registration_api.Data.Models;
using dotnet_registration_api.Data.Repositories;
using dotnet_registration_api.Helpers;
using Mapster;

namespace dotnet_registration_api.Services
{
    public class UserService : IUserService
    {
        private readonly UserRepository _userRepository;
        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<List<User>> GetAll()
        {
            return await _userRepository.GetAllUsers();
        }
        public async Task<User> GetById(int id)
        {
            return await _userRepository.GetUserById(id);
        }
        public async Task<User> Login(LoginRequest login)
        {
            if (await _userRepository.GetUserByUsername(login.Username) == null)
            {
                throw new KeyNotFoundException("Username '" + login.Username + "' not found");
            }
            else
            {
                var hashedPassword = HashHelper.HashPassword(login.Password);
                var user = await _userRepository.GetUserByUsernameAndPassword(login.Username, hashedPassword);
                if (user == null)
                {
                    throw new ApplicationException("Password is incorrect");
                }
                return user;
            }
        }
        public async Task<User> Register(RegisterRequest register)
        {
            if (await _userRepository.GetUserByUsername(register.Username) != null)
            {
                throw new ApplicationException("Username '" + register.Username + "' is already taken");
            }
            else
            {
                var user = register.Adapt<User>();
                // Hash the password before storing
                user.PasswordHash = HashHelper.HashPassword(register.Password);
                return await _userRepository.CreateUser(user);
            }
        }
        public async Task<User> Update(int id, UpdateRequest updateRequest)
        {
            var user = await _userRepository.GetUserById(id);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }
            // Map updated fields   
            user = updateRequest.Adapt(user);
            // Update user in repository
            return await _userRepository.UpdateUser(user);
        }
        public async Task Delete(int id)
        {
            await _userRepository.DeleteUser(id);
        }

    }
}
