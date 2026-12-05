using System;
using Aki.Config;
using AkiClient.Game.Aki.Render.RuntimeBP.GI;
using AkiClient.Game.Aki.Render.RuntimeBP.PCG.KuroRayMarchingCloud.PostVolumeGlobal;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.StaticScene;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.NewWorld.SceneItem.RefCompController;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Module.Weather;

public class ObservatoryModule
{
	private bool ObservatoryWorking;

	private TimerHandle? ObservatoryWorkingTimerHandle;

	private SimpleLevelSequenceActor? SimpleSequenceActor;

	private int AccelerationDuration;

	private double AccelerationPassedTime;

	private string? ObservatorySequencePath;

	private Action? FinishedCallback;

	private Action? AccelerateFinishedCallback;

	public bool AccelerateTime(int areaId, int duration, Action? callback = null, Action? accelerateFinishedCallback = null)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)162, (ELogAuthor)80, "[天文台]加速时间流逝", new ReadOnlySpan<(string, object)>(("AreaId", (object)areaId)));
		if (duration <= 0)
		{
			Log.Instance.Info((ELogModule)162, (ELogAuthor)80, "[天文台]加速时间流逝时长不合法", new ReadOnlySpan<(string, object)>(("Duration", (object)duration)));
			return false;
		}
		if (ObservatoryWorking)
		{
			return false;
		}
		Nullable config = ConfigObservatoryByAreaId.GetConfig(areaId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)162, (ELogAuthor)80, "[天文台]天气剧情配置不存在", new ReadOnlySpan<(string, object)>(("AreaId", (object)areaId)));
			return false;
		}
		ObservatoryWorking = true;
		AccelerationDuration = duration;
		AccelerationPassedTime = 0.0;
		AccelerateFinishedCallback = accelerateFinishedCallback;
		TimeOfDayController.Instance.PauseTime();
		EventSystem.Instance.Once(EEventName.PlotSequenceStarted, OnPlotSequenceStarted);
		EventSystem.Instance.Once(EEventName.PlotSequenceEnd, OnPlotSequenceEnd);
		FlowController instance = FlowController.Instance;
		Observatory value = config.Value;
		string flowListName = value.FlowListName;
		value = config.Value;
		int flowId = value.FlowId;
		value = config.Value;
		instance.StartFlowForCallback(flowListName, flowId, value.StateId, () =>
		{
			ObservatoryWorking = false;
			TimeOfDayController.Instance.ResumeTimeScale();
			PlayWeatherControlSequence(callback);
		}, null, 0L);
		return true;
	}

	public void PlayWeatherControlSequence(Action? callback = null)
	{
		FinishedCallback = callback;
		if (string.IsNullOrEmpty(ObservatorySequencePath))
		{
			ObservatorySequencePath = ConfigCommonParamById.GetStringConfig("ObservatorySequencePath");
		}
		if (string.IsNullOrEmpty(ObservatorySequencePath))
		{
			Log.Instance.Error((ELogModule)162, (ELogAuthor)80, "[天文台]天文台资源配置ObservatorySequencePath不存在, 检查c.参数.xlsx", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			PlaySequence(ObservatorySequencePath);
		}
	}

	private void OnPlotSequenceStarted()
	{
		StartAccelerateTime(AccelerationDuration);
	}

	private void OnPlotSequenceEnd()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("AccelerationPassedTime", AccelerationPassedTime);
		buffer[1] = ("AccelerationDuration", AccelerationDuration);
		instance.Info((ELogModule)162, (ELogAuthor)80, "[天文台]监听到Sequence停止事件, 恢复正常时间流逝", (ReadOnlySpan<(string, object)>)buffer);
		StopAccelerateTime();
	}

	private void StartAccelerateTime(int duration)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		if (!ObservatoryWorking)
		{
			if (ObservatoryWorkingTimerHandle != null)
			{
				TimerSystem.Instance.Remove(ObservatoryWorkingTimerHandle);
				ObservatoryWorkingTimerHandle = null;
			}
			return;
		}
		TimeOfDayModel timeOfDayModel = TimeOfDayModel.Instance;
		ULevelSequencePlayer sequencePlayer = SequenceModel.Instance.CurLevelSeqActor.SequencePlayer;
		FFrameRate frameRate = ((UMovieSceneSequencePlayer)sequencePlayer).GetFrameRate();
		double num = (double)((UMovieSceneSequencePlayer)sequencePlayer).GetFrameDuration() / ((double)frameRate.Numerator / (double)frameRate.Denominator);
		Log.Instance.Info((ELogModule)162, (ELogAuthor)80, "[天文台]计算Sequence播放时长(秒)", new ReadOnlySpan<(string, object)>(("Duration", (object)num)));
		double accelerationFactor = 1.0;
		if (num != 0.0)
		{
			accelerationFactor = (double)duration / TodDayTime.ConvertFromRealTimeSecond(num);
		}
		if (ObservatoryWorkingTimerHandle != null)
		{
			TimerSystem.Instance.Remove(ObservatoryWorkingTimerHandle);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("TODDuration", duration);
		buffer[1] = ("SequenceDuration", num);
		buffer[2] = ("AccelerationFactor", accelerationFactor);
		instance.Info((ELogModule)162, (ELogAuthor)80, "[天文台]加速时间", (ReadOnlySpan<(string, object)>)buffer);
		SetCloudSpeed(accelerationFactor);
		ObservatoryWorkingTimerHandle = TimerSystem.Instance.Forever((TTimerAction)((float deltaTime) =>
		{
			double num2 = TodDayTime.ConvertFromRealTimeSecond((double)deltaTime * TimeUtil.Instance.Millisecond) * accelerationFactor;
			double second = timeOfDayModel.GameTime.Second + num2;
			timeOfDayModel.GameTime.Second = second;
			UKuroRenderingRuntimeBPPluginBPLibrary.SetGlobalGITime((UObject)(object)GlobalData.World, (float)TodDayTime.ConvertToHour(second));
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("TODCurSecond", timeOfDayModel.GameTime.Second);
			buffer2[1] = ("PassedTime", AccelerationPassedTime);
			buffer2[2] = ("AccelerationDuration", AccelerationDuration);
			buffer2[3] = ("TODDeltaTime", num2);
			instance2.Info((ELogModule)162, (ELogAuthor)80, "[天文台]加速时间", (ReadOnlySpan<(string, object)>)buffer2);
			AccelerationPassedTime += num2;
			if (AccelerationPassedTime > (double)AccelerationDuration)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("TODCurSecond", timeOfDayModel.GameTime.Second);
				buffer3[1] = ("PassedTime", AccelerationPassedTime);
				buffer3[2] = ("AccelerationDuration", AccelerationDuration);
				instance3.Info((ELogModule)162, (ELogAuthor)80, "[天文台]加速时间流逝结束, 恢复正常时间流逝", (ReadOnlySpan<(string, object)>)buffer3);
				StopAccelerateTime();
			}
		}), 100f, 1f, (Stat)null, (string)null, true);
	}

	private void StopAccelerateTime()
	{
		if (ObservatoryWorkingTimerHandle != null)
		{
			TimerSystem.Instance.Remove(ObservatoryWorkingTimerHandle);
		}
		SimpleSequenceActor?.Clear();
		SimpleSequenceActor = null;
		ObservatoryWorkingTimerHandle = null;
		ObservatoryWorking = false;
		AccelerationDuration = 0;
		AccelerationPassedTime = 0.0;
		SetCloudSpeed(1.0);
		AccelerateFinishedCallback?.Invoke();
	}

	private void SetCloudSpeed(double speed)
	{
		Log.Instance.Info((ELogModule)162, (ELogAuthor)80, "[天文台]尝试设置体积云流速", new ReadOnlySpan<(string, object)>(("Speed", (object)speed)));
		UKuroGISystem kuroGISystem = UKuroGISystem.GetKuroGISystem(UObjectExtensions.GetWorld((UObject)(object)GlobalData.World));
		if (kuroGISystem == null)
		{
			Log.Instance.Error((ELogModule)162, (ELogAuthor)80, "[天文台]获取KuroGISystem失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!(kuroGISystem.GetKuroGlobalGIActor() is BP_GlobalGI_C { KuroVolumeCloudGlobal: var kuroVolumeCloudGlobal }))
		{
			Log.Instance.Error((ELogModule)162, (ELogAuthor)80, "[天文台]获取GlobalGI Actor失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!(((kuroVolumeCloudGlobal != null) ? kuroVolumeCloudGlobal.ChildActor : null) is BP_KuroVolumeCloud_Global_C bP_KuroVolumeCloud_Global_C))
		{
			Log.Instance.Error((ELogModule)162, (ELogAuthor)80, "[天文台]获取KuroVolumeCloud失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bP_KuroVolumeCloud_Global_C.VolumeCloudSpeedMulti = (float)speed;
		Log.Instance.Info((ELogModule)162, (ELogAuthor)80, "[天文台]设置体积云流速完成", new ReadOnlySpan<(string, object)>(("Speed", (object)bP_KuroVolumeCloud_Global_C.VolumeCloudSpeedMulti)));
	}

	private void PlaySequence(string path)
	{
		ResourceSystem.Instance.LoadAsync<ULevelSequence>(path, (Action<ULevelSequence, string>)((ULevelSequence? data, string _) =>
		{
			if (data == null || !((UnrealObject)data).IsValid())
			{
				Log.Instance.Error((ELogModule)162, (ELogAuthor)80, "[天文台]Sequence加载失败", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				if (SimpleSequenceActor == null || !SimpleSequenceActor.IsDirectorValid())
				{
					if (SimpleSequenceActor != null)
					{
						SimpleSequenceActor?.Clear();
					}
					SimpleSequenceActor = new SimpleLevelSequenceActor(data);
					SimpleSequenceActor.AddOnFinishedCallback(OnSequenceFinished);
				}
				else
				{
					SimpleSequenceActor.SetSequenceData(data);
				}
				SimpleSequenceActor.PlayLoop(bReverse: false, 0, null, null, new RefCompDefine.PlayRateStruct(1f, (EKuroEasingFuncType)0, 0f, 0f));
			}
		}), (EResourceLoadPriority)100, "js_undefined");
	}

	private void OnSequenceFinished()
	{
		FinishedCallback?.Invoke();
	}
}
