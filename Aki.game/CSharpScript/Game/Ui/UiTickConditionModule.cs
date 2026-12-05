using System;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiTickConditionModule
{
	private readonly string Tag;

	private Action<float> FinishCallback;

	private Action<float> StopCallback;

	private Func<float, bool> CheckCondition;

	private float CurrentTickTime;

	private int TickId = -1;

	public UiTickConditionModule(string tag)
	{
		Tag = tag;
	}

	public void StartTick(Func<float, bool> checkCondition, Action<float> stopCallback, Action<float> finishCallback)
	{
		CheckCondition = checkCondition;
		StopCallback = stopCallback;
		FinishCallback = finishCallback;
		TickId = TickSystem.Instance.Add((Action<float>)Tick, "UiTickConditionModule", (ETickingGroup)0, true, 0, false).Id;
	}

	public void ManualStopTick()
	{
		if (StopCallback != null)
		{
			Log.Instance.Info((ELogModule)212, (ELogAuthor)10, "手动停止Tick,执行停止回调", new ReadOnlySpan<(string, object)>(("标识", (object)Tag)));
			StopCallback?.Invoke(CurrentTickTime);
			StopTick();
		}
	}

	private void StopTick()
	{
		RemoveTick();
		CurrentTickTime = 0f;
		CheckCondition = null;
		StopCallback = null;
		FinishCallback = null;
	}

	private void RemoveTick()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
		}
	}

	private void Tick(float deltaTime)
	{
		Func<float, bool> checkCondition = CheckCondition;
		if (checkCondition != null && checkCondition(deltaTime))
		{
			FinishCallback?.Invoke(CurrentTickTime);
			StopCallback?.Invoke(CurrentTickTime);
			StopTick();
		}
		else
		{
			CurrentTickTime += deltaTime;
		}
	}
}
