using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchSkillCardItem : GridProxyAbstract<FloroRanchSkillData>
{
	private class EComponents
	{
		public const int SpriteSelected = 0;

		public const int TextureIcon = 1;

		public const int TextName = 2;

		public const int SpriteTagBg = 3;

		public const int TextTag = 4;

		public const int TextDescription = 5;

		public const int ItemLockPanel = 6;

		public const int TextLock = 7;

		public const int ItemEquipped = 8;

		public const int ToggleRoot = 9;

		public const int ItemNew = 10;
	}

	private FloroRanchSkillData? SkillData;

	public bool CanSelect;

	public EFloroRanchActivityDataType ActivityDataType;

	public Action<int>? OnToggleCallBack;

	public Func<int, bool>? OnCanExecuteChangeFunc;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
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
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(9);
		extendToggle.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		extendToggle.bToggleOnSelect = CanSelect;
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(5),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.FloroRanch,
			Style = ETermExplanationViewStyle.FloroRanch
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(5));
	}

	public override void Refresh(FloroRanchSkillData data, bool isSelected, int gridIndex)
	{
		SkillData = data;
		SetTextureByPath(data.Icon, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), data.Desc);
		GetText(5).bBestFit = false;
		((UUIItem)GetSprite(3)).useChangeColor = data.IsActiveSkill;
		string textStringId = (data.IsActiveSkill ? "FloroRanchActiveSkill" : "FloroRanchPassiveSkill");
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId);
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData(ActivityDataType);
		bool flag = !activityData.IsSkillUnlocked(data.Id);
		GetItem(6).SetUIActive(flag);
		if (flag)
		{
			string skillConditionText = activityData.GetSkillConditionText(data.Id);
			LguiUtil.Instance.SetLocalTextNew(GetText(7), skillConditionText);
		}
		int player = LocalStorage.GetPlayer(FloroRanchModel.Instance.GetSkillStorageKeyByActivityType(ActivityDataType), 0);
		GetItem(8).SetUIActive(player == data.Id);
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(activityData.IsSkillHasNewLabel(data.Id));
		}
	}

	private bool OnCanExecuteChange()
	{
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData(ActivityDataType);
		if (!CanSelect || !activityData.IsSkillUnlocked(SkillData.Id))
		{
			return false;
		}
		if (OnCanExecuteChangeFunc != null)
		{
			return OnCanExecuteChangeFunc(SkillData.Id);
		}
		return true;
	}

	private void OnClickToggle(EToggleState _)
	{
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if (OnToggleCallBack != null)
		{
			OnToggleCallBack(SkillData.Id);
		}
	}

	public override object GetKey(FloroRanchSkillData data, int displayIndex)
	{
		return data.Id;
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(9).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}
}
