using System.Collections.Generic;

public class RoleAttributeData(int roleId) : RoleModuleDataBase(roleId)
{
	protected Dictionary<int, int> RoleBaseAttr = new Dictionary<int, int>();

	protected Dictionary<int, int> RoleAddAttr = new Dictionary<int, int>();

	public void SetRoleBaseAttr(int key, int value)
	{
		RoleBaseAttr[key] = value;
	}

	public int GetRoleBaseAttr(int key)
	{
		if (!RoleBaseAttr.TryGetValue(key, out var value))
		{
			return 0;
		}
		return value;
	}

	public void ClearRoleBaseAttr()
	{
		RoleBaseAttr.Clear();
	}

	public void SetRoleAddAttr(int key, int value)
	{
		RoleAddAttr[key] = value;
	}

	public int GetRoleAddAttr(int key)
	{
		if (!RoleAddAttr.TryGetValue(key, out var value))
		{
			return 0;
		}
		return value;
	}

	public void ClearRoleAddAttr()
	{
		RoleAddAttr.Clear();
	}

	public Dictionary<int, int> GetOldRoleBaseAttr()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int key in RoleBaseAttr.Keys)
		{
			dictionary[key] = 0;
		}
		return dictionary;
	}

	public Dictionary<int, int> GetOldRoleAddAttr()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int key in RoleAddAttr.Keys)
		{
			dictionary[key] = 0;
		}
		return dictionary;
	}

	public Dictionary<int, int> GetBaseAttrList()
	{
		return RoleBaseAttr;
	}

	public Dictionary<int, int> GetAddAttrList()
	{
		return RoleAddAttr;
	}

	public int GetAttrValueById(int id)
	{
		int num = 0;
		if (RoleBaseAttr.TryGetValue(id, out var value))
		{
			num += value;
		}
		if (RoleAddAttr.TryGetValue(id, out var value2))
		{
			num += value2;
		}
		return num;
	}
}
