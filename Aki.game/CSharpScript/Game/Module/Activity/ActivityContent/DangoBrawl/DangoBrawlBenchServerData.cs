using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBenchServerData
{
	private DangoBrawlBenchItemInfo[] InfoList = Array.Empty<DangoBrawlBenchItemInfo>();

	private readonly Dictionary<int, DangoBrawlBenchItemServerData> ItemMap = new Dictionary<int, DangoBrawlBenchItemServerData>();

	public DangoBrawlBenchItemInfo[] MyInfoList
	{
		get
		{
			return InfoList;
		}
		set
		{
			InfoList = value;
			ItemMap.Clear();
			foreach (DangoBrawlBenchItemInfo val in value)
			{
				int uid = val.Inst.Uid;
				ItemMap[uid] = new DangoBrawlBenchItemServerData(val);
			}
		}
	}

	public List<DangoBrawlBenchItemServerData> GetItemList()
	{
		return new List<DangoBrawlBenchItemServerData>(ItemMap.Values);
	}

	public static DangoBrawlBenchItemServerData MakeData(int uid, int configId)
	{
		DangoBrawlBenchItemInfo val = DangoBrawlBenchItemInfo.Create();
		DangoBrawlBaseItemInfo val2 = DangoBrawlBaseItemInfo.Create();
		val2.Uid = uid;
		val2.ConfigId = configId;
		val.Inst = val2;
		return new DangoBrawlBenchItemServerData(val);
	}
}
