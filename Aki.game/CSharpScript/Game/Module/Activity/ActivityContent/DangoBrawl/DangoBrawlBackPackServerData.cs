using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBackPackServerData
{
	private DangoBrawlNormalBagItemInfo[] InfoList = Array.Empty<DangoBrawlNormalBagItemInfo>();

	private readonly Dictionary<int, DangoBrawlBackPackItemServerData> ItemMap = new Dictionary<int, DangoBrawlBackPackItemServerData>();

	public DangoBrawlNormalBagItemInfo[] MyInfoList
	{
		get
		{
			return InfoList;
		}
		set
		{
			InfoList = value;
			ItemMap.Clear();
			foreach (DangoBrawlNormalBagItemInfo val in value)
			{
				int uid = val.Inst.Uid;
				ItemMap[uid] = new DangoBrawlBackPackItemServerData(val);
			}
		}
	}

	public List<DangoBrawlBackPackItemServerData> GetItemList()
	{
		return new List<DangoBrawlBackPackItemServerData>(ItemMap.Values);
	}
}
