using System;
using System.Collections.Generic;

public class AudioFilterController : Singleton
{
	private int Uid;

	private readonly Dictionary<int, AudioFilterState> FilterMap = new Dictionary<int, AudioFilterState>();

	private readonly PriorityQueue<AudioFilterState> GameplayFilterStack = new PriorityQueue<AudioFilterState>(AudioFilterState.Compare);

	private readonly PriorityQueue<AudioFilterState> UiFilterStack = new PriorityQueue<AudioFilterState>(AudioFilterState.Compare);

	private readonly PriorityQueue<AudioFilterState> SceneFilterStack = new PriorityQueue<AudioFilterState>(AudioFilterState.Compare);

	private readonly AudioFilterState NoneFilterState = new AudioFilterState(0, "none");

	private IFilterState CurrentFilterStateInternal;

	private static AudioFilterController? _instance;

	private IFilterState CurrentFilterState
	{
		get
		{
			return CurrentFilterStateInternal;
		}
		set
		{
			if (CurrentFilterStateInternal == value)
			{
				return;
			}
			if (CurrentFilterStateInternal.State != value.State)
			{
				if (string.IsNullOrEmpty(value.State))
				{
					Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[FilterState] [SetCurrent] 传入异常的State", ("State", (object)value.State));
					return;
				}
				AudioSystem.Instance.SetState("filter", value.State, check: false);
			}
			CurrentFilterStateInternal = value;
		}
	}

	public static AudioFilterController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new AudioFilterController();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	protected override bool OnInit()
	{
		CurrentFilterStateInternal = NoneFilterState;
		return true;
	}

	private void UpdateFilterState()
	{
		if (!GameplayFilterStack.Empty)
		{
			CurrentFilterState = GameplayFilterStack.Top;
		}
		else if (!UiFilterStack.Empty && UiFilterStack.Top.State != "none")
		{
			CurrentFilterState = UiFilterStack.Top;
		}
		else if (!SceneFilterStack.Empty)
		{
			CurrentFilterState = SceneFilterStack.Top;
		}
		else
		{
			CurrentFilterState = NoneFilterState;
		}
	}

	public int PushFilterState(string state, PriorityQueue<AudioFilterState> stack, string context = "", int priority = 0)
	{
		int num = ++Uid;
		AudioFilterState audioFilterState = CreateFilterState(num, state, priority);
		stack.Push(audioFilterState);
		FilterMap[num] = audioFilterState;
		UpdateFilterState();
		return num;
	}

	public void RemoveFilterState(int uid, PriorityQueue<AudioFilterState> stack, string context)
	{
		if (uid <= 0)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)43, "[FilterState] [Remove] uid不大于零,跳过", ("Context", (object)context));
			return;
		}
		AudioFilterState value = null;
		FilterMap.TryGetValue(uid, out value);
		if (value == null)
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[FilterState] [Remove] 传入异常的uid", ("uid", (object)uid));
			return;
		}
		stack.Remove(value);
		FilterMap.Remove(uid);
		UpdateFilterState();
	}

	public int PushGameplayFilterState(string state, string context)
	{
		return PushFilterState(state, GameplayFilterStack, "[Gameplay] " + context);
	}

	public void RemoveGameplayFilterState(int uid, string context)
	{
		RemoveFilterState(uid, GameplayFilterStack, "[Gameplay] " + context);
	}

	public int PushUiFilterState(string state, string ui)
	{
		return PushFilterState(state, UiFilterStack, "[UI] " + ui);
	}

	public void RemoveUiFilterState(int uid, string ui)
	{
		RemoveFilterState(uid, UiFilterStack, "[UI] " + ui);
	}

	public int PushSceneFilterState(string state, string context, int priority = 0)
	{
		return PushFilterState(state, SceneFilterStack, "[Scene]" + context, priority);
	}

	public void RemoveSceneFilterState(int uid, string context)
	{
		RemoveFilterState(uid, SceneFilterStack, "[Scene] " + context);
	}

	public AudioFilterState CreateFilterState(int uid, string state, int? priority = null)
	{
		if (!string.IsNullOrEmpty(state))
		{
			return new AudioFilterState(uid, state, priority);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("State", state);
		buffer[1] = ("priority", priority);
		instance.Error((ELogModule)34, (ELogAuthor)43, "[FilterState] [Create] 传入异常的State", buffer);
		return NoneFilterState;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		AudioFilterController? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static AudioFilterController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
