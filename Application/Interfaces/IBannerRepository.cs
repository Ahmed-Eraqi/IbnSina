using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces;

public interface IBannerRepository
{
    Task<List<Banner>> GetActiveAsync();
    Task<List<Banner>> GetAllAsync();
    Task<Banner?> GetByIdAsync(int id);
    Task AddAsync(Banner banner);
    Task DeleteAsync(Banner banner);
    Task SaveChangesAsync();
}
