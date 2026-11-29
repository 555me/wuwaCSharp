using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence;

public static class SequenceMouthAnimUtil
{
	public static string? GetSequenceMouthAnimKey(ITalkItem? talkItem)
	{
		if (!ShouldApplySequenceMouthAnim(talkItem))
		{
			return null;
		}
		if (!StringUtils.IsEmpty(talkItem.PlotLineKey))
		{
			return talkItem.PlotLineKey;
		}
		if (!StringUtils.IsEmpty(talkItem.TidTalk))
		{
			return talkItem.TidTalk;
		}
		return null;
	}

	public static List<int> GetSequenceMouthAnimSpeakerIds(ITalkItem? talkItem, TArray<int>? unisonIdList = null)
	{
		List<int> list = new List<int>();
		AddMouthAnimSpeakerId(list, (talkItem != null) ? talkItem.WhoId : ((int?)null));
		if (unisonIdList != null)
		{
			for (int i = 0; i < unisonIdList.Num(); i++)
			{
				AddMouthAnimSpeakerId(list, unisonIdList.Get(i));
			}
		}
		return list;
	}

	private static bool ShouldApplySequenceMouthAnim(ITalkItem? talkItem)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		if (talkItem == null || talkItem.PlayVoice != true)
		{
			return false;
		}
		ITalkItemDialog val = (ITalkItemDialog)(object)((talkItem is ITalkItemDialog) ? talkItem : null);
		if (val == null)
		{
			return true;
		}
		ITalkItemStyle style = val.Style;
		if (style == null || (int)style.Type > 0)
		{
			return val.NoMouthAnim != true;
		}
		return false;
	}

	private static void AddMouthAnimSpeakerId(List<int> idList, int? id)
	{
		if (id.HasValue && !(id <= 0) && !idList.Contains(id.Value))
		{
			idList.Add(id.Value);
		}
	}
}
