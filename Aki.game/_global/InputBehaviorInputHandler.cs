using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using UnrealEngine;

public class InputBehaviorInputHandler : ICharacterInputObserver
{
	private readonly HashSet<EInputAction> ObservedActions;

	private readonly HashSet<EInputAction> PressedActions = new HashSet<EInputAction>();

	private readonly List<IInputBehaviorReleaseEvent> ReleaseEvents = new List<IInputBehaviorReleaseEvent>();

	private readonly Dictionary<EInputAction, IInputBehaviorPressState> PressStateMap = new Dictionary<EInputAction, IInputBehaviorPressState>();

	private readonly double BeginTime;

	private readonly CharacterInputComponent InputComponent;

	private bool Registered;

	private int NextPressId;

	public InputBehaviorInputHandler(TArray<SInputBehavior> inputBehaviors, double beginTime, CharacterInputComponent inputComponent)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		BeginTime = beginTime;
		InputComponent = inputComponent;
		HashSet<EInputAction> hashSet = new HashSet<EInputAction>();
		for (int i = 0; i < inputBehaviors.Num(); i++)
		{
			TArray<SInputBehaviorCondition> behaviorConditionArray = inputBehaviors.Get(i).BehaviorConditionArray;
			for (int j = 0; j < behaviorConditionArray.Num(); j++)
			{
				SInputBehaviorCondition sInputBehaviorCondition = behaviorConditionArray.Get(j);
				if (TEnumAsByte<EInputBehaviorConditionType>.op_Implicit(sInputBehaviorCondition.ConditionType) == EInputBehaviorConditionType.按键按下 || TEnumAsByte<EInputBehaviorConditionType>.op_Implicit(sInputBehaviorCondition.ConditionType) == EInputBehaviorConditionType.按键抬起 || TEnumAsByte<EInputBehaviorConditionType>.op_Implicit(sInputBehaviorCondition.ConditionType) == EInputBehaviorConditionType.按键持续按住)
				{
					EInputAction? inputAction = GetInputAction(TEnumAsByte<EInputBehaviorInputAction>.op_Implicit(sInputBehaviorCondition.InputType));
					if (inputAction.HasValue)
					{
						hashSet.Add(inputAction.Value);
					}
				}
			}
		}
		ObservedActions = hashSet;
	}

	private void OnBattleInputEnableChanged(EInputAction action, bool enable)
	{
		if (!Registered || enable || !ObservedActions.Contains(action))
		{
			return;
		}
		PressedActions.Remove(action);
		PressStateMap.Remove(action);
		for (int num = ReleaseEvents.Count - 1; num >= 0; num--)
		{
			if (ReleaseEvents[num].Action == action)
			{
				ReleaseEvents.RemoveAt(num);
			}
		}
	}

	public static EInputAction? GetInputAction(EInputBehaviorInputAction inputType)
	{
		return inputType switch
		{
			EInputBehaviorInputAction.攻击 => (EInputAction?)EInputAction.攻击, 
			EInputBehaviorInputAction.技能1 => EInputAction.技能1, 
			EInputBehaviorInputAction.大招 => EInputAction.大招, 
			EInputBehaviorInputAction.幻象1 => EInputAction.幻象1, 
			EInputBehaviorInputAction.幻象2 => EInputAction.幻象2, 
			EInputBehaviorInputAction.闪避 => EInputAction.闪避, 
			EInputBehaviorInputAction.跳跃 => EInputAction.跳跃, 
			EInputBehaviorInputAction.锁定目标 => EInputAction.锁定目标, 
			EInputBehaviorInputAction.瞄准 => EInputAction.瞄准, 
			EInputBehaviorInputAction.下降 => EInputAction.下降, 
			_ => null, 
		};
	}

	private bool IsActionInputAvailable(EInputAction action)
	{
		BattleInputModel instance = BattleInputModel.Instance;
		if (instance != null && instance.GetInputEnable(action))
		{
			return !InputComponent.GetInputFilter().BlockAction(action);
		}
		return false;
	}

	public void Start()
	{
		if (Registered || ObservedActions.Count == 0)
		{
			return;
		}
		foreach (EInputAction observedAction in ObservedActions)
		{
			if (IsActionInputAvailable(observedAction) && InputController.Instance.IsKeyDown(observedAction))
			{
				PressStateMap[observedAction] = new IInputBehaviorPressState
				{
					StartTime = BeginTime,
					PressedInNotify = false,
					PressId = ++NextPressId
				};
			}
		}
		InputComponent.AddInputObserver(this);
		EventSystem.Instance.Add<EInputAction, bool>(EEventName.BattleInputEnableChanged, OnBattleInputEnableChanged);
		Registered = true;
	}

	public void Clear()
	{
		if (Registered)
		{
			InputComponent.RemoveInputObserver(this);
		}
		OnObserverCleared();
	}

	public void OnObserverCleared()
	{
		if (Registered)
		{
			EventSystem.Instance.Remove(EEventName.BattleInputEnableChanged, (Delegate)new Action<EInputAction, bool>(OnBattleInputEnableChanged));
			Registered = false;
		}
		PressedActions.Clear();
		ReleaseEvents.Clear();
		PressStateMap.Clear();
	}

	public IInputBehaviorInputFrame? ConsumeInputFrame()
	{
		foreach (EInputAction observedAction in ObservedActions)
		{
			if (PressStateMap.ContainsKey(observedAction) && (!InputController.Instance.IsKeyDown(observedAction) || !IsActionInputAvailable(observedAction)))
			{
				PressStateMap.Remove(observedAction);
			}
		}
		if (PressedActions.Count == 0 && ReleaseEvents.Count == 0 && PressStateMap.Count == 0)
		{
			return null;
		}
		double worldTimeSeconds = Time.Instance.WorldTimeSeconds;
		List<IInputBehaviorHoldState> list = new List<IInputBehaviorHoldState>();
		foreach (KeyValuePair<EInputAction, IInputBehaviorPressState> item in PressStateMap)
		{
			list.Add(new IInputBehaviorHoldState
			{
				Action = item.Key,
				HoldDuration = Math.Max(0.0, worldTimeSeconds - item.Value.StartTime),
				PressedInNotify = item.Value.PressedInNotify,
				PressId = item.Value.PressId
			});
		}
		IInputBehaviorInputFrame result = new IInputBehaviorInputFrame
		{
			PressedActions = new HashSet<EInputAction>(PressedActions),
			ReleaseEvents = new List<IInputBehaviorReleaseEvent>(ReleaseEvents),
			HoldStates = list
		};
		PressedActions.Clear();
		ReleaseEvents.Clear();
		return result;
	}

	public void OnInputPress(EInputAction action, float time)
	{
		if (ObservedActions.Contains(action))
		{
			PressedActions.Add(action);
			PressStateMap[action] = new IInputBehaviorPressState
			{
				StartTime = time,
				PressedInNotify = true,
				PressId = ++NextPressId
			};
		}
	}

	public void OnInputRelease(EInputAction action, float time)
	{
		if (ObservedActions.Contains(action))
		{
			double worldTimeSeconds = Time.Instance.WorldTimeSeconds;
			ReleaseEvents.Add(new IInputBehaviorReleaseEvent
			{
				Action = action,
				ElapsedSinceAnsBegin = Math.Max(0.0, worldTimeSeconds - BeginTime)
			});
			PressStateMap.Remove(action);
		}
	}
}
