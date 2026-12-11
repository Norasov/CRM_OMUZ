using System.Text.RegularExpressions;
using Domain.Entities;

namespace Application.Interfaces;

public interface IGroupRepository
{
    Task<bool> AddGroup(Groups group);
    Task<bool> DeletedGroup(int id);
    Task<bool> UpdateGroup(int id, Groups group);
    Task<Group> GetGroup(int id);
    Task<List<Group>> GetGroups();
}
