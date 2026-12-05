using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlFighterServerData
{
	private readonly DangoBrawlFighterInfo ServerData;

	public int Uid => ServerData.FighterUId;

	public DangoBrawlFightCamp Camp
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ServerData.Camp;
		}
	}

	public int RoleConfigId => ServerData.RoleConfigId;

	public int MaxHp => GetAttr(0);

	public int Cost => GetAttr(2);

	public DangoBrawlFighterServerData(DangoBrawlFighterInfo data)
	{
		ServerData = data;
	}

	public int GetAttr(int attrId)
	{
		return ((IReadOnlyDictionary<int, int>)ServerData.InitFinalAttrs).GetValueOrDefault(attrId, 0);
	}

	public void SetFinalAttrs(MapField<int, int> map)
	{
		foreach (KeyValuePair<int, int> item in map)
		{
			ServerData.InitFinalAttrs[item.Key] = item.Value;
		}
	}
}
