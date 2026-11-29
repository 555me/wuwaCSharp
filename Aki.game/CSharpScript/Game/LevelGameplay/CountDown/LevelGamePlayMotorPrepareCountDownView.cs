using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.CountDown;

public class LevelGamePlayMotorPrepareCountDownView : UiViewBase, IUiViewResource
{
	private class EViewComponent
	{
		public const int TextTip = 0;
	}

	public LevelGamePlayMotorPrepareCountDownView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public string GetExtraResourceId(object? param)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!(param is ILevelGamePlayPrepareCountDownViewParams { UiStyle: not null } levelGamePlayPrepareCountDownViewParams))
		{
			return "";
		}
		if (LevelGamePlayPrepareCountDownDefine.countDownUiStyleToResourceId.TryGetValue(levelGamePlayPrepareCountDownViewParams.UiStyle.Value, out string value))
		{
			return value;
		}
		return "";
	}

	protected override void OnStart()
	{
		if (OpenParam is ILevelGamePlayPrepareCountDownViewParams { TidText: not null } levelGamePlayPrepareCountDownViewParams)
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(levelGamePlayPrepareCountDownViewParams.TidText);
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(configTextByKey, true);
			}
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		EventSystem.Instance.Emit(EEventName.LevelGamePlayPrepareCountDownEnd);
		CloseMe();
	}
}
