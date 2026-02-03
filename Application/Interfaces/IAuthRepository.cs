using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IAuthRepository
    {
        Task<Employee?> GetByPhoneAsync(string phone);

        Task SaveChangesAsync();
    }
}
