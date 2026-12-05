using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WeeklyRogueTokenItem : GridProxyAbstract<RogueWeeklyEntry>
{
	private enum EWeeklyRogueTokenItem
	{
		QualityBgTexture,
		IconTexture,
		NameText,
		DescText,
		SelfToggle,
		NewItem,
		QualityLineSprite,
		GoldItem,
		YellowItem,
		TagLayout,
		TagItem,
		ItemRecommend
	}

	private GenericLayout<WeeklyRogueTagItem, int>? TagLayout;

	private RogueWeeklyEntry? Data;

	private int ConfigId;

	public Action<int?>? OnSelectedChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIHorizontalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action<EToggleState>(OnClick)) };
	}

	protected override void OnStart()
	{
		TagLayout = new GenericLayout<WeeklyRogueTagItem, int>((UUILayoutBase)(object)GetHorizontalLayout(9), OnCreateTagItem);
		GetItem(11).SetUIActive(false);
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
		GetItem(11).SetUIActive(data.IsRecommend);
	}

	private void OnClick(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		int? obj = (((int)GetExtendToggle(4).GetToggleState() == 1) ? new int?(GridIndex) : ((int?)null));
		OnSelectedChange?.Invoke(obj);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)1, false, false, false);
		WeeklyRogueModel.Instance.SelectEntry = Data;
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)0, false, false, false);
		WeeklyRogueModel.Instance.SelectEntry = null;
	}

	private void OnDescModeChange()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigId != 0)
		{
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
				instance.SetLocalTextNew(text, value.BuffDescSimple);
			}
			else
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(3);
				value = rogueWeeklyBuffPool.Value;
				string buffDesc = value.BuffDesc;
				value = rogueWeeklyBuffPool.Value;
				instance2.SetLocalTextNew(text2, buffDesc, value.BuffDescParam());
			}
		}
	}

	public void UpdateByConfigId(int configId)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = configId;
		Nullable rogueWeeklyBuffPool = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(configId);
		if (!rogueWeeklyBuffPool.HasValue)
		{
			Log.Instance.Error((ELogModule)262, (ELogAuthor)35, "刷新周常肉鸽信物格子失败，找不到对应的配置", new ReadOnlySpan<(string, object)>(("ConfigId", (object)configId)));
			return;
		}
		GetItem(5).SetUIActive(false);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		RogueWeeklyBuffPool value = rogueWeeklyBuffPool.Value;
		instance.SetLocalTextNew(text, value.BuffName);
		if (WeeklyRogueModel.Instance.DescMode == EDescModel.SIMPLE)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(3);
			value = rogueWeeklyBuffPool.Value;
			instance2.SetLocalTextNew(text2, value.BuffDescSimple);
		}
		else
		{
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(3);
			value = rogueWeeklyBuffPool.Value;
			string buffDesc = value.BuffDesc;
			value = rogueWeeklyBuffPool.Value;
			instance3.SetLocalTextNew(text3, buffDesc, value.BuffDescParam());
		}
		value = rogueWeeklyBuffPool.Value;
		SetTextureByPath(value.BuffIcon, GetTexture(1));
		WeeklyRogueConfig instance4 = WeeklyRogueConfig.Instance;
		value = rogueWeeklyBuffPool.Value;
		Nullable rogueWeeklyQualityConfig = instance4.GetRogueWeeklyQualityConfig(value.Quality);
		RogueWeekQualityConfig value2;
		if (rogueWeeklyQualityConfig.HasValue)
		{
			value2 = rogueWeeklyQualityConfig.Value;
			SetTextureByPath(value2.TokenBgNew, GetTexture(0));
		}
		UUISprite? sprite = GetSprite(6);
		value2 = rogueWeeklyQualityConfig.Value;
		((UUIItem)sprite).SetColor(FColor.FromHex(value2.TokenColor));
		UUIItem? item = GetItem(7);
		value = rogueWeeklyBuffPool.Value;
		item.SetUIActive(value.Quality == 6);
		UUIItem? item2 = GetItem(8);
		value = rogueWeeklyBuffPool.Value;
		item2.SetUIActive(value.Quality == 5);
		TagLayout.RefreshByData(WeeklyRogueModel.Instance.GetRogueWeeklyBuffTagIdList(configId));
	}

	public void SetInteractive(bool bActive)
	{
		((UUISelectableComponent)GetExtendToggle(4)).SetSelfInteractive(bActive);
	}

	private WeeklyRogueTagItem OnCreateTagItem()
	{
		return new WeeklyRogueTagItem();
	}
}
