using Domain;
namespace Infrastructure;

public class GroupServices
{
    private List<Group> groups = new List<Group>();

    public List<Group> GetGroups()
    {
        return groups;
    }

    public void CreateGroup(Group group)
    {
        groups.Add(group);
    }

    public void UpdateGroup(int id, string name, string description)
    {
        foreach (var item in groups)
        {
            if (item.Id == id)
            {
                item.Name = name;
                item.Description = description;
                return;
            }
        }
    }

    public void DeleteGroup(int id)
    {
        foreach (var item in groups)
        {
            if (item.Id == id)
            {
                groups.Remove(item);
                return;
            }
        }
    }
    // public void DeleteGroup1(int id)
    // {
    //     groups.RemoveAll(x => x.Id == id);
    // }
}