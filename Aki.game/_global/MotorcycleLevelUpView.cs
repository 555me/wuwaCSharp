using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class MotorcycleLevelUpView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EChildType
	{
		public const int LevelTxt = 0;

		public const int BarExp = 1;

		public const int ArrowItem = 2;

		public const int ExpUpItem = 3;

		public const int LevelUpItem = 4;
	}

	private int EffectHandle;

	private bool IsLevelUp;

	private bool IsExpUp;

	private bool IsOverLevel;

	private bool IsOverLoop;

	private float ShowingExp;

	private float PreMaxExp;

	private float TargetExp;

	private float CurMaxExp;

	private float AddExp;

	private int CurrentLevel;

	private bool IsLevelUpAnimeDown;

	private TimerHandle? AnimePlayer;

	private bool IsInClosing;

	private readonly int AnimeTime = ConfigCommonParamById.GetIntConfig("ExpDisplayTime").Value;

	private readonly Rotator CurrentRotator = Rotator.Create();

	private bool GetIsOverLoop
	{
		get
		{
			if (IsLevelUp)
			{
				return ShowingExp >= PreMaxExp;
			}
			return false;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		ILevelUpViewViedData cacheData = MotorcycleDevelopModel.Instance.GetCacheData();
		MotorcycleDevelopModel.Instance.ClearCacheData();
		IsLevelUp = cacheData.CurLevel > cacheData.PreLevel;
		IsExpUp = cacheData.AddExp;
		IsOverLevel = false;
		IsOverLoop = false;
		CurrentLevel = cacheData.CurLevel;
		IsLevelUpAnimeDown = !IsLevelUp;
		GetText(0).SetText(IsExpUp ? cacheData.PreLevel.ToString() : cacheData.CurLevel.ToString(), true);
		ShowingExp = (IsExpUp ? cacheData.PreExp : cacheData.CurExp);
		MotorLvl value = MotorConfig.Instance.GetMotorLevelConfig(cacheData.CurLevel).Value;
		CurMaxExp = value.Exp;
		float num = 0f;
		if (cacheData.PreLevel == 1)
		{
			num = CurMaxExp;
		}
		else
		{
			value = MotorConfig.Instance.GetMotorLevelConfig(cacheData.PreLevel).Value;
			num = value.Exp;
		}
		PreMaxExp = (IsExpUp ? num : CurMaxExp);
		TargetExp = (IsLevelUp ? ((float)cacheData.CurExp + PreMaxExp) : ((float)cacheData.CurExp));
		AddExp = (TargetExp - ShowingExp) / (float)AnimeTime;
		GetItem(3).SetUIActive(true);
		GetItem(4).SetUIActive(false);
		RefreshExp();
		if (IsLevelUp)
		{
			UiViewSequence.AddSequenceFinishEvent("LevelUp", (string _) =>
			{
				IsLevelUpAnimeDown = true;
				LevelUpTryCloseMe();
			});
		}
	}

	private void LevelUpTryCloseMe()
	{
		if (IsLevelUpAnimeDown && ShowingExp >= TargetExp)
		{
			TryCloseMe();
		}
	}

	private void TryCloseMe()
	{
		if (!IsInClosing)
		{
			IsInClosing = true;
			CloseMe();
		}
	}

	protected override void OnBeforeShow()
	{
		if (IsLevelUp)
		{
			PlayLevelUpEffect();
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if (IsExpUp)
		{
			AnimePlayer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)BarExpAnime, 20f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void RefreshExp()
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (AnimePlayer != null && !IsOverLoop && GetIsOverLoop)
		{
			IsOverLoop = true;
			GetText(0).SetText(CurrentLevel.ToString(), true);
			GetItem(3).SetUIActive(false);
			GetItem(4).SetUIActive(true);
			UiViewSequence?.PlaySequence("LevelUp");
		}
		float num = (IsOverLoop ? (ShowingExp - PreMaxExp) : ShowingExp);
		float num2 = (IsOverLoop ? CurMaxExp : PreMaxExp);
		GetTexture(1).SetFillAmount(num / num2);
		CurrentRotator.Yaw = -360f * (num / num2);
		UUIItem? item = GetItem(2);
		FRotator val = CurrentRotator.ToUeRotator();
		item.SetUIRelativeRotation(ref val);
		if (AnimePlayer != null && num > num2 && !IsOverLevel)
		{
			IsOverLevel = true;
		}
	}

	private void BarExpAnime(float delta)
	{
		ShowingExp += AddExp * delta;
		if (ShowingExp >= TargetExp)
		{
			ShowingExp = TargetExp;
			TimerSystem.GameplayTimeInstance.Remove(AnimePlayer);
			LevelUpTryCloseMe();
		}
		RefreshExp();
	}

	protected override void OnBeforeDestroy()
	{
		if (AnimePlayer != null && TimerSystem.GameplayTimeInstance.Has(AnimePlayer))
		{
			TimerSystem.GameplayTimeInstance.Remove(AnimePlayer);
		}
		RecycleEffect();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnSequenceNetworkStart);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnSequenceNetworkStart));
	}

	private void OnSequenceNetworkStart(PlotInfo plotInfo)
	{
		TryCloseMe();
	}

	private void PlayLevelUpEffect()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (Global.BaseCharacter == null)
		{
			return;
		}
		string effectPath = EffectUtil.GetEffectPath("WorldLevelUpEffect");
		if (effectPath == null || effectPath.Length == 0)
		{
			return;
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		FTransformDouble value = ((AActor)baseCharacter).D_GetTransform();
		float capsuleHalfHeight = ((ACharacter)baseCharacter).CapsuleComponent.CapsuleHalfHeight;
		FVectorDouble location = value.GetLocation();
		location.Z -= capsuleHalfHeight;
		value.SetLocation(ref location);
		if (!EffectSystem.Instance.IsValid(EffectHandle))
		{
			EffectHandle = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(value), effectPath, "[MotorcycleLevelUpView.PlayLevelUpEffect]");
			if (!EffectSystem.Instance.IsValid(EffectHandle))
			{
				EffectHandle = 0;
			}
		}
	}

	private void RecycleEffect()
	{
		if (EffectSystem.Instance.IsValid(EffectHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectHandle, "[MotorcycleLevelUpView.RecycleEffect]", immediately: true);
			EffectHandle = 0;
		}
	}
}
