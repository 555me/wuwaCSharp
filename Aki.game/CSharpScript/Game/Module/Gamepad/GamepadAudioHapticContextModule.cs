using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

namespace CSharpScript.Game.Module.Gamepad;

public class GamepadAudioHapticContextModule
{
	private bool hudActive;

	private bool gamePaused;

	public void Init()
	{
		AddEvents();
		PushContextState("Init");
	}

	public void Clear()
	{
		RemoveEvents();
		hudActive = false;
		gamePaused = false;
		UKuroAudioStatics.SetDualSenseAudioHapticContextActive(false);
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Add(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
		EventSystem.Instance.Add(EEventName.EnterGameSuccess, (Action)OnEnterGameSuccess);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnPlotNetworkStart);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
		EventSystem.Instance.Add<bool>(EEventName.OnSetGamePaused, OnSetGamePaused);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Remove(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
		EventSystem.Instance.Remove(EEventName.EnterGameSuccess, (Action)OnEnterGameSuccess);
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnPlotNetworkStart));
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotNetworkEnd));
		EventSystem.Instance.Remove<bool>(EEventName.OnSetGamePaused, OnSetGamePaused);
	}

	private void OnActiveBattleView()
	{
		hudActive = true;
		PushContextState("ActiveBattleView");
	}

	private void OnDisActiveBattleView()
	{
		hudActive = false;
		PushContextState("DisActiveBattleView");
	}

	private void OnSetGamePaused(bool paused)
	{
		gamePaused = paused;
		PushContextState(paused ? "GamePaused" : "GameResumed");
	}

	private void OnEnterGameSuccess()
	{
		gamePaused = TickSystem.Instance.IsSetPaused;
		PushContextState("EnterGameSuccess");
	}

	private void OnPlotNetworkStart(PlotInfo plotInfo)
	{
		PushContextState("PlotStart");
	}

	private void OnPlotNetworkEnd(PlotResultInfo plotResult)
	{
		PushContextState("PlotEnd");
	}

	private void PushContextState(string reason)
	{
		bool isInPlot = PlotModel.Instance.IsInPlot;
		UKuroAudioStatics.SetDualSenseAudioHapticContextActive((hudActive | isInPlot) && !gamePaused);
	}
}
