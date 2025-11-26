using Microsoft.EntityFrameworkCore;
using MedicalChatBot.Application.Common.Interfaces;
using MedicalChatBot.Domain.Entities;
using MedicalChatBot.Infrastructure.Data;

namespace MedicalChatBot.Infrastructure.Repositories;

public class ChatRoomRepository : IChatRoomRepository
{
    private readonly ApplicationDbContext _context;

    public ChatRoomRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ChatRoom?> GetByIdAsync(Guid id)
    {
        return await _context.ChatRooms.FindAsync(id);
    }

    public async Task<IEnumerable<ChatRoom>> GetAllAsync()
    {
        return await _context.ChatRooms.ToListAsync();
    }

    public async Task<ChatRoom> AddAsync(ChatRoom entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        _context.ChatRooms.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ChatRoom> UpdateAsync(ChatRoom entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _context.ChatRooms.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.ChatRooms.FindAsync(id);
        if (entity != null)
        {
            _context.ChatRooms.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<ChatRoom>> GetByUserIdAsync(Guid userId)
    {
        return await _context.ChatRooms
            .Where(cr => cr.UserId == userId && cr.IsActive)
            .OrderByDescending(cr => cr.UpdatedAt)
            .ToListAsync();
    }

    public async Task<ChatRoom?> GetWithMessagesAsync(Guid id)
    {
        return await _context.ChatRooms
            .Include(cr => cr.Messages.OrderBy(m => m.CreatedAt))
            .FirstOrDefaultAsync(cr => cr.Id == id);
    }

    public async Task<ChatRoom?> GetActiveRoomByUserIdAsync(Guid userId)
    {
        return await _context.ChatRooms
            .Where(cr => cr.UserId == userId && cr.IsActive)
            .OrderByDescending(cr => cr.UpdatedAt)
            .FirstOrDefaultAsync();
    }
}