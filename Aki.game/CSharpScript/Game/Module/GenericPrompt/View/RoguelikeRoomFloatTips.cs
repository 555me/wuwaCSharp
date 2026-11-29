using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class RoguelikeRoomFloatTips : GenericPromptFloatTipsBase
{
	private class ERoguelikeRoomFloatTipsDefine
	{
		public const int Icon = 2;
	}

	public RoguelikeRoomFloatTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUISprite)));
	}

	protected override void SetMainText(params IReadOnlyList<object?> param)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			LguiUtil.Instance.SetLocalTextNew(MainText, "RoguelikeRoomFloatTips_Normal", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				WeeklyRogueModel.Instance.CurrentLayer,
				WeeklyRogueModel.Instance.MaxLayer
			}));
			LguiUtil.Instance.SetLocalTextNew(ExtraText, "RoguelikeRoomFloatTips_NormalDesc");
			return;
		}
		bool flag = RoguelikeModel.Instance.CurRoomType == (Nullable)0;
		((UUIItem)MainText).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(MainText, "RoguelikeRoomFloatTips_Normal", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				RoguelikeModel.Instance.CurRoomCount,
				RoguelikeModel.Instance.TotalRoomCount
			}));
		}
	}

	protected override void SetExtraText(params IReadOnlyList<object?> param)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected I4, but got Unknown
		((UUIItem)GetSprite(2)).SetUIActive(false);
		Nullable curRoomType = RoguelikeModel.Instance.CurRoomType;
		if (curRoomType.HasValue)
		{
			RoguelikeRoomType valueOrDefault = curRoomType.GetValueOrDefault();
			switch ((int)valueOrDefault)
			{
			case 0:
				LguiUtil.Instance.SetLocalTextNew(ExtraText, "RoguelikeRoomFloatTips_NormalDesc");
				break;
			case 2:
				LguiUtil.Instance.SetLocalTextNew(ExtraText, "RoguelikeRoomFloatTips_NoHeadDesc");
				break;
			case 1:
				LguiUtil.Instance.SetLocalTextNew(ExtraText, "RoguelikeRoomFloatTips_SpecialDesc");
				break;
			}
		}
	}
}
