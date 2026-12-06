using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

namespace CSharpScript.Game.Module.Gamepad;

public class GamepadAudioHapticContextModule
{
	private bool hudActive;

	public void Init()
	{
		AddEvents();
		PushContextState("Init");
	}

	public void Clear()
	{
		RemoveEvents();
		hudActive = false;
		UKuroAudioStatics.SetDualSenseAudioHapticContextActive(false);
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Add(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
		EventSystem.Instance.Add(EEventName.EnterGameSuccess, (Action)OnEnterGameSuccess);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnPlotNetworkStart);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Remove(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
		EventSystem.Instance.Remove(EEventName.EnterGameSuccess, (Action)OnEnterGameSuccess);
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnPlotNetworkStart));
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotNetworkEnd));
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

	private void OnEnterGameSuccess()
	{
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
		UKuroAudioStatics.SetDualSenseAudioHapticContextActive(hudActive | isInPlot);
	}
}
