using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using UnrealEngine;

public class FollowShooterInputLayer : InputLayer
{
	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<int, CSharpScript.Game.Input.EInputAction> BlockInputTagToActionMap = new Dictionary<int, CSharpScript.Game.Input.EInputAction>
	{
		[GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"]] = CSharpScript.Game.Input.EInputAction.攻击,
		[GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"]] = CSharpScript.Game.Input.EInputAction.技能1,
		[GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止大招"]] = CSharpScript.Game.Input.EInputAction.大招,
		[GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象1"]] = CSharpScript.Game.Input.EInputAction.幻象1,
		[GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象2"]] = CSharpScript.Game.Input.EInputAction.幻象2
	};

	private FollowShooterComponent? FollowShooterComp;

	private BP_InputBase_C? BpInputComp;

	private readonly HashSet<(CSharpScript.Game.Input.EInputAction, EInputState)> InputActions = new HashSet<(CSharpScript.Game.Input.EInputAction, EInputState)>();

	private readonly List<ITagTask> BlockInputTagListeners = new List<ITagTask>();

	private readonly HashSet<CSharpScript.Game.Input.EInputAction> BlockInputActions = new HashSet<CSharpScript.Game.Input.EInputAction>();

	public void Start(FollowShooterComponent followShooterComp)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		FollowShooterComp = followShooterComp;
		Entity entity = ((EntityComponent)followShooterComp).Entity;
		TsBaseCharacter actor = entity.GetComponent<CharacterActorComponent>()?.Actor;
		if ((UnrealScriptStructProxy)(object)actor?.InputComponentClass != (UnrealScriptStructProxy)null)
		{
			ResourceSystem.Instance.LoadAsync<UClass>(((object)((FSoftObjectPath)actor.InputComponentClass).AssetPathName/*cast due to constrained. prefix*/).ToString(), (Action<UClass, string>)((UClass? inputComponentClass, string _) =>
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				BpInputComp = ((AActor)actor).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(inputComponentClass), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as BP_InputBase_C;
				BpInputComp.OwnerActor = (ABaseCharacter?)(object)actor;
			}), 100, "js_undefined");
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return;
		}
		foreach (KeyValuePair<int, CSharpScript.Game.Input.EInputAction> item in BlockInputTagToActionMap)
		{
			if (component.HasTag(item.Key))
			{
				BlockInputActions.Add(item.Value);
			}
			ITagTask tagTask = component.ListenForTagAddOrRemove(item.Key, OnBlockInputTagChanged);
			if (tagTask != null)
			{
				BlockInputTagListeners.Add(tagTask);
			}
		}
	}

	private void OnBlockInputTagChanged(int tagId, bool tagExists)
	{
		if (BlockInputTagToActionMap.TryGetValue(tagId, out var value))
		{
			if (tagExists)
			{
				BlockInputActions.Add(value);
			}
			else
			{
				BlockInputActions.Remove(value);
			}
		}
	}

	public void ClearInputActions()
	{
		InputActions.Clear();
	}

	public void RegisterInputAction((AkiClient.Game.Aki.Character.Input.Enum.EInputAction, EInputState) action)
	{
		HashSet<(CSharpScript.Game.Input.EInputAction, EInputState)> inputActions = InputActions;
		(AkiClient.Game.Aki.Character.Input.Enum.EInputAction, EInputState) tuple = action;
		inputActions.Add((tuple.Item1, tuple.Item2));
	}

	public override void Clear()
	{
		FollowShooterComp = null;
		BpInputComp = null;
		InputActions.Clear();
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.FollowShooter;
	}

	public override BP_InputBase_C? GetBpInputComp()
	{
		if (BpInputComp != null)
		{
			FollowShooterComponent? followShooterComp = FollowShooterComp;
			if (followShooterComp != null && ((EntityComponent)followShooterComp).Active)
			{
				return BpInputComp;
			}
		}
		return null;
	}

	public override BP_InputBase_C? GetBpInputComp(CSharpScript.Game.Input.EInputAction action, EInputState state)
	{
		if (!IsNeedInput(action, state))
		{
			return null;
		}
		return BpInputComp;
	}

	public override SInputCommand? HandlePress(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (!IsNeedInput(action, EInputState.Press))
		{
			return null;
		}
		SInputCommand command = null;
		switch (action)
		{
		case 4:
			command = BpInputComp.攻击按下(time);
			break;
		case 6:
			command = BpInputComp.技能1按下(time);
			break;
		case 7:
			command = BpInputComp.幻象1按下(time);
			break;
		case 9:
			command = BpInputComp.幻象2按下(time);
			break;
		case 8:
			command = BpInputComp.大招按下(time);
			break;
		}
		FollowShooterComp.ExecuteCommand(command);
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleHold(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (!IsNeedInput(action, EInputState.Hold))
		{
			return null;
		}
		SInputCommand command = null;
		switch (action)
		{
		case 4:
			command = BpInputComp.攻击长按(time);
			break;
		case 6:
			command = BpInputComp.技能1长按(time);
			break;
		case 7:
			command = BpInputComp.幻象1长按(time);
			break;
		case 9:
			command = BpInputComp.幻象2长按(time);
			break;
		case 8:
			command = BpInputComp.大招长按(time);
			break;
		}
		FollowShooterComp.ExecuteCommand(command);
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleRelease(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (!IsNeedInput(action, EInputState.Release))
		{
			return null;
		}
		SInputCommand command = null;
		switch (action)
		{
		case 4:
			command = BpInputComp.攻击抬起(time);
			break;
		case 6:
			command = BpInputComp.技能1抬起(time);
			break;
		case 7:
			command = BpInputComp.幻象1抬起(time);
			break;
		case 9:
			command = BpInputComp.幻象2抬起(time);
			break;
		case 8:
			command = BpInputComp.大招抬起(time);
			break;
		}
		FollowShooterComp.ExecuteCommand(command);
		return InputLayer.GetSwallowCommand();
	}

	private bool IsNeedInput(CSharpScript.Game.Input.EInputAction actionType, EInputState stateType)
	{
		if (BpInputComp == null)
		{
			return false;
		}
		FollowShooterComponent? followShooterComp = FollowShooterComp;
		if (followShooterComp == null || !((EntityComponent)followShooterComp).Active)
		{
			return false;
		}
		if (BlockInputActions.Contains(actionType))
		{
			return false;
		}
		foreach (var (eInputAction, eInputState) in InputActions)
		{
			if (eInputAction == actionType && eInputState == stateType)
			{
				return true;
			}
		}
		return false;
	}
}
