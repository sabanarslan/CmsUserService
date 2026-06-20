using CMSUserService.Application.Models;
using CMSUserService.Application.Models.Responses;

namespace CMSUserService.Application.Services
{
    public interface IUserService
    {
        Task<List<QueryUserResponse>> QueryUsers();

        Task<GetUserResponse> GetUser(long id);

        Task<CreateUserResponse> CreateUser(CreateUserRequest request);

        Task<UpdateUserResponse> UpdateUser(long id, UpdateUserRequest request);

        Task DeleteUser(long id);
    }
}
