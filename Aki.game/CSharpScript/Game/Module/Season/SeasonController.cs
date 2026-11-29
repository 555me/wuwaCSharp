using System;
using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Core;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Module.Season;

[Controller(0)]
[TickController(0)]
public class SeasonController : ControllerBase
{
	[StaticVariableRuleIgnore]
	private static readonly ESeason[] SeasonByQuarter;

	private const int QUARTER_COUNT = 4;

	private const double HOLD_EPSILON = 0.0001;

	[StaticVariableRuleIgnore]
	private static bool _writeBurstActive;

	private static SeasonController? _Instance;

	public static SeasonController Instance => _Instance;

	protected override void OnTick(float delta)
	{
		SeasonModel instance = SeasonModel.Instance;
		if (instance.IsMaterialReady)
		{
			float num = delta * 0.001f;
			AdvanceDriver(instance, num);
			WriteSeasonScalar(instance);
			WriteSeasonAudioState(instance);
		}
	}

	protected override bool OnLeaveLevel()
	{
		SeasonModel.Instance.ResetRuntime();
		return true;
	}

	public void ApplyConfig(int volumeId, IClientSetSeasonStateConfig config, TSeasonSwitchCallback? onComplete = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		SeasonModel instance = SeasonModel.Instance;
		EClientSetSeasonStateType type = config.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				ILoopSeasonChange val = (ILoopSeasonChange)config;
				if (!val.EnableLoop)
				{
					DeactivateAreaWithEvents(instance, volumeId);
					StopLoop(instance);
				}
				else
				{
					ActivateAreaWithEvents(instance, volumeId);
					StartOrReplaceLoop(instance, val);
				}
				onComplete?.Invoke(success: true);
			}
			else
			{
				onComplete?.Invoke(success: true);
			}
		}
		else
		{
			ActivateAreaWithEvents(instance, volumeId);
			PushSwitchJob(instance, (ISwitchSeason)config, onComplete);
		}
	}

	public void RegisterVolume(TsTriggerVolume volume)
	{
		SeasonModel.Instance.RegisterVolume(volume);
	}

	public void UnregisterVolume(TsTriggerVolume volume)
	{
		SeasonModel.Instance.UnregisterVolume(volume);
	}

	public void HandleVolumeEnter(TsTriggerVolume volume)
	{
		SeasonModel instance = SeasonModel.Instance;
		int seasonAreaId = volume.SeasonAreaId;
		instance.MarkPlayerInside(seasonAreaId);
		if (instance.IsAreaActive(seasonAreaId))
		{
			EventSystem.Instance.Emit(EEventName.OnSeasonAreaEffectBegin, seasonAreaId);
		}
	}

	public void HandleVolumeExit(TsTriggerVolume volume)
	{
		SeasonModel instance = SeasonModel.Instance;
		int seasonAreaId = volume.SeasonAreaId;
		bool flag = instance.IsPlayerInside(seasonAreaId);
		instance.MarkPlayerOutside(seasonAreaId);
		if (flag && instance.IsAreaActive(seasonAreaId))
		{
			EventSystem.Instance.Emit(EEventName.OnSeasonAreaEffectEnd, seasonAreaId);
		}
	}

	public Nullable GetSeasonByAreaId(int areaId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SeasonModel instance = SeasonModel.Instance;
		if (!instance.IsAreaActive(areaId))
		{
			return null;
		}
		return LocateLoopPosition(instance.CurrentValue).Season;
	}

	private void StopLoop(SeasonModel model)
	{
		model.LoopConfig = null;
		model.LoopState = null;
		if (model.DriverPhase == ESeasonDriverPhase.Looping)
		{
			SetDriverPhase(model, ESeasonDriverPhase.Idle);
		}
	}

	private void StartOrReplaceLoop(SeasonModel model, ILoopSeasonChange config)
	{
		model.LoopConfig = config;
		if (model.DriverPhase != ESeasonDriverPhase.Switching)
		{
			EnterLoopFromCurrentValue(model);
		}
	}

	private void EnterLoopFromCurrentValue(SeasonModel model)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (model.LoopConfig == null)
		{
			SetDriverPhase(model, ESeasonDriverPhase.Idle);
			return;
		}
		ILocatedLoopPosition locatedLoopPosition = LocateLoopPosition(model.CurrentValue);
		double phaseElapsed = ComputePhaseElapsed(model.CurrentValue, locatedLoopPosition, model);
		model.LoopState = new SeasonLoopState
		{
			CurrentSeason = locatedLoopPosition.Season,
			Phase = locatedLoopPosition.Phase,
			PhaseElapsed = phaseElapsed
		};
		SetDriverPhase(model, ESeasonDriverPhase.Looping);
	}

	private void ActivateAreaWithEvents(SeasonModel model, int areaId)
	{
		if (areaId != 0 && !model.IsAreaActive(areaId))
		{
			model.ActivateArea(areaId);
			if (model.IsPlayerInside(areaId))
			{
				EventSystem.Instance.Emit(EEventName.OnSeasonAreaEffectBegin, areaId);
			}
		}
	}

	private void DeactivateAreaWithEvents(SeasonModel model, int areaId)
	{
		if (areaId != 0 && model.IsAreaActive(areaId))
		{
			if (model.IsPlayerInside(areaId))
			{
				EventSystem.Instance.Emit(EEventName.OnSeasonAreaEffectEnd, areaId);
			}
			model.DeactivateArea(areaId);
		}
	}

	private void PushSwitchJob(SeasonModel model, ISwitchSeason job, TSeasonSwitchCallback? onComplete = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		double seasonTimelineValue = SeasonDefine.GetSeasonTimelineValue(job.Season);
		double forwardDistance = ForwardDistance(model.CurrentValue, seasonTimelineValue);
		model.PushSwitchJob(job, seasonTimelineValue, forwardDistance, onComplete);
		if (model.DriverPhase != ESeasonDriverPhase.Switching)
		{
			SetDriverPhase(model, ESeasonDriverPhase.Switching);
		}
	}

	private void InvokeJobComplete(ISeasonSwitchJob job, bool success)
	{
		TSeasonSwitchCallback onComplete = job.OnComplete;
		if (onComplete == null)
		{
			return;
		}
		job.OnComplete = null;
		try
		{
			onComplete(success);
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)19, "切换回调抛异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
		}
	}

	private void SetDriverPhase(SeasonModel model, ESeasonDriverPhase next)
	{
		if (model.DriverPhase != next)
		{
			model.DriverPhase = next;
		}
	}

	private void AdvanceDriver(SeasonModel model, double delta)
	{
		switch (model.DriverPhase)
		{
		case ESeasonDriverPhase.Switching:
			AdvanceSwitching(model, delta);
			break;
		case ESeasonDriverPhase.Looping:
			AdvanceLooping(model, delta);
			break;
		case ESeasonDriverPhase.Idle:
			break;
		}
	}

	private void AdvanceSwitching(SeasonModel model, double delta)
	{
		ISeasonSwitchJob seasonSwitchJob = model.PeekSwitchHead();
		if (seasonSwitchJob == null)
		{
			LeaveSwitching(model);
			return;
		}
		double num = seasonSwitchJob.Speed * delta;
		if (num < seasonSwitchJob.RemainDistance)
		{
			model.CurrentValue = WrapValue(model.CurrentValue + num);
			seasonSwitchJob.RemainDistance -= num;
			return;
		}
		model.CurrentValue = seasonSwitchJob.TargetValue;
		ISeasonSwitchJob seasonSwitchJob2 = model.PopSwitchHead();
		if (seasonSwitchJob2 != null)
		{
			InvokeJobComplete(seasonSwitchJob2, success: true);
		}
		if (model.PeekSwitchHead() == null)
		{
			LeaveSwitching(model);
		}
	}

	private void LeaveSwitching(SeasonModel model)
	{
		if (model.LoopConfig != null)
		{
			EnterLoopFromCurrentValue(model);
		}
		else
		{
			SetDriverPhase(model, ESeasonDriverPhase.Idle);
		}
	}

	private void AdvanceLooping(SeasonModel model, double delta)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ILoopSeasonChange? loopConfig = model.LoopConfig;
		ISeasonLoopState loopState = model.LoopState;
		if (loopConfig == null || loopState == null)
		{
			SetDriverPhase(model, ESeasonDriverPhase.Idle);
			return;
		}
		double phaseDuration = GetPhaseDuration(model, loopState.CurrentSeason, loopState.Phase);
		if (phaseDuration <= 0.0)
		{
			CompletePhase(model, loopState);
			return;
		}
		double num = phaseDuration - loopState.PhaseElapsed;
		if (delta < num)
		{
			loopState.PhaseElapsed += delta;
			model.CurrentValue = ComputePhaseValue(loopState, phaseDuration);
		}
		else
		{
			CompletePhase(model, loopState);
		}
	}

	private double GetPhaseDuration(SeasonModel model, ESeason season, ESeasonLoopPhase phase)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ISeasonLoopConfig seasonConfig = GetSeasonConfig(model, season);
		return (phase == ESeasonLoopPhase.Hold) ? seasonConfig.HoldTime : seasonConfig.SwitchTime;
	}

	private double ComputePhaseValue(ISeasonLoopState state, double duration)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (state.Phase == ESeasonLoopPhase.Hold)
		{
			return SeasonDefine.GetSeasonTimelineValue(state.CurrentSeason);
		}
		return LerpForward(state.CurrentSeason, SeasonDefine.GetNextSeasonInLoop(state.CurrentSeason), state.PhaseElapsed / duration);
	}

	private void CompletePhase(SeasonModel model, ISeasonLoopState state)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (state.Phase == ESeasonLoopPhase.Hold)
		{
			state.Phase = ESeasonLoopPhase.Transition;
		}
		else
		{
			state.CurrentSeason = SeasonDefine.GetNextSeasonInLoop(state.CurrentSeason);
			state.Phase = ESeasonLoopPhase.Hold;
		}
		state.PhaseElapsed = 0.0;
		model.CurrentValue = SeasonDefine.GetSeasonTimelineValue(state.CurrentSeason);
	}

	private ILocatedLoopPosition LocateLoopPosition(double value)
	{
		double num = WrapValue(value);
		int num2 = (int)Math.Floor(num * 4.0 + 0.0004) % 4;
		double num3 = (double)num2 / 4.0;
		double num4 = Math.Abs(num - num3);
		ESeasonLoopPhase phase = ((!(num4 < 0.0001) && !(num4 > 0.9999)) ? ESeasonLoopPhase.Transition : ESeasonLoopPhase.Hold);
		return new LocatedLoopPosition
		{
			Season = SeasonByQuarter[num2],
			Phase = phase
		};
	}

	private double ComputePhaseElapsed(double value, ILocatedLoopPosition located, SeasonModel model)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (located.Phase == ESeasonLoopPhase.Hold)
		{
			return 0.0;
		}
		float switchTime = GetSeasonConfig(model, located.Season).SwitchTime;
		if (switchTime <= 0f)
		{
			return 0.0;
		}
		double seasonTimelineValue = SeasonDefine.GetSeasonTimelineValue(located.Season);
		double num = SeasonDefine.GetSeasonTimelineValue(SeasonDefine.GetNextSeasonInLoop(located.Season));
		if (num <= seasonTimelineValue)
		{
			num++;
		}
		return (((value < seasonTimelineValue) ? (value + 1.0) : value) - seasonTimelineValue) / (num - seasonTimelineValue) * (double)switchTime;
	}

	private double LerpForward(ESeason from, ESeason to, double t)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		double seasonTimelineValue = SeasonDefine.GetSeasonTimelineValue(from);
		double num = SeasonDefine.GetSeasonTimelineValue(to);
		if (num <= seasonTimelineValue)
		{
			num++;
		}
		return WrapValue(seasonTimelineValue + (num - seasonTimelineValue) * t);
	}

	private double ForwardDistance(double from, double to)
	{
		double num = (to - from) % 1.0;
		if (!(num < 0.0))
		{
			return num;
		}
		return num + 1.0;
	}

	private double WrapValue(double v)
	{
		return v % 1.0;
	}

	private ISeasonLoopConfig GetSeasonConfig(SeasonModel model, ESeason season)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected I4, but got Unknown
		return model.LoopConfigByIndex[(int)season];
	}

	private void WriteSeasonScalar(SeasonModel model)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (object.Equals(model.LastWrittenValue, model.CurrentValue))
		{
			if (_writeBurstActive)
			{
				_writeBurstActive = false;
			}
			return;
		}
		UMaterialParameterCollection materialAsset = model.MaterialAsset;
		Nullable timelineParamName = model.TimelineParamName;
		BP_MainGameInstance_C? gameInstance = GlobalData.GameInstance;
		UWorld val = ((gameInstance != null) ? UObjectExtensions.GetWorld((UObject)(object)gameInstance) : null);
		if (materialAsset == null || !timelineParamName.HasValue || val == null)
		{
			return;
		}
		try
		{
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)val, materialAsset, timelineParamName.Value, (float)model.CurrentValue);
			AudioSystem.Instance.SetRtpcValue("season_mpc_value", (float)model.CurrentValue, (Nullable)null);
			if (!_writeBurstActive)
			{
				_writeBurstActive = true;
			}
			model.LastWrittenValue = model.CurrentValue;
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)19, "写 MPC 失败", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
		}
	}

	private void WriteSeasonAudioState(SeasonModel model)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		ESeason season = LocateLoopPosition(model.CurrentValue).Season;
		if (model.LastReportedSeason != (Nullable)season)
		{
			model.LastReportedSeason = season;
			AudioSystem.Instance.SetState("game_scene_season", SeasonDefine.GetSeasonAudioName(season), true);
		}
	}

	public static SeasonController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SeasonController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SeasonController()
	{
		ESeason[] array = new ESeason[4];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._6256A4B0BE4127B6FF9FA076FE7595961BC296521BD01220F64C6F95768C1FDD));
		SeasonByQuarter = array;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
