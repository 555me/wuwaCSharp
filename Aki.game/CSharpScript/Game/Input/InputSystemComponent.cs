using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Input;

public class InputSystemComponent : IInputHandler
{
	private InputFilter? InputGroup;

	private readonly Dictionary<EUiViewName, HashSet<EInputAction>> InputActionViewsMap = new Dictionary<EUiViewName, HashSet<EInputAction>>();

	public InputSystemComponent()
	{
		SetNormalAction();
	}

	public void ReceiveBeginPlay()
	{
		EventSystem.Instance.Add(EEventName.UnBlockCharacterAction, (Action)UnBlockCharacterEvent);
		EventSystem.Instance.Add(EEventName.ResetSystemAction, (Action)ResetSystemActionEvent);
		EventSystem.Instance.Add(EEventName.ResetNormalAction, (Action)ResetNormalActionEvent);
	}

	public void ReceiveEndPlay()
	{
		EventSystem.Instance.Remove(EEventName.UnBlockCharacterAction, (Action)UnBlockCharacterEvent);
		EventSystem.Instance.Remove(EEventName.ResetSystemAction, (Action)ResetSystemActionEvent);
		EventSystem.Instance.Remove(EEventName.ResetNormalAction, (Action)ResetNormalActionEvent);
	}

	private void UnBlockCharacterEvent()
	{
		InputGroup = new InputFilter(null, null, null, null);
	}

	private void ResetSystemActionEvent()
	{
		SetCurrentSystemAction();
	}

	protected void SetInputActionList(EInputAction action, EUiViewName uiViewName)
	{
		HashSet<EInputAction> hashSet = new HashSet<EInputAction>();
		if (action != EInputAction.None)
		{
			hashSet.Add(action);
		}
		if (InputFilterManager.CharacterSystemViewActions.TryGetValue(uiViewName, out HashSet<EInputAction> value))
		{
			foreach (EInputAction item in value)
			{
				hashSet.Add(item);
			}
		}
		InputActionViewsMap[uiViewName] = hashSet;
	}

	protected void SetCurrentSystemAction()
	{
		HashSet<EInputAction> hashSet = new HashSet<EInputAction>();
		foreach (HashSet<EInputAction> value in InputActionViewsMap.Values)
		{
			foreach (EInputAction item in value)
			{
				hashSet.Add(item);
			}
		}
		InputGroup = new InputFilter(hashSet, InputFilterManager.CharacterActions, null, InputFilterManager.CharacterAxes);
	}

	private void ResetNormalActionEvent()
	{
		SetNormalAction();
	}

	protected void SetNormalAction()
	{
		HashSet<EInputAction> hashSet = new HashSet<EInputAction>();
		foreach (EInputAction key in InputFilterManager.CharacterSystemActions.Keys)
		{
			hashSet.Add(key);
		}
		InputGroup = new InputFilter(hashSet, null, null, null);
	}

	public int GetPriority()
	{
		return 1;
	}

	public InputFilter GetInputFilter()
	{
		return InputGroup;
	}

	public void HandlePressEvent(EInputAction action, float time)
	{
		if (InputFilterManager.CharacterSystemActions.TryGetValue(action, out var value))
		{
			EventSystem.Instance.Emit(EEventName.HotKeyInput, value);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.ViewHotKeyInputPress, action);
		}
	}

	public void HandleReleaseEvent(EInputAction action, float time)
	{
		if (!InputFilterManager.CharacterSystemActions.TryGetValue(action, out var _))
		{
			EventSystem.Instance.Emit(EEventName.ViewHotKeyInputRelease, action);
		}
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
