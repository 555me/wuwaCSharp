using System.Collections.Generic;

namespace CSharpScript.Game.World.Define;

public class ClientEntityContainer
{
	private readonly Dictionary<int, ClientEntityInfo> ClientEntityMap = new Dictionary<int, ClientEntityInfo>();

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
}
