using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;

public class FormationEditSortController : UiControllerBase
{
	private const string BLOCK_FOCUS_TAG = "FormationEditSort";

	private static HashSet<int>? ShieldWhiteList;

	private static bool IsInputBlocked;

	private static FormationEditSortController? _Instance;

	public static bool IsSortMode => GetView()?.IsGamePadSort ?? false;

	public static FormationEditSortController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType current)
	{
		if (!Info.Instance.IsInGamepad())
		{
			Cancel();
		}
	}

	public static void AddCustomShieldHotKeyComponentSetData(int index)
	{
		ShieldWhiteList.Add(index);
	}

	public static void ReleaseInputBlock()
	{
		SetInputBlocked(blocked: false);
	}

	public static bool CanEnterSortMode()
	{
		FormationEditView view = GetView();
		if (view != null && !view.IsGamePadSort)
		{
			return view.CanBeginGamePadSort();
		}
		return false;
	}

	public static void EnterSortMode()
	{
		if (CanEnterSortMode())
		{
			FormationEditView? view = GetView();
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "FormationEditSort-Enter", default(ReadOnlySpan<(string, object)>));
			view.BeginGamePadSort();
			SetInputBlocked(view.IsGamePadSort);
		}
	}

	public static void Confirm()
	{
		FormationEditView view = GetView();
		if (view != null && view.IsGamePadSort)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "FormationEditSort-Confirm", default(ReadOnlySpan<(string, object)>));
			SetInputBlocked(blocked: false);
			view.EndGamePadSort(isCancel: false);
		}
	}

	public static void Cancel()
	{
		FormationEditView view = GetView();
		if (view != null && view.IsGamePadSort)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "FormationEditSort-Cancel", default(ReadOnlySpan<(string, object)>));
			SetInputBlocked(blocked: false);
			view.EndGamePadSort(isCancel: true);
		}
	}

	public static void MoveSort(int delta)
	{
		GetView()?.MoveGamePadSort(delta);
	}

	private static FormationEditView? GetView()
	{
		return UiManager.Instance.GetViewByName(EUiViewName.FormationEditView) as FormationEditView;
	}

	private static void SetInputBlocked(bool blocked)
	{
		if (IsInputBlocked != blocked)
		{
			IsInputBlocked = blocked;
			UiNavigationModel.Instance.CustomShieldHotKeyComponent(ShieldWhiteList, !blocked);
			if (blocked)
			{
				UiNavigationGlobalData.AddBlockListenerFocusTag("FormationEditSort");
			}
			else
			{
				UiNavigationGlobalData.DeleteBlockListenerFocusTag("FormationEditSort");
			}
		}
	}

	public static FormationEditSortController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new FormationEditSortController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
		OnCreateStaticDefaultValue();
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
		OnResetStaticDefaultValue();
	}

	private static void OnCreateStaticDefaultValue()
	{
		ShieldWhiteList = new HashSet<int>();
		IsInputBlocked = false;
	}

	private static void OnResetStaticDefaultValue()
	{
		ShieldWhiteList = null;
		IsInputBlocked = false;
	}

	static FormationEditSortController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
