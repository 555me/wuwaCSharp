using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabFloatCountDownView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private float CurrentTime;

	private string Millisecond = "";

	private string MinuteText = "";

	private string SecondText = "";

	private bool IsPaused;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		CurrentTime = DollGrabMachineController.Instance.RemainingTime / 1000f;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffsetY(RootItem.GetAnchorOffsetY() + 50f);
		}
		EventSystem.Instance.Add<float>(EEventName.OnDollGrabMachineRemainingTimeAdd, OnRemainingTimeAdd);
		EventSystem.Instance.Add(EEventName.OnDollGrabMachinePause, (Action)OnDollGrabMachinePause);
		EventSystem.Instance.Add(EEventName.OnDollGrabMachineResume, (Action)OnDollGrabMachineResume);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove<float>(EEventName.OnDollGrabMachineRemainingTimeAdd, OnRemainingTimeAdd);
		EventSystem.Instance.Remove(EEventName.OnDollGrabMachinePause, (Action)OnDollGrabMachinePause);
		EventSystem.Instance.Remove(EEventName.OnDollGrabMachineResume, (Action)OnDollGrabMachineResume);
	}

	protected override void OnTick(float delta)
	{
		if (!TickSystem.Instance.IsPaused && !IsPaused)
		{
			CurrentTime -= delta * Time.Instance.TimeDilation / 1000f;
			CurrentTime = Math.Max(CurrentTime, 0f);
			UpdateCountDown();
			SetExtraText(MinuteText, SecondText, Millisecond);
		}
	}

	private void UpdateCountDown()
	{
		float currentTime = CurrentTime;
		double num = Math.Floor((double)currentTime % TimeUtil.Instance.Hour / TimeUtil.Instance.Minute);
		MinuteText = $"{((num < 10.0) ? "0" : "")}{num}";
		double num2 = Math.Floor((double)currentTime % TimeUtil.Instance.Minute);
		SecondText = $"{((num2 < 10.0) ? "0" : "")}{num2}";
		double num3 = Math.Floor(((double)currentTime - Math.Floor(currentTime)) * 100.0);
		Millisecond = $"{((num3 < 10.0) ? "0" : "")}{num3}";
	}

	protected void SetExtraText(string minute, string second, string millionSecond)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"{minute}:{second}:{millionSecond}", true);
		}
	}

	private void OnRemainingTimeAdd(float num)
	{
		CurrentTime = DollGrabMachineController.Instance.RemainingTime / 1000f;
	}

	private void OnDollGrabMachinePause()
	{
		IsPaused = true;
	}

	private void OnDollGrabMachineResume()
	{
		IsPaused = false;
	}
}
