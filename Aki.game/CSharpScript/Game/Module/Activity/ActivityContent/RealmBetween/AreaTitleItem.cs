using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Area;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class AreaTitleItem : SyncGridProxyAbstract<RealmBetweenAreaData>
{
	private LevelSequencePlayer? TitleSequencePlayer;

	protected ActivityRealmBetweenData ActivityBaseData;

	public AreaTitleItem(ActivityRealmBetweenData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		TitleSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(RealmBetweenAreaData areaData)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		Area value = AreaConfig.Instance.GetAreaInfo(areaData.AreaId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Title);
		bool uIActive = true;
		foreach (int item in areaData.TravelTaskIdSet)
		{
			if (!ActivityBaseData.AreaTaskMap.TryGetValue(item, out ActivityTaskData value2) || value2.Status != EActivityTaskState.FinishedAndClaimed)
			{
				uIActive = false;
				break;
			}
		}
		UUIText text = GetText(1);
		bool flag = !areaData.IsUnlock;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		UUITexture texture = GetTexture(0);
		bool flag2 = !areaData.IsUnlock;
		val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag2, ref val);
		GetItem(2).SetUIActive(!areaData.IsUnlock);
		GetItem(3).SetUIActive(uIActive);
	}

	public void PlayUnlockAnim()
	{
		TitleSequencePlayer?.PlayLevelSequenceByName("Unlock", blockClick: true);
	}

	protected override void OnBeforeDestroy()
	{
		TitleSequencePlayer?.Clear();
		TitleSequencePlayer = null;
	}
}
