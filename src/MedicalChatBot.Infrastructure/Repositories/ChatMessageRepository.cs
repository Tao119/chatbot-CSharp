using Microsoft.EntityFrameworkCore;
using MedicalChatBot.Application.Common.Interfaces;
using MedicalChatBot.Domain.Entities;
using MedicalChatBot.Infrastructure.Data;

namespace MedicalChatBot.Infrastructure.Repositories;

public class ChatMessageRepository : IChatMessageRepository
{
    private readonly ApplicationDbContext _context;

    public ChatMessageRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ChatMessage?> GetByIdAsync(Guid id)
    {
        return await _context.ChatMessages.FindAsync(id);
    }

    public async Task<IEnumerable<ChatMessage>> GetAllAsync()
    {
        return await _context.ChatMessages.ToListAsync();
    }

    public async Task<ChatMessage> AddAsync(ChatMessage entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        _context.ChatMessages.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ChatMessage> UpdateAsync(ChatMessage entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _context.ChatMessages.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.ChatMessages.FindAsync(id);
        if (entity != null)
        {
            _context.ChatMessages.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<ChatMessage>> GetByChatRoomIdAsync(Guid chatRoomId)
    {
        return await _context.ChatMessages
            .Where(cm => cm.ChatRoomId == chatRoomId)
            .OrderBy(cm => cm.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ChatMessage>> GetRecentMessagesAsync(Guid chatRoomId, int count = 50)
    {
        return await _context.ChatMessages
            .Where(cm => cm.ChatRoomId == chatRoomId)
            .OrderByDescending(cm => cm.CreatedAt)
            .Take(count)
            .OrderBy(cm => cm.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ChatMessage>> SearchMessagesAsync(string searchTerm, Guid? chatRoomId = null)
    {
        var query = _context.ChatMessages.AsQueryable();

        if (chatRoomId.HasValue)
        {
            query = query.Where(cm => cm.ChatRoomId == chatRoomId.Value);
        }

        return await query
            .Where(cm => cm.Content.Contains(searchTerm))
            .OrderByDescending(cm => cm.CreatedAt)
            .ToListAsync();
    }
}