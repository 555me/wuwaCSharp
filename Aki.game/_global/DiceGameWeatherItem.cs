using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal sealed class DiceGameWeatherItem : GridProxyAbstract<DiceGameWeatherDataComponent>
{
	private enum EComponents
	{
		WeatherIconTexture,
		CounterRoot,
		CounterText
	}

	private readonly DiceGameBattleMainView MainView;

	private DiceGameWeatherDataComponent? Data;

	private DiceGameWeatherViewComponent? EntityView;

	private UUITexture? IconTexture;

	private UUIItem? CounterRoot;

	private UUIText? CounterText;

	private string IconPath = string.Empty;

	internal DiceGameWeatherItem(DiceGameBattleMainView mainView)
	{
		MainView = mainView;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		IconTexture = GetTexture(0);
		CounterRoot = GetItem(1);
		CounterText = GetText(2);
		if (IconTexture == null || CounterRoot == null || CounterText == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] weather item controls are unavailable (TexWeather/PnlRoundNum/TxtNum).", default(ReadOnlySpan<(string, object)>));
		}
	}

	public override void Refresh(DiceGameWeatherDataComponent data, bool isSelected, int gridIndex)
	{
		if (!MainView.IsWeatherBindingCurrent(data))
		{
			Clear();
			SetUiActive(visibility: false);
			return;
		}
		if (Data != data)
		{
			Clear();
			Data = data;
			EntityView = data.GetEntity()?.GetComponent<DiceGameWeatherViewComponent>();
		}
		if (EntityView != null)
		{
			EntityView.Bind(this, (UUIItem?)(object)IconTexture, MainView.PlayWeatherAnimAsync, MainView.SetWeatherPreActivation);
		}
		else
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] weather entity view missing Entity={data.IncId}", default(ReadOnlySpan<(string, object)>));
		}
		RefreshWeatherIcon();
		RefreshCounter();
		SetUiActive(visibility: true);
	}

	internal void RefreshWeatherIcon()
	{
		if (Data == null || IconTexture == null)
		{
			return;
		}
		string path = Data.GetIcon();
		bool flag = DiceGamePresentationConfig.IsValidAssetPath(path);
		((UUIItem)IconTexture).SetUIActive(flag);
		if (!flag)
		{
			IconPath = string.Empty;
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] weather icon path missing Entity={Data.IncId} Config={Data.ConfId}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			if (IconPath == path)
			{
				return;
			}
			IconPath = path;
			SetTextureByPath(path, IconTexture, null, (bool loaded) =>
			{
				if (!loaded && IconPath == path)
				{
					IconPath = string.Empty;
				}
			});
		}
	}

	internal void RefreshCounter()
	{
		if (Data != null && CounterRoot != null && CounterText != null)
		{
			bool flag = Data.Current != 0;
			string text = string.Empty;
			if (flag)
			{
				text = Data.Current.ToString();
			}
			CounterText.SetText(text, true);
			((UUIItem)CounterText).SetUIActive(flag);
			CounterRoot.SetUIActive(flag);
		}
	}

	public override void Clear()
	{
		EntityView?.UnbindFrom(this);
		EntityView = null;
		Data = null;
		UUIText? counterText = CounterText;
		if (counterText != null)
		{
			counterText.SetText(string.Empty, true);
		}
		UUIItem? counterRoot = CounterRoot;
		if (counterRoot != null)
		{
			counterRoot.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		Clear();
		IconTexture = null;
		CounterRoot = null;
		CounterText = null;
		IconPath = string.Empty;
	}

	public override object GetKey(DiceGameWeatherDataComponent data, int displayIndex)
	{
		return data.IncId;
	}
}
