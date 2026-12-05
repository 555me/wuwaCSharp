using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisTipsEndLessStartView : TetrisTipsBaseView
{
	private static class EComponents
	{
		public const int TxtContent = 0;
	}

	private const int ACHIEVEMENT_ID = 101119;

	private bool IsActivityEndlessLevel;

	public TetrisTipsEndLessStartView(UiViewInfo viewInfo)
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

	protected override void OnStart()
	{
		if (OpenParam is bool isActivityEndlessLevel)
		{
			IsActivityEndlessLevel = isActivityEndlessLevel;
		}
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	private void Refresh()
	{
		if (IsActivityEndlessLevel)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "Tetristext_16");
			return;
		}
		AchievementData achievementData = AchievementModel.Instance.GetAchievementData(101119);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), (achievementData == null || achievementData.GetFinishState() != EAchievementStateEnum.UnFinished) ? "Tetristext_16" : "Tetristext_15");
	}
}
