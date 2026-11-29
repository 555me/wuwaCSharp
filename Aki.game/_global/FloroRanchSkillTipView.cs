using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchSkillTipView : UiViewBase
{
	private class EComponent
	{
		public const int CloseButton = 0;

		public const int SkillIcon = 1;

		public const int SkillName = 2;

		public const int SkillTagSprite = 3;

		public const int SkillTagText = 4;

		public const int SkillDesc = 5;

		public const int RootItem = 6;

		public const int UseCountItem = 7;

		public const int UseTimeCount = 8;

		public const int DepletedItem = 9;

		public const int UseButton = 10;
	}

	private FloroRanchEntityBase? SkillEntity;

	public FloroRanchSkillTipView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnCloseButtonClick));
		num++;
		span2[num] = (10, new Action(OnUseButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(5),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.FloroRanch,
			Style = ETermExplanationViewStyle.FloroRanch
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnBeforeShow()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		SkillEntity = OpenParam as FloroRanchEntityBase;
		FloroRanchRoleSkillDataComponent floroRanchRoleSkillDataComponent = SkillEntity.CheckGetComponent<FloroRanchRoleSkillDataComponent>();
		FloroRanchSkillData skillData = floroRanchRoleSkillDataComponent.SkillData;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), skillData.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), skillData.Desc);
		((UUIItem)GetSprite(3)).useChangeColor = skillData.IsActiveSkill;
		string textStringId = (skillData.IsActiveSkill ? "FloroRanchActiveSkill" : "FloroRanchPassiveSkill");
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId);
		SetTextureShowUntilLoaded(skillData.Icon, GetTexture(1));
		GetItem(6).SetUIActive(true);
		GetItem(7).SetUIActive(floroRanchRoleSkillDataComponent.CanUseCount > 0);
		GetItem(9).SetUIActive(floroRanchRoleSkillDataComponent.CanUseCount <= 0);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "Farm_SkillTimes", new _003C_003Ez__ReadOnlySingleElementList<object>(floroRanchRoleSkillDataComponent.CanUseCount));
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(floroRanchRoleSkillDataComponent.CanUseSkill());
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(5));
	}

	private void OnUseButtonClick()
	{
		if (!FloroRanchGamePlayModel.Instance.CanFsmInsertSkillTask())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("FloroRanchSkillCantUse");
			return;
		}
		int activityId = FloroRanchGamePlayModel.Instance.ActivityId;
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		FloroRanchController.Instance.SendFloroRanchExecuteSkillPlayRequest(activityId, subInstanceId, OnUseSkillFinish);
	}

	private void OnCloseButtonClick()
	{
		CloseMe();
	}

	private void OnUseSkillFinish(bool isSuccess)
	{
		if (isSuccess && !IsDestroyOrDestroying)
		{
			if (UiManager.Instance.GetViewByName(EUiViewName.FloroRanchGamePlayView) is FloroRanchGamePlayView floroRanchGamePlayView)
			{
				floroRanchGamePlayView.PlayFloroAudio(EFloroRanchAudioType.Skill);
			}
			CloseMe();
		}
	}
}
