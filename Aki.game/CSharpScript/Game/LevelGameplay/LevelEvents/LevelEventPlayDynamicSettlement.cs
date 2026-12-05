using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventPlayDynamicSettlement(int id) : LevelEventBase(id)
{
	private TimerHandle? Timer;

	private readonly Dictionary<EntityHandle, int> EntityTimeScaleMap = new Dictionary<EntityHandle, int>();

	private bool IsWaitBattleView = true;

	private int ScreenEffectCueId;

	private int ScreenEffectCueHandleId;

	private BaseGameplayCueComponent? CueComp;

	private EDynamicSettlementType SettlementType;

	private Nullable BgmType;

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		PlayDynamicSettlement val = (PlayDynamicSettlement)(object)((inParams is PlayDynamicSettlement) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)17, "战斗结算镜头效果参数不合法", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		IDynamicSettlementConfig dynamicSettlementConfig = val.DynamicSettlementConfig;
		SettlementType = dynamicSettlementConfig.Type;
		int num = 0;
		IBattleSettlement val2 = (IBattleSettlement)(object)((dynamicSettlementConfig is IBattleSettlement) ? dynamicSettlementConfig : null);
		if (val2 != null)
		{
			int? gamePlayCue = val2.GamePlayCue;
			if (gamePlayCue.HasValue)
			{
				num = gamePlayCue.Value;
			}
		}
		ScreenEffectCueId = ((num > 0) ? num : 10010092);
		BgmType = ((val2 != null) ? val2.BgmType : ((Nullable)null));
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Add(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
		if (!UiManager.Instance.IsViewShow(EUiViewName.BattleView))
		{
			IsWaitBattleView = true;
		}
		else
		{
			PlayBattleSettlement();
		}
	}

	private void OnActiveBattleView()
	{
		if (IsWaitBattleView)
		{
			IsWaitBattleView = false;
			if (Timer != null)
			{
				TimerSystem.Instance.Resume(Timer);
				BattleUiModel.Instance.IsInBattleSettlement = true;
				InputDistributeController.Instance.RefreshInputTag();
				EventSystem.Instance.Emit(EEventName.BattleSettlementStateChanged, p1: true);
			}
			else
			{
				PlayBattleSettlement();
			}
		}
	}

	private void OnDisActiveBattleView()
	{
		if (!IsWaitBattleView)
		{
			IsWaitBattleView = true;
			if (Timer != null)
			{
				TimerSystem.Instance.Pause(Timer, (string)null);
				BattleUiModel.Instance.IsInBattleSettlement = false;
				InputDistributeController.Instance.RefreshInputTag();
				EventSystem.Instance.Emit(EEventName.BattleSettlementStateChanged, p1: false);
			}
		}
	}

	private void PlayBattleSettlement()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Invalid comparison between Unknown and I4
		BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.LevelEvent, new EBattleUiChild[1] { EBattleUiChild.DamageView }, 2);
		BattleUiModel.Instance.IsInBattleSettlement = true;
		InputDistributeController.Instance.RefreshInputTag();
		CameraController.Instance.MainModel.FightCamera.LogicComponent.PlaySettlementCamera(SettlementType);
		UCurveFloat loadedAsset = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/Data/Fight/Curves/C_FightFinishSlowMo.C_FightFinishSlowMo");
		HandleTimeScale(loadedAsset);
		DamageUiController.Instance.SetDamageTimeScaleEnable(bEnable: true);
		Entity val = Global.BaseCharacter?.GetEntityNoBlueprint();
		if (val != null)
		{
			if (ScreenEffectCueId != 0)
			{
				CueComp = val.GetComponent<CharacterGameplayCueComponent>();
				if (CueComp != null)
				{
					ScreenEffectCueHandleId = CueComp.AddCue(ScreenEffectCueId);
				}
			}
			val.GetComponent<CharacterInputComponent>()?.ClearInputCache(0, EInputState.None);
		}
		if (BgmType == (Nullable)0)
		{
			AudioSystem.Instance.SetState("plot_phantom_arena_battle_state", "ending", true);
		}
		else
		{
			string stringConfig = ConfigCommonParamById.GetStringConfig("BattleSettlementAudioEvent");
			if (stringConfig != null)
			{
				AudioSystem.Instance.PostEvent(stringConfig);
			}
		}
		EventSystem.Instance.Emit(EEventName.BattleSettlementStateChanged, p1: true);
		EDynamicSettlementType settlementType = SettlementType;
		if ((int)settlementType != 0)
		{
			if ((int)settlementType == 1)
			{
				if (IsAsync)
				{
					EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
					FinishExecute(value: true);
				}
				else
				{
					OpenTimer();
				}
			}
		}
		else
		{
			OpenTimer();
			if (IsAsync)
			{
				FinishExecute(value: true);
			}
		}
	}

	private void HandleTimeScale(UCurveFloat? curve)
	{
		if (Global.BaseCharacter?.GetEntityNoBlueprint() == null)
		{
			return;
		}
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val == null)
		{
			return;
		}
		int value = ConfigCommonParamById.GetIntConfig("BattleSettlementTimeScaleRadius").Value;
		int value2 = ConfigCommonParamById.GetIntConfig("BattleSettlementTimeScalePriority").Value;
		float value3 = ConfigCommonParamById.GetFloatConfig("BattleSettlementTimeDilation").Value;
		float value4 = ConfigCommonParamById.GetFloatConfig("BattleSettlementTimeScaleDuration").Value;
		IReadOnlyList<EntityHandle> allEntities = CreatureModel.Instance.GetAllEntities();
		if (allEntities != null)
		{
			foreach (EntityHandle item in allEntities)
			{
				HandleEntityTimeScale(item, val, value, value2, value3, curve, value4);
			}
		}
		foreach (EntityHandle allEntity in CreatureModel.Instance.DelayRemoveContainer.GetAllEntities())
		{
			HandleEntityTimeScale(allEntity, val, value, value2, value3, curve, value4);
		}
		BulletModel.Instance.SetAllBulletTimeScale(val, value, value2, value3, curve, value4, isPersistent: true);
	}

	private void HandleEntityTimeScale(EntityHandle? entityHandle, Vector centerLocation, int radius, int priority, float timeDilation, UCurveFloat? curve, float duration)
	{
		if (entityHandle == null || !entityHandle.Valid)
		{
			return;
		}
		WorldEntity entity = entityHandle.Entity;
		if (entity == null || !((Entity)entity).IsInit)
		{
			return;
		}
		PawnTimeScaleComponent component = ((Entity)entity).GetComponent<PawnTimeScaleComponent>();
		if (component != null)
		{
			Vector val = ((Entity)entity).GetComponent<BaseActorComponent>()?.ActorLocationProxy;
			if (val != null && Math.Abs(val.X - centerLocation.X) <= (double)radius && Math.Abs(val.Y - centerLocation.Y) <= (double)radius && Math.Abs(val.Z - centerLocation.Z) <= (double)radius)
			{
				int value = component.SetTimeScale(priority, timeDilation, curve, duration, ETimeScaleSourceType.BattleSettlement);
				EntityTimeScaleMap[entityHandle] = value;
			}
		}
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.FlySettlementView))
		{
			EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
			OnTimerEnd();
		}
	}

	private void OpenTimer()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		float num = ConfigCommonParamById.GetFloatConfig("BattleSettlementTime").Value * (float)TimeUtil.Instance.InverseMillisecond;
		Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Timer = null;
			OnTimerEnd();
			FinishExecute(value: true);
		}), num, (Stat)null, (string)null, true, 1f);
	}

	private void OnTimerEnd()
	{
		BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.LevelEvent, 2);
		BattleUiModel.Instance.IsInBattleSettlement = false;
		InputDistributeController.Instance.RefreshInputTag();
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Remove(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
		EntityTimeScaleMap.Clear();
		DamageUiController.Instance.SetDamageTimeScaleEnable(bEnable: false);
		if (ScreenEffectCueHandleId != 0)
		{
			CueComp?.RemoveCueByHandle(ScreenEffectCueHandleId);
			ScreenEffectCueHandleId = 0;
			CueComp = null;
		}
		ScreenEffectCueId = 0;
		EventSystem.Instance.Emit(EEventName.BattleSettlementStateChanged, p1: false);
	}

	public override void Release()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		base.Release();
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
			OnTimerEnd();
		}
		if (BgmType == (Nullable)0)
		{
			AudioSystem.Instance.SetState("plot_phantom_arena_battle_state", "none", true);
		}
	}
}
