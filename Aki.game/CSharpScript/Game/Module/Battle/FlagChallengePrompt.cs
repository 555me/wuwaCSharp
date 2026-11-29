using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.GenericPrompt.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class FlagChallengePrompt : GenericPromptFloatTipsBase
{
	private enum EComponent
	{
		MainText,
		SubText,
		Area1,
		Area2,
		Area3,
		Area4,
		Area5
	}

	public FlagChallengePrompt(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		_003C_003Ey__InlineArray5<EComponent> buffer = default;
		buffer[0] = EComponent.Area1;
		buffer[1] = EComponent.Area2;
		buffer[2] = EComponent.Area3;
		buffer[3] = EComponent.Area4;
		buffer[4] = EComponent.Area5;
		Span<EComponent> span = buffer;
		for (int i = 0; i < span.Length; i++)
		{
			EComponent name = span[i];
			UUIItem? item = GetItem((int)name);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		FlagChallengePromptData flagChallengePromptData = (OpenParam as IPromptParamHub)?.ExtraParamObj as FlagChallengePromptData;
		ShowArea(flagChallengePromptData.AreaId);
	}

	private void ShowArea(EMoraleAreaType areaId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected I4, but got Unknown
		EComponent? eComponent = null;
		int areaIndex = 0;
		switch ((int)areaId)
		{
		case 0:
			eComponent = EComponent.Area1;
			areaIndex = 1;
			break;
		case 1:
			eComponent = EComponent.Area2;
			areaIndex = 2;
			break;
		case 2:
			eComponent = EComponent.Area3;
			areaIndex = 3;
			break;
		case 3:
			eComponent = EComponent.Area4;
			areaIndex = 4;
			break;
		case 4:
			eComponent = EComponent.Area5;
			areaIndex = 5;
			break;
		}
		UUIItem? item = GetItem((int)eComponent.Value);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		FlagChallengeBattleModel instance = FlagChallengeBattleModel.Instance;
		if (areaIndex == 0 || !instance.IsInFlagChallengeDungeon)
		{
			return;
		}
		FlagChallengeData flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(instance.ActivityId);
		if (flagChallengeData != null)
		{
			FlagChallengeAreaData flagChallengeAreaData = flagChallengeData.GetLevelAreaDataList(instance.LevelId)?.Find((FlagChallengeAreaData v) => v.Config.UiPos == areaIndex);
			if (flagChallengeAreaData != null)
			{
				instance.AreaId = flagChallengeAreaData.Id;
			}
		}
	}
}
