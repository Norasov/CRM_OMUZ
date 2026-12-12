using Domain.Entities;

namespace Application.Interfaces;

public interface IGroupRepository
{
    Task<bool> AddGroup(Group group);
    Task<bool> DeletedGroup(int id);
    Task<bool> UpdateGroup(int id, Group group);
    Task<Group> GetGroup(int id);
    Task<List<Group>> GetGroups();
}
