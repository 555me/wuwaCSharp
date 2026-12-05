using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.GenericPrompt.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoralePrompt : GenericPromptFloatTipsBase
{
	private class EComponent
	{
		public const int MainText = 0;

		public const int SubText = 1;

		public const int Area1 = 2;

		public const int Area2 = 3;

		public const int Area3 = 4;

		public const int Area4 = 5;

		public const int Area5 = 6;
	}

	public MoralePrompt(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		IMoralePromptData moralePromptData = (OpenParam as IPromptParamHub)?.ExtraParamObj as IMoralePromptData;
		ShowArea(moralePromptData.AreaId);
		EventSystem.Instance.Emit(EEventName.OnMoralePromptShow);
	}

	private void ShowArea(EMoraleAreaType areaId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		int? num = null;
		switch ((int)areaId)
		{
		case 0:
			num = 2;
			break;
		case 1:
			num = 3;
			break;
		case 2:
			num = 4;
			break;
		case 3:
			num = 5;
			break;
		case 4:
			num = 6;
			break;
		}
		if (num.HasValue)
		{
			GetItem(num.Value).SetUIActive(true);
		}
	}
}
