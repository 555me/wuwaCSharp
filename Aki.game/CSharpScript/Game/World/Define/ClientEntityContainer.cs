using System.Collections.Generic;

namespace CSharpScript.Game.World.Define;

public class ClientEntityContainer
{
	private readonly Dictionary<int, ClientEntityInfo> ClientEntityMap = new Dictionary<int, ClientEntityInfo>();

	private readonly Dictionary<int, ClientEntityInfo> CachedClientEntityMap = new Dictionary<int, ClientEntityInfo>();

	public bool AddClientEntity(int pbDataId, EClientEntityFlag flag)
	{
		if (ClientEntityMap.ContainsKey(pbDataId))
		{
			return false;
		}
		ClientEntityInfo clientEntityInfo = new ClientEntityInfo();
		clientEntityInfo.ClientEntityFlag = flag;
		clientEntityInfo.CreatureDataId = 0L;
		clientEntityInfo.PbDataId = pbDataId;
		ClientEntityMap[pbDataId] = clientEntityInfo;
		return true;
	}

	public ClientEntityInfo? GetClientEntityInfo(int pbDataId)
	{
		ClientEntityMap.TryGetValue(pbDataId, out ClientEntityInfo value);
		return value;
	}

	public Dictionary<int, ClientEntityInfo> GetAllClientEntityInfos()
	{
		return ClientEntityMap;
	}

	public bool HasClientEntity(int pbDataId)
	{
		return ClientEntityMap.ContainsKey(pbDataId);
	}

	public bool RemoveClientEntity(int pbDataId)
	{
		return ClientEntityMap.Remove(pbDataId);
	}

	public bool CacheClientEntity(int pbDataId)
	{
		if (!ClientEntityMap.Remove(pbDataId, out ClientEntityInfo value))
		{
			return false;
		}
		value.ClientEntityFlag = EClientEntityFlag.None;
		value.CreatureDataId = 0L;
		value.EntityId = 0;
		CachedClientEntityMap[pbDataId] = value;
		return true;
	}

	public bool RemoveCachedClientEntity(int pbDataId)
	{
		return CachedClientEntityMap.Remove(pbDataId);
	}

	public List<int> RestoreCachedClientEntities(EClientEntityFlag flag)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ClientEntityInfo> item in CachedClientEntityMap)
		{
			if (!ClientEntityMap.ContainsKey(item.Key))
			{
				ClientEntityInfo value = item.Value;
				value.ClientEntityFlag = flag;
				value.CreatureDataId = 0L;
				value.EntityId = 0;
				ClientEntityMap[item.Key] = value;
				list.Add(item.Key);
			}
		}
		CachedClientEntityMap.Clear();
		return list;
	}

	public void ClearCachedClientEntities()
	{
		CachedClientEntityMap.Clear();
	}
}
