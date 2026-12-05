using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowBase
{
	private readonly List<Action> StepArray = new List<Action>();

	private int CurrentStep = -1;

	private bool IsFinish
	{
		get
		{
			if (CurrentStep > 0)
			{
				return CurrentStep >= StepArray.Count;
			}
			return false;
		}
	}

	public InstanceDungeonEntranceFlowBase()
	{
		OnCreate();
	}

	private void DoNextStep()
	{
		CurrentStep++;
		if (CurrentStep < 0 || CurrentStep >= StepArray.Count)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)16, "副本进入流程执行失败，当前步数与总步数不匹配！", new ReadOnlySpan<(string, object)>(("CurrentStep", (object)CurrentStep)));
		}
		else
		{
			StepArray[CurrentStep]();
		}
	}

	public void Reset()
	{
		CurrentStep = -1;
	}

	public void ResetToBeforeLast()
	{
		CurrentStep = StepArray.Count - 2;
	}

	public void Start()
	{
		Reset();
		DoNextStep();
	}

	public void Flow()
	{
		if (!IsFinish)
		{
			DoNextStep();
		}
	}

	public void RevertStep()
	{
		if (!IsFinish)
		{
			CurrentStep--;
		}
	}

	public void OnEditBattleViewClose()
	{
		OnEditBattleViewCloseCall();
	}

	protected void AddStep(Action step)
	{
		StepArray.Add(step);
	}

	protected virtual void OnCreate()
	{
	}

	protected virtual void OnEditBattleViewCloseCall()
	{
	}
}
