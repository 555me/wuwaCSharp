using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.AberrantWeather;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.AberrantWeather;

public class AberrantWeatherSwitchItem : GridProxyAbstract<AberrantWeatherSwitchItemData>
{
	private enum EChildType
	{
		ToggleWeather,
		TextureBackground,
		TextureWeatherIcon,
		TextWeatherName,
		ToggleLock,
		TextWeatherDescription,
		PanelCurrent,
		TextureProgressBar,
		TextRemainingTime,
		PanelLockState,
		PanelRainstormEffect,
		PanelDrizzleEffect,
		PanelDroughtEffect,
		PanelBottom
	}

	private AberrantWeatherSwitchItemData? ItemData;

	private LevelSequencePlayer? SequencePlayer;

	private bool? CurrentCardLocked;

	public Action<AberrantWeatherSwitchItemData>? OnSelectCb;

	public Action<AberrantWeatherSwitchItemData, bool>? OnLockCb;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnItemToggle));
		num++;
		span2[num] = (4, new Action<EToggleState>(OnLockToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		((UUISelectableComponent)GetExtendToggle(4)).AllowEventBubbleUp = false;
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	private void OnItemToggle(EToggleState _)
	{
		if (ItemData != null)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
			}
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: true);
		}
	}

	private void OnLockToggle(EToggleState toggleState)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (ItemData != null)
		{
			OnLockCb?.Invoke(ItemData, (int)toggleState == 1);
			UUIExtendToggle? extendToggle = GetExtendToggle(4);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)(AberrantWeatherModel.Instance.IsSeasonLocked ? 1 : 0), false, false, false);
			}
		}
	}

	public override void Refresh(AberrantWeatherSwitchItemData data, bool isSelected, int gridIndex)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		int? num = ItemData?.SeasonId;
		ItemData = data;
		Nullable seasonConfig = AberrantWeatherConfig.Instance.GetSeasonConfig(data.SeasonId);
		AberrantWeatherModel instance2;
		bool uIActive;
		bool flag2;
		bool flag3;
		int num2;
		if (seasonConfig.HasValue)
		{
			SeasonWeather valueOrDefault = seasonConfig.GetValueOrDefault();
			UiResourceConfig instance = UiResourceConfig.Instance;
			TrySetTextureByPath(instance.GetResourcePath(valueOrDefault.ListBg), GetTexture(1));
			TrySetTextureByPath(instance.GetResourcePath(valueOrDefault.BigIcon), GetTexture(2));
			UUITexture? texture = GetTexture(7);
			if (texture != null)
			{
				((UUIItem)texture).SetColor(FColor.FromHex(valueOrDefault.ProgressBarColor));
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(3), valueOrDefault.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), valueOrDefault.Description);
			instance2 = AberrantWeatherModel.Instance;
			bool flag = instance2.IsTransitioning || instance2.IsSwitchRequestPending;
			uIActive = data.IsCurrent && instance2.IsAuthority && !flag;
			flag2 = data.IsCurrent && (!AberrantWeatherController.IsLocalSeasonAuthority() || (instance2 != null && instance2.IsAuthority && instance2.IsSeasonLocked));
			flag3 = data.IsCurrent && !flag2;
			if (num == data.SeasonId && data.IsCurrent)
			{
				bool? currentCardLocked = CurrentCardLocked;
				if (currentCardLocked.HasValue)
				{
					bool valueOrDefault2 = currentCardLocked == true;
					num2 = ((valueOrDefault2 != flag2) ? 1 : 0);
					goto IL_01e8;
				}
			}
			num2 = 0;
			goto IL_01e8;
		}
		Log.Instance.Error((ELogModule)360, (ELogAuthor)87, "异象季节配置不存在，列表项无法刷新", new ReadOnlySpan<(string, object)>(("seasonId", (object)data.SeasonId)));
		return;
		IL_01e8:
		CurrentCardLocked = (data.IsCurrent ? new bool?(flag2) : ((bool?)null));
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(flag3);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		UUIItem? item3 = GetItem(13);
		if (item3 != null)
		{
			item3.SetUIActive(flag3 | flag2);
		}
		if (num2 != 0)
		{
			SequencePlayer?.PlayOrReplaySequenceByName("Switch");
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(true);
		}
		SyncToggleState(extendToggle, (EToggleState)((data.IsCurrent && instance2.IsSeasonLocked) ? 1 : 0), playAnimation: false);
		SyncToggleState(GetExtendToggle(0), (EToggleState)(data.IsSelected ? 1 : 0), playAnimation: false);
		RefreshWeatherEffect(data.SeasonId);
		RefreshCycleInfo();
	}

	private static void SyncToggleState(UUIExtendToggle? toggle, EToggleState state, bool playAnimation)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (toggle != null && toggle.GetToggleState() != state)
		{
			toggle.SetToggleStateForce(state, false, !playAnimation, false);
		}
	}

	private void RefreshWeatherEffect(int seasonId)
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(seasonId == 0);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(seasonId == 1);
		}
		UUIItem? item3 = GetItem(10);
		if (item3 != null)
		{
			item3.SetUIActive(seasonId == 2);
		}
	}

	private void RefreshCycleInfo()
	{
		UUITexture texture = GetTexture(7);
		UUIText text = GetText(8);
		AberrantWeatherSwitchItemData itemData = ItemData;
		if (itemData != null && itemData.IsCurrent && !AberrantWeatherModel.Instance.IsSeasonLocked)
		{
			SeasonCycleInfo? seasonCycleInfo = AberrantWeatherModel.Instance.GetSeasonCycleInfo();
			if (seasonCycleInfo.HasValue)
			{
				SeasonCycleInfo valueOrDefault = seasonCycleInfo.GetValueOrDefault();
				if (valueOrDefault.NextSeasonId.HasValue && valueOrDefault.SeasonId == ItemData.SeasonId)
				{
					if (texture != null)
					{
						((UUIItem)texture).SetUIActive(true);
					}
					if (texture != null)
					{
						texture.SetFillAmount((float)valueOrDefault.Progress);
					}
					if (text != null)
					{
						((UUIItem)text).SetUIActive(true);
					}
					int num = (int)Math.Ceiling(Math.Max(0.0, valueOrDefault.RemainingSeconds));
					if (text != null)
					{
						text.SetText($"{num / 60:D2}:{num % 60:D2}", true);
					}
					return;
				}
			}
		}
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		if (texture != null)
		{
			texture.SetFillAmount(0f);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		if (text != null)
		{
			text.SetText(string.Empty, true);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SyncToggleState(GetExtendToggle(0), (EToggleState)1, playAnimation: true);
		if (fireEvent && ItemData != null)
		{
			OnSelectCb?.Invoke(ItemData);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SyncToggleState(GetExtendToggle(0), (EToggleState)0, playAnimation: true);
	}
}
