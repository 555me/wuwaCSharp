using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueArchiveInfoData
{
	public int SlotId;

	public int Index;

	public bool HasData;

	public int InstId;

	public int SeasonId;

	public List<int> RoleIds = new List<int>();

	public RoguelikeInfo? RoguelikeInfo;

	public int ShowIndex => Index + 1;

	public void Update(RogueArchiveInfo archiveInfo)
	{
		SlotId = archiveInfo.SlotId;
		HasData = archiveInfo.HasData;
		InstId = archiveInfo.InstId;
		SeasonId = archiveInfo.SeasonId;
		RoleIds = new List<int>((IEnumerable<int>)archiveInfo.RoleIds);
		if (archiveInfo.RoguelikeInstInfo != null)
		{
			RoguelikeInfo = new RoguelikeInfo(archiveInfo.RoguelikeInstInfo);
		}
		else
		{
			RoguelikeInfo = null;
		}
		if (RoguelikeInfo == null || archiveInfo.Attributes == null)
		{
			return;
		}
		foreach (int key in archiveInfo.Attributes.Keys)
		{
			int num = (archiveInfo.Attributes.ContainsKey(key) ? archiveInfo.Attributes[key] : 0);
			if (num != 0)
			{
				RoguelikeInfo.AttributeDict[Convert.ToInt32(key)] = num;
			}
		}
	}
}
