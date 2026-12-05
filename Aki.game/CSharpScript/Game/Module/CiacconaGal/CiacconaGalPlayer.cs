using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalPlayer : Singleton
{
	private readonly StateMachine<CiacconaGalPlayer, ECiacconaGalPlayerState>? StateMachine;

	private readonly List<Action<ECiacconaGalPlayerState>> StateChangeCallbacks;

	public int CurHandlingStepId;

	public int CurHandlingChapterId;

	private int InternalStatePendingToSwitch;

	private ICiacconaGalTextAnimHandler? InternalAnimHandler;

	private readonly Dictionary<int, bool> InternalStepAnimPlayRecordMap;

	private static CiacconaGalPlayer? _instance;

	public ECiacconaGalPlayerState StatePendingToSwitch => (ECiacconaGalPlayerState)InternalStatePendingToSwitch;

	public ICiacconaGalTextAnimHandler? AnimHandler => InternalAnimHandler;

	public static CiacconaGalPlayer Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CiacconaGalPlayer();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public CiacconaGalPlayer()
	{
		StateMachine = new StateMachine<CiacconaGalPlayer, ECiacconaGalPlayerState>(this, (Action<ECiacconaGalPlayerState, ECiacconaGalPlayerState>)null);
		StateMachine.AddState<CiacconaGalPlayerInitializingState>(ECiacconaGalPlayerState.Initializing, (IEntityArgs)null);
		StateMachine.AddState<CiacconaGalPlayerPausingState>(ECiacconaGalPlayerState.Pausing, (IEntityArgs)null);
		StateMachine.AddState<CiacconaGalPlayerPlayingState>(ECiacconaGalPlayerState.Playing, (IEntityArgs)null);
		StateMachine.AddState<CiacconaGalPlayerSkippingState>(ECiacconaGalPlayerState.Skipping, (IEntityArgs)null);
		StateMachine.AddState<CiacconaGalPlayerChoosingState>(ECiacconaGalPlayerState.Choosing, (IEntityArgs)null);
		StateMachine.AddState<CiacconaGalPlayerSubEndingState>(ECiacconaGalPlayerState.SubEnding, (IEntityArgs)null);
		StateMachine.AddState<CiacconaGalPlayerProtectingState>(ECiacconaGalPlayerState.Protecting, (IEntityArgs)null);
		StateMachine.AddState<CiacconaGalPlayerBeforeSubEndingState>(ECiacconaGalPlayerState.BeforeSubEnding, (IEntityArgs)null);
		StateMachine.AddState<CiacconaGalPlayerChoiceProtectingState>(ECiacconaGalPlayerState.ChoiceProtecting, (IEntityArgs)null);
		StateMachine.Start(ECiacconaGalPlayerState.Initializing);
		StateChangeCallbacks = new List<Action<ECiacconaGalPlayerState>>();
		InternalStepAnimPlayRecordMap = new Dictionary<int, bool>();
	}

	public void AddOnStateChange(Action<ECiacconaGalPlayerState> callback)
	{
		StateChangeCallbacks.Add(callback);
	}

	public void RemoveOnStateChange(Action<ECiacconaGalPlayerState> callback)
	{
		int num = StateChangeCallbacks.IndexOf(callback);
		if (num >= 0)
		{
			StateChangeCallbacks.RemoveAt(num);
		}
	}

	public void SetAnimHandler(ICiacconaGalTextAnimHandler handler)
	{
		InternalAnimHandler = handler;
	}

	public bool HasPlayedStepAnim(int stepId)
	{
		bool value;
		return InternalStepAnimPlayRecordMap.TryGetValue(stepId, out value) & value;
	}

	public ECiacconaGalPlayerState GetCurState()
	{
		return StateMachine.CurrentState.Value;
	}

	public void TrySwitchToState(ECiacconaGalPlayerState state)
	{
		InternalStatePendingToSwitch = (int)state;
	}

	public void SwitchState()
	{
		if (InternalStatePendingToSwitch == 0)
		{
			Log.Instance.Warn((ELogModule)265, (ELogAuthor)75, "GalPlayer: 无状态切换请求", default(ReadOnlySpan<(string, object)>));
		}
		else if (AnimHandler == null && InternalStatePendingToSwitch == 2)
		{
			Log.Instance.Warn((ELogModule)265, (ELogAuthor)75, "GalPlayer: 未注册TextAnim组件, 禁止切换至播放态", new ReadOnlySpan<(string, object)>(("目标状态: ", (object)InternalStatePendingToSwitch)));
		}
		else
		{
			StateMachine.Switch((ECiacconaGalPlayerState)InternalStatePendingToSwitch);
		}
	}

	public void ClearStatePendingToSwitchByState(BaseCiacconaGalPlayerState state)
	{
		if (state != null)
		{
			InternalStatePendingToSwitch = 0;
		}
	}

	public void TryContinue(int toStepId)
	{
		if (CiacconaGalModel.Instance.TryPushCurStepDataById(toStepId))
		{
			CurHandlingStepId = toStepId;
			CiacconaGalStepData stepDataById = CiacconaGalModel.Instance.GetStepDataById(toStepId);
			if (stepDataById.HasText)
			{
				TrySwitchToState(ECiacconaGalPlayerState.Playing);
			}
			else if (stepDataById.Type == ECiacconaGalStepType.Choice)
			{
				TrySwitchToState(ECiacconaGalPlayerState.ChoiceProtecting);
			}
			else if (stepDataById.Type == ECiacconaGalStepType.End)
			{
				TrySwitchToState(ECiacconaGalPlayerState.SubEnding);
			}
			else
			{
				TrySwitchToState(ECiacconaGalPlayerState.Pausing);
			}
		}
	}

	public void OnClick(int? id = null)
	{
		(StateMachine.GetState(StateMachine.CurrentState.Value) as BaseCiacconaGalPlayerState).OnClick(id);
	}

	public void NotifyStateChange(ECiacconaGalPlayerState state)
	{
		foreach (Action<ECiacconaGalPlayerState> stateChangeCallback in StateChangeCallbacks)
		{
			stateChangeCallback(state);
		}
	}

	public void Reset()
	{
		CurHandlingStepId = 0;
		CurHandlingChapterId = 0;
		InternalStatePendingToSwitch = 0;
		StateMachine.Switch(ECiacconaGalPlayerState.Initializing);
		InternalStepAnimPlayRecordMap.Clear();
	}

	public void Release()
	{
		Reset();
		StateChangeCallbacks.Clear();
	}

	public void OnAnimEnd()
	{
		CiacconaGalStepData stepDataById = CiacconaGalModel.Instance.GetStepDataById(CurHandlingStepId);
		if (stepDataById != null)
		{
			InternalStepAnimPlayRecordMap[stepDataById.Id] = true;
			switch (stepDataById.Type)
			{
			case ECiacconaGalStepType.Choice:
				TrySwitchToState(ECiacconaGalPlayerState.ChoiceProtecting);
				break;
			case ECiacconaGalStepType.Normal:
				TrySwitchToState(ECiacconaGalPlayerState.Protecting);
				break;
			case ECiacconaGalStepType.End:
				TrySwitchToState(ECiacconaGalPlayerState.BeforeSubEnding);
				break;
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CiacconaGalPlayer? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CiacconaGalPlayer()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
