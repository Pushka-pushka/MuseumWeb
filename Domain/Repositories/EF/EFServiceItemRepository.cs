using Microsoft.EntityFrameworkCore;
using MuseumWeb.Domain.Repositories.Abstract;

namespace MuseumWeb.Domain.Repositories.EF;

public class EFServiceItemRepository:IServiceItemRepository
{

    private readonly AppDbContext _context;

    public EFServiceItemRepository(AppDbContext context)
    {
        _context = context;
    }
    public IQueryable<ServiceItem> GetServiceItems()
    {
        return _context.ServiceItems;
    }

    public ServiceItem GetServiceItemById(Guid id)
    {
        return _context.ServiceItems.FirstOrDefault(s => s.Id == id);
    }

    public void SaveServiceItem(ServiceItem entity)
    {
        if (entity.Id == default)
        {
            _context.Entry(entity).State = EntityState.Added;
        }
        else
        {
            _context.Entry(entity).State = EntityState.Modified;
        }
    }

    public void DeleteServiceItem(Guid id)
    {
        _context.ServiceItems.Remove(new ServiceItem() { Id = id });
        _context.SaveChanges();
    }
}