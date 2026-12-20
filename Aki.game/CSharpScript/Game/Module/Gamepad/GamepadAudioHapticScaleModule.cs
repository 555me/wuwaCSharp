using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

namespace CSharpScript.Game.Module.Gamepad;

public class GamepadAudioHapticScaleModule
{
	private bool inFight;

	private bool declaredLowLevelPlot;

	public void Init()
	{
		AddEvents();
		PushScale("Init");
	}

	public void Clear()
	{
		RemoveEvents();
		inFight = false;
		declaredLowLevelPlot = false;
		UKuroAudioStatics.SetDualSenseAudioHapticSceneScale(GamepadConfig.Instance.GetAudioHapticSceneScaleDefault());
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnPlotStart);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotEnd);
		EventSystem.Instance.Add(EEventName.PlotConfigChanged, (Action)OnPlotConfigChanged);
		EventSystem.Instance.Add<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
		EventSystem.Instance.Add(EEventName.OnMotorRadioStateChanged, (Action)OnMotorRadioStateChanged);
		EventSystem.Instance.Add(EEventName.EnterGameSuccess, (Action)OnEnterGameSuccess);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove<PlotInfo>(EEventName.PlotNetworkStart, OnPlotStart);
		EventSystem.Instance.Remove<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotEnd);
		EventSystem.Instance.Remove(EEventName.PlotConfigChanged, (Action)OnPlotConfigChanged);
		EventSystem.Instance.Remove<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
		EventSystem.Instance.Remove(EEventName.OnMotorRadioStateChanged, (Action)OnMotorRadioStateChanged);
		EventSystem.Instance.Remove(EEventName.EnterGameSuccess, (Action)OnEnterGameSuccess);
	}

	private void OnPlotStart(PlotInfo plotInfo)
	{
		declaredLowLevelPlot = plotInfo.PlotLevel == EPlotLevel.LevelD || plotInfo.PlotLevel == EPlotLevel.LevelE;
		PushScale("PlotStart");
	}

	private void OnPlotEnd(PlotResultInfo _)
	{
		declaredLowLevelPlot = false;
		PushScale("PlotEnd");
	}

	private void OnPlotConfigChanged()
	{
		PushScale("PlotConfigChanged");
	}

	private void OnBattleStateChanged(bool bStart)
	{
		inFight = bStart;
		PushScale("BattleState");
	}

	private void OnMotorRadioStateChanged()
	{
		PushScale("MotorRadioState");
	}

	private void OnEnterGameSuccess()
	{
		PushScale("EnterGameSuccess");
	}

	private void PushScale(string reason)
	{
		GamepadConfig instance = GamepadConfig.Instance;
		MotorcycleMusicPlayerController instance2 = MotorcycleMusicPlayerController.Instance;
		bool isInPlot = PlotModel.Instance.IsInPlot;
		bool flag = instance2 != null && (instance2.IsOnMotorcycle || instance2.IsInMecha);
		bool flag2 = instance2?.IsRadioPlaying ?? false;
		float dualSenseAudioHapticSceneScale;
		if (isInPlot && !declaredLowLevelPlot && PlotModel.Instance.IsInHighLevelPlot())
		{
			dualSenseAudioHapticSceneScale = instance.GetAudioHapticSceneScalePlot();
		}
		else if (isInPlot)
		{
			dualSenseAudioHapticSceneScale = instance.GetAudioHapticSceneScalePlotLevelD();
		}
		else if (flag & flag2)
		{
			dualSenseAudioHapticSceneScale = instance.GetAudioHapticSceneScaleVehicleRadio();
		}
		else if (inFight)
		{
			dualSenseAudioHapticSceneScale = instance.GetAudioHapticSceneScaleFight();
		}
		else
		{
			dualSenseAudioHapticSceneScale = ((!flag) ? instance.GetAudioHapticSceneScaleDefault() : instance.GetAudioHapticSceneScaleVehicle());
		}
		UKuroAudioStatics.SetDualSenseAudioHapticSceneScale(dualSenseAudioHapticSceneScale);
	}
}
