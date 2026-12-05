using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WeeklyRogueArtifactItem : GridProxyAbstract<RogueWeeklyEntry>
{
	private enum EComponents
	{
		ToggleItem,
		TexIcon,
		TxtName,
		TxtDesc,
		TagLayout,
		TagItem,
		NewItem
	}

	private GenericLayout<WeeklyRogueTagItem, int>? TagLayout;

	private RogueWeeklyEntry Data;

	private int ConfigId;

	public Action<int?>? OnSelectedChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClick)) };
	}

	protected override void OnStart()
	{
		TagLayout = new GenericLayout<WeeklyRogueTagItem, int>((UUILayoutBase)(object)GetHorizontalLayout(4), OnCreateTagItem);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.WeeklyRogueDescModeChange, (Action)OnDescModeChange);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.WeeklyRogueDescModeChange, (Action)OnDescModeChange);
	}

	public override void Refresh(RogueWeeklyEntry data, bool isSelected, int gridIndex)
	{
		Data = data;
		UpdateByConfigId(data.ConfigId);
	}

	private void OnClick(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		int? obj = (((int)GetExtendToggle(0).GetToggleState() == 1) ? new int?(GridIndex) : ((int?)null));
		OnSelectedChange?.Invoke(obj);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		WeeklyRogueModel.Instance.SelectEntry = Data;
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
		WeeklyRogueModel.Instance.SelectEntry = null;
	}

	private void OnDescModeChange()
	{
		if (ConfigId != 0)
		{
			RefreshDesc();
		}
	}

	private void RefreshDesc()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueWeeklyBuffPool = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(ConfigId);
		RogueWeeklyBuffPool value;
		if (!rogueWeeklyBuffPool.HasValue)
		{
			Log.Instance.Error((ELogModule)262, (ELogAuthor)35, "刷新周常肉鸽信物格子失败，找不到对应的配置", new ReadOnlySpan<(string, object)>(("ConfigId", (object)ConfigId)));
		}
		else if (WeeklyRogueModel.Instance.DescMode == EDescModel.SIMPLE)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			value = rogueWeeklyBuffPool.Value;
			instance.SetLocalTextNew(text, value.BuffDescSimple, WeeklyRogueModel.Instance.GetRogueWeeklyBuffDescParam(ConfigId));
		}
		else
		{
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(3);
			value = rogueWeeklyBuffPool.Value;
			instance2.SetLocalTextNew(text2, value.BuffDesc, WeeklyRogueModel.Instance.GetRogueWeeklyBuffDescParam(ConfigId));
		}
	}

	public void UpdateByConfigId(int configId)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = configId;
		Nullable rogueWeeklyBuffPool = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(configId);
		if (!rogueWeeklyBuffPool.HasValue)
		{
			Log.Instance.Error((ELogModule)262, (ELogAuthor)35, "刷新周常肉鸽信物格子失败，找不到对应的配置", new ReadOnlySpan<(string, object)>(("ConfigId", (object)configId)));
			return;
		}
		UUIItem? item = GetItem(6);
		RogueWeeklyEntry data = Data;
		bool? flag;
		if (data == null)
		{
			flag = null;
		}
		else
		{
			RogueWeeklyBuff rogueWeeklyBuff = data.RogueWeeklyBuff;
			flag = ((rogueWeeklyBuff != null) ? new bool?(rogueWeeklyBuff.IsNew) : ((bool?)null));
		}
		bool? flag2 = flag;
		item.SetUIActive(flag2 == true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		RogueWeeklyBuffPool value = rogueWeeklyBuffPool.Value;
		instance.SetLocalTextNew(text, value.BuffName);
		RefreshDesc();
		value = rogueWeeklyBuffPool.Value;
		SetTextureByPath(value.BuffIcon, GetTexture(1));
		TagLayout.RefreshByData(WeeklyRogueModel.Instance.GetRogueWeeklyBuffTagIdList(configId));
	}

	public void SetInteractive(bool bActive)
	{
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(bActive);
	}

	private WeeklyRogueTagItem OnCreateTagItem()
	{
		return new WeeklyRogueTagItem();
	}
}
