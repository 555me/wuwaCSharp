using System;
using System.Collections.Generic;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillInputHandler : IInputHandler
{
	public InputFilter? InputFilter = new InputFilter(Array.Empty<EInputAction>(), null, null, null);

	private Action<EInputAction>? PressCallback;

	private Action<EInputAction>? ReleaseCallback;

	public void InitCallback(Action<EInputAction> pressCallback, Action<EInputAction> releaseCallback)
	{
		PressCallback = pressCallback;
		ReleaseCallback = releaseCallback;
	}

	public void SetActionType(EInputAction actionType)
	{
		InputFilter.Actions.Clear();
		InputFilter.Actions.Add(actionType);
	}

	public void AddActionTypes(List<EInputAction>? actionTypes)
	{
		if (actionTypes == null)
		{
			return;
		}
		foreach (EInputAction actionType in actionTypes)
		{
			InputFilter.Actions.Add(actionType);
		}
	}

	public int GetPriority()
	{
		return 1;
	}

	public InputFilter GetInputFilter()
	{
		return InputFilter;
	}

	public void HandlePressEvent(EInputAction action, float time)
	{
		PressCallback?.Invoke(action);
	}

	public void HandleReleaseEvent(EInputAction action, float time)
	{
		ReleaseCallback?.Invoke(action);
	}

	public void HandleHoldEvent(EInputAction action, float time)
	{
	}

	public void HandleInputAxis(EInputAxis axis, float value)
	{
	}

	public void ClearInputAxis(bool nextFrame)
	{
	}

	public void ClearSingleAxisInput(EInputAxis axis, bool nextFrame)
	{
	}

	public void PreProcessInput(float deltaTime, bool gamePaused)
	{
	}

	public void PostProcessInput(float deltaTime, bool gamePaused)
	{
	}
}
