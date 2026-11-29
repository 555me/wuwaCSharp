using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay;

public class LevelEventLockMaskModule : IStaticVariableResetter
{
	private static bool IsLockMask;

	static LevelEventLockMaskModule()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void SetLockMask(bool state)
	{
		if (IsLockMask != state)
		{
			IsLockMask = state;
			RefreshLockMask(null);
			HandleEventSystem();
		}
	}

	public static void Clear()
	{
		SetLockMask(state: false);
	}

	private static void HandleEventSystem()
	{
		if (IsLockMask)
		{
			EventSystem.Instance.Add<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, RefreshLockMask);
		}
		else
		{
			EventSystem.Instance.Remove<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, RefreshLockMask);
		}
	}

	private static void RefreshLockMask(IReadOnlyList<InputDistributeTag>? _)
	{
		if (IsLockMask)
		{
			InputDistributeModel instance = InputDistributeModel.Instance;
			if (instance.IsTagMatchAnyCurrentInputTag("UiInputRoot.MouseInputTag") || instance.IsTagMatchAnyCurrentInputTag("UiInputRoot.ShortcutKeyTag") || instance.IsTagMatchAnyCurrentInputTag("UiInputRoot.Navigation"))
			{
				UiLayer.Instance.SetShowMaskLayer("LevelEventSetPlayerOperation", show: false);
			}
			else if (UiManager.Instance.IsViewShow(EUiViewName.BattleView))
			{
				UiLayer.Instance.SetShowMaskLayer("LevelEventSetPlayerOperation", show: true);
			}
			else
			{
				UiLayer.Instance.SetShowMaskLayer("LevelEventSetPlayerOperation", show: false);
			}
		}
		else
		{
			UiLayer.Instance.SetShowMaskLayer("LevelEventSetPlayerOperation", show: false);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		IsLockMask = false;
	}

	public static void ResetStaticDefaultValue()
	{
		IsLockMask = false;
	}
}
