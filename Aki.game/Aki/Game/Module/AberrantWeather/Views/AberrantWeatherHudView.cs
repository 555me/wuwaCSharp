using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace Aki.Game.Module.AberrantWeather.Views;

public class AberrantWeatherHudView : BattleVisibleChildView
{
	private enum EVisibleReason
	{
		Default = 1,
		EnvironmentOccupied
	}

	private enum EChildType
	{
		PanelProgress,
		TextureProgressBar,
		TextureCurrentWeather,
		TextureNextWeather,
		PanelLockState,
		TextureLockedWeather
	}

	private const string SWITCH_ICON_EVENT = "On";

	private LevelSequencePlayer? _sequencePlayer;

	private int _displayedWeatherId = -1;

	private bool _isWaitingSwitchEvent;

	private bool _isWaitingCloseSequence;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnHudClick));
		num++;
		span2[num] = (4, new Action(OnHudClick));
		BtnBindInfo = list2;
	}

	private void OnHudClick()
	{
		AberrantWeatherController.Instance.ReportSwitchEntranceLog(EAberrantWeatherSwitchEntrance.MiniMapHud);
		WorldMapController.Instance.OpenView(EOpenMapType.Mouse, isBattleViewOpen: true, new WorldMapViewOpenParams
		{
			SkipToAberrantWeatherPanel = true
		});
	}

	protected override void OnStart()
	{
		base.OnStart();
		_sequencePlayer = new LevelSequencePlayer(RootItem);
		_sequencePlayer.BindSequenceCloseEvent(OnSequenceFinish);
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		}
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		SetVisible(1, bVisible: false);
		AddEvents();
		RefreshEnvironmentOccupied();
		RefreshHudVisible();
	}

	public override void Reset()
	{
		RemoveEvents();
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		_sequencePlayer?.Clear();
		_sequencePlayer = null;
		_displayedWeatherId = -1;
		_isWaitingSwitchEvent = false;
		_isWaitingCloseSequence = false;
		base.Reset();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<int?, int>(EEventName.ChangeArea, OnChangeArea);
		EventSystem.Instance.Add(EEventName.OnAberrantWeatherInfoUpdated, (Action)OnAberrantWeatherInfoUpdated);
		EventSystem.Instance.Add(EEventName.BattleUiEnvironmentKeyChanged, (Action)RefreshEnvironmentOccupied);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove<int?, int>(EEventName.ChangeArea, OnChangeArea);
		EventSystem.Instance.Remove(EEventName.OnAberrantWeatherInfoUpdated, (Action)OnAberrantWeatherInfoUpdated);
		EventSystem.Instance.Remove(EEventName.BattleUiEnvironmentKeyChanged, (Action)RefreshEnvironmentOccupied);
	}

	protected override void OnShowBattleChildView()
	{
		_displayedWeatherId = -1;
		_isWaitingSwitchEvent = false;
		RefreshWeatherInfo();
		_sequencePlayer?.PlayLevelSequenceByName("Start");
	}

	public void Tick(float _)
	{
		RefreshCycleInfo();
	}

	private void OnChangeArea(int? preAreaId, int areaId)
	{
		RefreshHudVisible();
	}

	private void RefreshEnvironmentOccupied()
	{
		EEnvironmentKey eEnvironmentKey = BattleUiModel.Instance.EnvironmentKeyData?.GetCurEnvironmentalKey() ?? EEnvironmentKey.None;
		SetVisible(2, eEnvironmentKey == EEnvironmentKey.None);
	}

	private void RefreshHudVisible()
	{
		AberrantWeatherConfig instance = AberrantWeatherConfig.Instance;
		AberrantWeatherModel instance2 = AberrantWeatherModel.Instance;
		int num;
		if (instance2.IsInSeasonRegion)
		{
			int? currentSeasonId = instance2.CurrentSeasonId;
			if (currentSeasonId.HasValue)
			{
				int valueOrDefault = currentSeasonId.GetValueOrDefault();
				num = (instance.GetSeasonConfig(valueOrDefault).HasValue ? 1 : 0);
				goto IL_0040;
			}
		}
		num = 0;
		goto IL_0040;
		IL_0040:
		bool flag = (byte)num != 0;
		if (!flag)
		{
			if (GetVisible())
			{
				if (!_isWaitingCloseSequence)
				{
					_isWaitingCloseSequence = true;
					_sequencePlayer?.PlayLevelSequenceByName("Close");
				}
				return;
			}
		}
		else if (_isWaitingCloseSequence)
		{
			_isWaitingCloseSequence = false;
			_sequencePlayer?.StopSequenceByKey("Close");
			_sequencePlayer?.PlayLevelSequenceByName("Start");
			SetVisible(1, bVisible: true);
			return;
		}
		SetVisible(1, flag);
	}

	private void RefreshWeatherInfo()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		AberrantWeatherModel instance = AberrantWeatherModel.Instance;
		AberrantWeatherConfig instance2 = AberrantWeatherConfig.Instance;
		int? currentSeasonId = instance.CurrentSeasonId;
		if (!currentSeasonId.HasValue)
		{
			return;
		}
		int valueOrDefault = currentSeasonId.GetValueOrDefault();
		Nullable seasonConfig = instance2.GetSeasonConfig(valueOrDefault);
		if (!seasonConfig.HasValue)
		{
			return;
		}
		SeasonWeather valueOrDefault2 = seasonConfig.GetValueOrDefault();
		bool flag = IsLockedStyle(instance);
		SetButtonUiActive(4, flag);
		SetButtonUiActive(0, !flag);
		RefreshCycleInfo();
		if (_displayedWeatherId != -1 && _displayedWeatherId != instance.CurrentSeasonId)
		{
			if (!_isWaitingSwitchEvent)
			{
				_isWaitingSwitchEvent = true;
				_sequencePlayer?.PlayLevelSequenceByName("Switch");
			}
		}
		else
		{
			ApplyWeatherIcons(valueOrDefault2, flag);
		}
	}

	private void ApplyWeatherIcons(SeasonWeather seasonConfig, bool isLocked)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		AberrantWeatherModel instance = AberrantWeatherModel.Instance;
		AberrantWeatherConfig instance2 = AberrantWeatherConfig.Instance;
		UiResourceConfig instance3 = UiResourceConfig.Instance;
		string resourcePath = instance3.GetResourcePath(seasonConfig.SmallIcon);
		string text = null;
		SeasonCycleInfo? seasonCycleInfo = instance.GetSeasonCycleInfo();
		if (seasonCycleInfo.HasValue)
		{
			SeasonCycleInfo valueOrDefault = seasonCycleInfo.GetValueOrDefault();
			int? nextSeasonId = valueOrDefault.NextSeasonId;
			if (nextSeasonId.HasValue)
			{
				int valueOrDefault2 = nextSeasonId.GetValueOrDefault();
				if (valueOrDefault.SeasonId == instance.CurrentSeasonId)
				{
					Nullable seasonConfig2 = instance2.GetSeasonConfig(valueOrDefault2);
					if (seasonConfig2.HasValue)
					{
						SeasonWeather valueOrDefault3 = seasonConfig2.GetValueOrDefault();
						text = instance3.GetResourcePath(valueOrDefault3.SmallIcon);
					}
				}
			}
		}
		TrySetTextureByPath(resourcePath, GetTexture(2));
		TrySetTextureByPath(resourcePath, GetTexture(5));
		UUITexture texture = GetTexture(3);
		TrySetTextureByPath(text, texture);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!isLocked && text != null);
		}
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetColor(FColor.FromHex(seasonConfig.ProgressBarColor));
		}
		_displayedWeatherId = instance.CurrentSeasonId ?? (-1);
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (!(sequenceName != "Switch") && !(eventName != "On"))
		{
			ApplySwitchedWeather();
		}
	}

	private void OnSequenceFinish(string sequenceName)
	{
		if (sequenceName == "Close" && _isWaitingCloseSequence)
		{
			_isWaitingCloseSequence = false;
			SetVisible(1, bVisible: false);
		}
		else if (sequenceName == "Switch")
		{
			ApplySwitchedWeather();
		}
	}

	private void ApplySwitchedWeather()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (!_isWaitingSwitchEvent)
		{
			return;
		}
		_isWaitingSwitchEvent = false;
		AberrantWeatherModel instance = AberrantWeatherModel.Instance;
		int? currentSeasonId = instance.CurrentSeasonId;
		if (currentSeasonId.HasValue)
		{
			int valueOrDefault = currentSeasonId.GetValueOrDefault();
			Nullable seasonConfig = AberrantWeatherConfig.Instance.GetSeasonConfig(valueOrDefault);
			if (seasonConfig.HasValue)
			{
				SeasonWeather valueOrDefault2 = seasonConfig.GetValueOrDefault();
				ApplyWeatherIcons(valueOrDefault2, IsLockedStyle(instance));
			}
		}
	}

	private static bool IsLockedStyle(AberrantWeatherModel model)
	{
		if (AberrantWeatherController.IsLocalSeasonAuthority())
		{
			if (model != null && model.IsAuthority)
			{
				return model.IsSeasonLocked;
			}
			return false;
		}
		return true;
	}

	private void RefreshCycleInfo()
	{
		if (!GetVisible() || IsDestroyOrDestroying)
		{
			return;
		}
		UUITexture texture = GetTexture(1);
		AberrantWeatherModel instance = AberrantWeatherModel.Instance;
		if (instance != null && instance.IsAuthority && !instance.IsSeasonLocked)
		{
			SeasonCycleInfo? seasonCycleInfo = instance.GetSeasonCycleInfo();
			if (seasonCycleInfo.HasValue)
			{
				SeasonCycleInfo valueOrDefault = seasonCycleInfo.GetValueOrDefault();
				if (valueOrDefault.NextSeasonId.HasValue && valueOrDefault.SeasonId == instance.CurrentSeasonId)
				{
					if (texture != null)
					{
						((UUIItem)texture).SetUIActive(true);
					}
					if (texture != null)
					{
						texture.SetFillAmount((float)valueOrDefault.Progress);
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
	}

	private void OnAberrantWeatherInfoUpdated()
	{
		RefreshWeatherInfo();
		RefreshHudVisible();
	}
}
