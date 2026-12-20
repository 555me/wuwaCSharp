using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Module.Interaction;

public class InteractConfirmController : Singleton
{
	private readonly Dictionary<EInteractionConfirmBoxType, InteractConfirmActionBase> ActionMap = new Dictionary<EInteractionConfirmBoxType, InteractConfirmActionBase>();

	private int HandleId = 1;

	private (int, InteractConfirmActionBase)? ExecutingAction;

	private static InteractConfirmController? _instance;

	public static InteractConfirmController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new InteractConfirmController();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void RegisterActions()
	{
		SetupAction((EInteractionConfirmBoxType)0, () => new CommonConfirmBoxAction());
		SetupAction((EInteractionConfirmBoxType)1, () => new HonamiStoryConfirmBoxAction());
		SetupAction((EInteractionConfirmBoxType)2, () => new HonamiStoryLeaveTipAction());
	}

	private void SetupAction<T>(EInteractionConfirmBoxType type, Func<T> ctor) where T : InteractConfirmActionBase
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!ActionMap.ContainsKey(type))
		{
			T value = ctor();
			ActionMap[type] = value;
		}
	}

	public int HandleAction(CommonInteractOption option, Action<int, bool, CommonInteractOption> confirmCallback)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (option == null || ((IInteractOption)option).ConfirmBox == null)
		{
			return 0;
		}
		InteractConfirmActionBase action = GetAction(((IInteractOption)option).ConfirmBox.Type.Type);
		if (action == null)
		{
			Log.Instance.Error((ELogModule)133, (ELogAuthor)94, "[交互二次确认] 未注册的二次确认类型", new ReadOnlySpan<(string, object)>(("二次确认类型", (object)((IInteractOption)option).ConfirmBox.Type)));
			return 0;
		}
		if (ExecutingAction.HasValue)
		{
			ExecutingAction.Value.Item2.Cancel();
		}
		int num = HandleId++;
		InteractSecondConfirmContext interactSecondConfirmContext = InteractSecondConfirmContext.Create(num, option);
		interactSecondConfirmContext.ConfirmCallback = (int handle, bool confirmResult, CommonInteractOption arg) =>
		{
			if (CheckHandleValid(handle))
			{
				confirmCallback(handle, confirmResult, arg);
				ExecutingAction = null;
			}
		};
		if (!action.Execute(interactSecondConfirmContext))
		{
			return 0;
		}
		ExecutingAction = (num, action);
		return num;
	}

	public void CancelAction(int handle)
	{
		ref(int, InteractConfirmActionBase)? executingAction = ref ExecutingAction;
		if (executingAction.HasValue && executingAction.GetValueOrDefault().Item1 == handle)
		{
			ExecutingAction.Value.Item2.Cancel();
			ExecutingAction = null;
		}
	}

	public InteractConfirmActionBase? GetAction(EInteractionConfirmBoxType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (ActionMap.TryGetValue(type, out InteractConfirmActionBase value))
		{
			return value;
		}
		return null;
	}

	public void ReleaseAction(EInteractionConfirmBoxType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (ActionMap.ContainsKey(type))
		{
			ActionMap.Remove(type);
		}
	}

	public bool CheckHandleValid(int handle)
	{
		ref(int, InteractConfirmActionBase)? executingAction = ref ExecutingAction;
		if (!executingAction.HasValue)
		{
			return false;
		}
		return executingAction.GetValueOrDefault().Item1 == handle;
	}

	public void Clear()
	{
		if (ExecutingAction.HasValue)
		{
			ExecutingAction.Value.Item2.Cancel();
		}
		ExecutingAction = null;
		ActionMap.Clear();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		InteractConfirmController? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static InteractConfirmController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
