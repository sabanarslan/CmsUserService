using CMSUserService.Application.Models;
using CMSUserService.Application.Models.Responses;
using CMSUserService.Data;
using CMSUserService.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMSUserService.Application.Services
{
    public class UserService : IUserService
    {
        private readonly CmsDbContext _dbContext;

        public UserService(CmsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<QueryUserResponse>> QueryUsers()
        {
            List<QueryUserResponse> response = await _dbContext.Users.OrderBy(x => x.Id).Select(x => new QueryUserResponse
            {
                Id = x.Id,
                Email = x.Email,
                FirstName = x.FirstName,
                LastName = x.LastName,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
            }).ToListAsync();

            return response;
        }

        public async Task<GetUserResponse> GetUser(long id)
        {
            User? user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
            {
                throw new ProblemDetailException(new ProblemDetails
                {
                    Type = "user-not-found",
                    Title = "Kullanıcı Bulunamadı",
                    Detail = "Kullanıcı Bulunamadı",
                    Status = StatusCodes.Status404NotFound
                });
            }

            var response = new GetUserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
            };

            return response;
        }

        public async Task<CreateUserResponse> CreateUser(CreateUserRequest request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var emailExists = await _dbContext.Users.AnyAsync(x => x.Email == normalizedEmail);
            if (emailExists)
            {
                throw new ProblemDetailException(new ProblemDetails
                {
                    Type = "user-with-this-email-already-exists",
                    Title = "A user with this email already exists.",
                    Detail = "A user with this email already exists.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var user = new User
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = normalizedEmail,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _dbContext.Users.Add(user);

            await _dbContext.SaveChangesAsync();

            var response = new CreateUserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };

            return response;
        }

        public async Task<UpdateUserResponse> UpdateUser(long id, UpdateUserRequest request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var existing = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (existing is null)
            {
                throw new ProblemDetailException(new ProblemDetails
                {
                    Type = "user-not-found",
                    Title = "Kullanıcı Bulunamadı",
                    Detail = "Kullanıcı Bulunamadı",
                    Status = StatusCodes.Status404NotFound
                });
            }

            var emailTaken = await _dbContext.Users.AnyAsync(x => x.Id != id && x.Email == normalizedEmail);
            if (emailTaken)
            {
                throw new ProblemDetailException(new ProblemDetails
                {
                    Type = "email-already-taken",
                    Title = "Bu emailde başka kullanıcı var",
                    Detail = "Bu emailde başka kullanıcı var",
                    Status = StatusCodes.Status404NotFound
                });
            }

            existing.FirstName = request.FirstName.Trim();
            existing.LastName = request.LastName.Trim();
            existing.Email = normalizedEmail;
            existing.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            var response = new UpdateUserResponse
            {
                Id = existing.Id,
                Email = existing.Email,
                FirstName = existing.FirstName,
                LastName = existing.LastName,
                CreatedAt = existing.CreatedAt,
                UpdatedAt = existing.UpdatedAt
            };

            return response;
        }

        public async Task DeleteUser(long id)
        {
            var existing = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (existing is null)
            {
                throw new ProblemDetailException(new ProblemDetails
                {
                    Type = "user-not-found",
                    Title = "Kullanıcı Bulunamadı",
                    Detail = "Kullanıcı Bulunamadı",
                    Status = StatusCodes.Status404NotFound
                });
            }

            existing.IsDeleted = true;
            existing.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
        }
    }
}
