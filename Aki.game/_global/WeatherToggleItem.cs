using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Weather;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class WeatherToggleItem : GridProxyAbstract<IWeatherToggleData>
{
	public int ConfigId;

	private Action? ClickCallback;

	private Func<int, bool>? CanExecuteChange;

	private bool IsEmptySlot;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggleSpriteTransition));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return;
		}
		extendToggle.CanExecuteChange.Bind((Func<bool>)(() =>
		{
			if (IsEmptySlot)
			{
				return false;
			}
			return CanExecuteChange == null || CanExecuteChange(GridIndex);
		}));
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ClickCallback?.Invoke();
		}
	}

	public void SetToggleClickCallback(Action callback)
	{
		ClickCallback = callback;
	}

	public void SetCanExecuteChange(Func<int, bool> callback)
	{
		CanExecuteChange = callback;
	}

	public EToggleState GetToggleState()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return (EToggleState)0;
		}
		return extendToggle.GetToggleState();
	}

	public UUIItem GetToggleItem()
	{
		return ((ULGUIBehaviour)GetExtendToggle(0)).GetRootComponent();
	}

	public void SetToggleStateForce(bool @checked, bool fireEvent, bool skipAnim)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(@checked ? 1 : 0), fireEvent, skipAnim, skipAnim);
		}
	}

	public override void Refresh(IWeatherToggleData data, bool isSelected, int gridIndex)
	{
		bool num = ConfigId == data.ConfigId;
		IsEmptySlot = !data.ConfigId.HasValue;
		ConfigId = data.ConfigId.GetValueOrDefault();
		if (!num)
		{
			RefreshMainPerformance();
			RefreshToggleState();
		}
		if (data.ConfigId.HasValue)
		{
			RefreshCurrentTimeState();
			RefreshCurrentTips();
			RefreshRedDot();
		}
	}

	private void RefreshToggleState()
	{
		_003CWeatherCentralMainView_003EFCA3A73D83E8B3686A0EE16465F16C3C9A1E40830743953A3B3DA53602DD45085__EToggleState obj = _003CWeatherCentralMainView_003EFCA3A73D83E8B3686A0EE16465F16C3C9A1E40830743953A3B3DA53602DD45085__EToggleState.None;
		if (ConfigId != 0)
		{
			obj = (WeatherModel.Instance.IsWeatherSwitchConfigUnlocked(ConfigId) ? _003CWeatherCentralMainView_003EFCA3A73D83E8B3686A0EE16465F16C3C9A1E40830743953A3B3DA53602DD45085__EToggleState.Normal : _003CWeatherCentralMainView_003EFCA3A73D83E8B3686A0EE16465F16C3C9A1E40830743953A3B3DA53602DD45085__EToggleState.Lock);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(obj != _003CWeatherCentralMainView_003EFCA3A73D83E8B3686A0EE16465F16C3C9A1E40830743953A3B3DA53602DD45085__EToggleState.None);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(obj == _003CWeatherCentralMainView_003EFCA3A73D83E8B3686A0EE16465F16C3C9A1E40830743953A3B3DA53602DD45085__EToggleState.None);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(obj == _003CWeatherCentralMainView_003EFCA3A73D83E8B3686A0EE16465F16C3C9A1E40830743953A3B3DA53602DD45085__EToggleState.Lock);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(obj == _003CWeatherCentralMainView_003EFCA3A73D83E8B3686A0EE16465F16C3C9A1E40830743953A3B3DA53602DD45085__EToggleState.Normal);
		}
		UUIItem? item4 = GetItem(3);
		if (item4 != null)
		{
			item4.SetUIActive(obj == _003CWeatherCentralMainView_003EFCA3A73D83E8B3686A0EE16465F16C3C9A1E40830743953A3B3DA53602DD45085__EToggleState.Normal);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(obj == _003CWeatherCentralMainView_003EFCA3A73D83E8B3686A0EE16465F16C3C9A1E40830743953A3B3DA53602DD45085__EToggleState.Normal);
		}
		UUIItem? item5 = GetItem(8);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	public void RefreshMainPerformance()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigId == 0)
		{
			return;
		}
		Nullable weatherSwitchConfig = WeatherModuleConfig.Instance.GetWeatherSwitchConfig(ConfigId);
		if (weatherSwitchConfig.HasValue)
		{
			WeatherSwitch value = weatherSwitchConfig.Value;
			SetTextureShowUntilLoaded(value.Background, GetTexture(1));
			value = weatherSwitchConfig.Value;
			UniTaskExtensions.Forget(SetExtendToggleSpriteTransitionByPath(value.Icon, GetUiExtendToggleSpriteTransition(4)));
			UUIText? text = GetText(2);
			if (text != null)
			{
				value = weatherSwitchConfig.Value;
				text.ShowTextNew(value.Name);
			}
		}
	}

	public void RefreshCurrentTimeState()
	{
		bool flag = WeatherModel.Instance.IsCurrentTimeInValidTime(ConfigId);
		bool flag2 = WeatherModel.Instance.IsWeatherSwitchConfigUnlocked(ConfigId);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(!flag & flag2);
		}
	}

	public void RefreshCurrentTips()
	{
		bool flag = WeatherModel.Instance?.GetCurrentWeatherSwitchConfigId() == ConfigId;
		bool flag2 = WeatherModel.Instance.IsWeatherSwitchConfigUnlocked(ConfigId);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag2 & flag);
		}
	}

	public void RefreshRedDot()
	{
		bool flag = WeatherModel.Instance.IsWeatherSwitchConfigUnlocked(ConfigId);
		bool flag2 = WeatherModel.Instance.IsWeatherClicked(ConfigId);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(flag && !flag2);
		}
	}
}
