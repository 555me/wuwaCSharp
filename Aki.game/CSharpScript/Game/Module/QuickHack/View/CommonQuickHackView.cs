using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack.View;

public class CommonQuickHackView : QuickHackViewBase
{
	private class EComponentType
	{
		public const int RamTitleText = 0;

		public const int RamBarLayout = 1;

		public const int RamItem = 2;

		public const int TipItem = 3;

		public const int TipText = 4;

		public const int SkillPanelLayout = 5;

		public const int SkillItem = 6;

		public const int InfoPanelItem = 7;

		public const int InfoTitleText = 8;

		public const int InfoTagBgSprite = 9;

		public const int InfoTagText = 10;

		public const int InfoDurationText = 11;

		public const int InfoUploadText = 12;

		public const int InfoDescText = 13;

		public const int UseSkillButton = 14;

		public const int FinishButton = 15;

		public const int LeftButton = 16;

		public const int RightButton = 17;

		public const int UnlockItem = 18;

		public const int LockItem = 19;

		public const int TargetItem = 20;

		public const int DurationLimitItem = 21;

		public const int DurationLimitText = 22;

		public const int DurationLimitBarSprite = 23;

		public const int RamSpriteDarkBlue = 24;

		public const int RamSpriteBlue = 25;

		public const int RamSpriteRedA = 26;

		public const int RamSpriteRedB = 27;

		public const int UseSkillKeyItem = 28;

		public const int InfoLineItem = 29;

		public const int SkillItem2 = 30;

		public const int SkillItem3 = 31;

		public const int SkillItem4 = 32;
	}

	public CommonQuickHackView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 33;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (23, typeof(UUISprite));
		num2++;
		span[num2] = (24, typeof(UUISprite));
		num2++;
		span[num2] = (25, typeof(UUISprite));
		num2++;
		span[num2] = (26, typeof(UUISprite));
		num2++;
		span[num2] = (27, typeof(UUISprite));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (14, new Action(OnUseSkillClick));
		num++;
		span2[num] = (15, new Action(OnFinishClick));
		num++;
		span2[num] = (16, new Action(OnLeftClick));
		num++;
		span2[num] = (17, new Action(OnRightClick));
		BtnBindInfo = list2;
	}

	protected override int GetUiComponentType(EQuickHackUiType uiType)
	{
		return uiType switch
		{
			EQuickHackUiType.RamItem => 2, 
			EQuickHackUiType.SkillPanelLayout => 5, 
			EQuickHackUiType.RamTitleText => 0, 
			EQuickHackUiType.TipItem => 3, 
			EQuickHackUiType.TipText => 4, 
			EQuickHackUiType.InfoTitleText => 8, 
			EQuickHackUiType.InfoTagText => 10, 
			EQuickHackUiType.InfoDescText => 13, 
			EQuickHackUiType.InfoDurationText => 11, 
			EQuickHackUiType.InfoUploadText => 12, 
			EQuickHackUiType.DurationLimitItem => 21, 
			EQuickHackUiType.DurationLimitText => 22, 
			EQuickHackUiType.DurationLimitBarSprite => 23, 
			EQuickHackUiType.TargetItem => 20, 
			EQuickHackUiType.RamSpriteDarkBlue => 24, 
			EQuickHackUiType.RamSpriteBlue => 25, 
			EQuickHackUiType.RamSpriteRedA => 26, 
			EQuickHackUiType.RamSpriteRedB => 27, 
			EQuickHackUiType.UseSkillKeyItem => 28, 
			EQuickHackUiType.InfoLineItem => 29, 
			_ => -1, 
		};
	}

	protected override void RefreshInput(bool enable)
	{
		if (enable)
		{
			InputDistributeController.Instance.BindAxis("WheelAxis", OnInputWheelAxis);
		}
		else
		{
			InputDistributeController.Instance.UnBindAxis("WheelAxis", OnInputWheelAxis);
		}
	}

	protected override void OnUpdateCurrentSkillCanUse(bool canUse)
	{
		((UUISelectableComponent)GetButton(14)).SetSelfInteractive(canUse);
	}

	protected override string GetSelectSkillAudioPath()
	{
		return "play_ui_focus_mode_scanning_choice";
	}

	protected override List<UUIItem> GetSkillItems()
	{
		return new List<UUIItem>
		{
			GetItem(6),
			GetItem(30),
			GetItem(31),
			GetItem(32)
		};
	}

	private void OnUseSkillClick()
	{
		UseCurrentSkill();
		if (!QuickHackController.Instance.CheckRamEnoughUseAnySkill())
		{
			QuickHackController.Instance.InteractFinish();
		}
	}

	private void OnFinishClick()
	{
		QuickHackController.Instance.InteractFinish();
	}

	private void OnLeftClick()
	{
		QuickHackController.Instance.LookAtNextEnableLockTarget(isLeft: true);
	}

	private void OnRightClick()
	{
		QuickHackController.Instance.LookAtNextEnableLockTarget(isLeft: false);
	}

	private void OnInputWheelAxis(string name, float value, InputIdentification inputIdentification)
	{
		if (value != 0f)
		{
			List<QuickHackSkillInstance> currentSkillList = QuickHackModel.Instance.CurrentSkillList;
			if (currentSkillList != null && currentSkillList.Count != 0)
			{
				AudioSystem.Instance.PostEvent("play_ui_focus_mode_scanning_choice");
				QuickHackController.Instance.SelectNextSkill(value < 0f, checkSkillCanUse: false);
			}
		}
	}
}
