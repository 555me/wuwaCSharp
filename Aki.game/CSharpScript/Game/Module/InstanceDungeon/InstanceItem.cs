using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceItem : UiPanelBase
{
	public UUIExtendToggle? ExtendToggle;

	private Action<int, UUIExtendToggle, InstanceDetectionDynamicData?>? OnClickCallback;

	private Func<int, bool>? InstanceCanExecuteChange;

	private int InstanceId;

	private InstanceDungeonViewModelBase? ParentModel;

	protected override void OnRegisterComponent()
	{
		ParentModel = OpenParam as InstanceDungeonViewModelBase;
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggleTextureTransition));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickExtendToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ExtendToggle = GetExtendToggle(0);
		ExtendToggle.SetToggleState((EToggleState)0, false, false, false);
		EventSystem.Instance.Add<int>(EEventName.OnChallengeInstanceRedDot, OnChallengeInstanceRedDot);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnChallengeInstanceRedDot, OnChallengeInstanceRedDot);
	}

	private void OnChallengeInstanceRedDot(int instanceId)
	{
		if (InstanceId == instanceId)
		{
			UpdateRedDot();
		}
	}

	public UUIText GetTitleText()
	{
		return GetText(2);
	}

	public void Update(int data, bool isSelect, bool isShow)
	{
		InstanceId = data;
		ExtendToggle.SetToggleStateForce((EToggleState)(isSelect ? 1 : 0), false, false, false);
		((FScriptDelegate)ExtendToggle.CanExecuteChange).Unbind();
		ExtendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		if (isSelect && OnClickCallback != null)
		{
			OnClickCallback(InstanceId, ExtendToggle, null);
		}
		if (isShow)
		{
			UpdateLockOrFirstReward();
			UpdateLevel();
			UpdateIcon();
			UpdateTextureTransition();
			UpdateRedDot();
		}
	}

	private void UpdateLockOrFirstReward()
	{
		if (InstanceDungeonEntranceController.Instance.GetInstanceItemLockStateGetter(InstanceId))
		{
			GetItem(3).SetUIActive(true);
			GetItem(4).SetUIActive(false);
		}
		else if (ParentModel.IsFinishInstance(InstanceId))
		{
			GetItem(3).SetUIActive(false);
			GetItem(4).SetUIActive(true);
		}
		else
		{
			GetItem(3).SetUIActive(false);
			GetItem(4).SetUIActive(false);
		}
	}

	private void UpdateLevel()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceId);
		int recommendLevel = InstanceDungeonConfig.Instance.GetRecommendLevel(InstanceId, WorldLevelModel.Instance.CurWorldLevel);
		InstanceDungeon value = config.Value;
		Dictionary<int, string> dictionary = value.SubTitle();
		if (dictionary != null && dictionary.Count > 0)
		{
			int? num = null;
			string textStringId = null;
			foreach (var (value2, text2) in dictionary)
			{
				num = value2;
				textStringId = text2;
			}
			if (num == 1)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId);
			}
			else if (num == 2)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(2), "RecommendLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(recommendLevel));
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(2), "InstanceDungeonRecommendLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(recommendLevel));
		}
	}

	private void UpdateIcon()
	{
		string instanceDetectItemIcon = ParentModel.GetInstanceDetectItemIcon(InstanceId);
		if (string.IsNullOrWhiteSpace(instanceDetectItemIcon))
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		SetTextureByPath(instanceDetectItemIcon, GetTexture(1));
	}

	private void UpdateTextureTransition()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		string text = ParentModel?.GetInstanceItemTextureBg(InstanceId) ?? "";
		if (!string.IsNullOrWhiteSpace(text))
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
			SetExtendToggleTextureTransitionByPath(resourcePath, GetUiExtendToggleTextureTransition(5), (EToggleTransitionState)0);
		}
	}

	private void UpdateRedDot()
	{
		bool uIActive = ParentModel?.CheckInstanceItemHasRedDot(InstanceId) ?? false;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	public void BindClickCallback(Action<int, UUIExtendToggle, InstanceDetectionDynamicData?> onClickCallback)
	{
		OnClickCallback = onClickCallback;
	}

	public void BindCanExecuteChange(Func<int, bool> canExecuteChange)
	{
		InstanceCanExecuteChange = canExecuteChange;
	}

	private bool CanExecuteChange()
	{
		if (InstanceCanExecuteChange != null)
		{
			return InstanceCanExecuteChange(InstanceId);
		}
		return true;
	}

	private void OnClickExtendToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && OnClickCallback != null)
		{
			OnClickCallback(InstanceId, ExtendToggle, null);
		}
	}
}
