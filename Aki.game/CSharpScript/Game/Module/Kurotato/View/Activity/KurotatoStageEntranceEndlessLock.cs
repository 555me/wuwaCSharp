using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoStageEntranceEndlessLock : UiPanelBase
{
	private enum ELockComponents
	{
		UpText,
		DownText
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void RefreshView()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		KurotatoLevelGroup value = KurotatoConfig.Instance.GetLevelGroupConfig(3).Value;
		int levelId = value.LevelId;
		if (levelId <= 0)
		{
			return;
		}
		KurotatoActivityData activityData = KurotatoActivityController.Instance.GetActivityData();
		KurotatoLevelData kurotatoLevelData = activityData.GetKurotatoLevelData(levelId);
		if (kurotatoLevelData != null)
		{
			if (!kurotatoLevelData.IsReachUnlockTime())
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Kurotato_Level_Select_UnlockTip2", (string)null);
				long endlessLevelUnlockTime = activityData.GetEndlessLevelUnlockTime();
				string remainTimeText = ActivityModel.Instance.GetRemainTimeText(endlessLevelUnlockTime, localTextNew);
				GetText(1).SetText(remainTimeText, true);
			}
			else
			{
				KurotatoLevel value2 = KurotatoConfig.Instance.GetLevelConfig(levelId).Value;
				KurotatoLevel value3 = KurotatoConfig.Instance.GetLevelConfig(value2.PerId).Value;
				string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(value3.Name);
				LguiUtil.Instance.SetLocalTextNew(GetText(1), "Kurotato_Level_Select_UnlockTip", new _003C_003Ez__ReadOnlySingleElementList<object>(multiTextByKey));
			}
		}
	}
}
