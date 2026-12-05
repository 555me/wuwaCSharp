using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.CombatMessage;
using Google.Protobuf;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class CharacterLogicStateSyncComponent : EntityComponent
{
	private CharacterActorComponent? ActorComp;

	private CharacterUnifiedStateComponent? UnifiedStateComp;

	private LogicStateComponentPb? LogicStateComponentPb;

	private int[] LogicStates = Array.Empty<int>();

	private int[] LastLogicStates = Array.Empty<int>();

	private bool IsRole;

	public bool Inited;

	private bool ForcePush;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		UnifiedStateComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>();
		IsRole = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().IsRole();
		EventSystem.Instance.AddWithTarget<bool>(((EntityComponent)this).Entity, EEventName.CharSwitchControl, OnSwitchControl);
		if (IsRole)
		{
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoUp, OnRoleGoUp);
		}
		return true;
	}

	protected override void OnActivate()
	{
		CombatMessageController.Instance.RegisterAfterTick((EntityComponent)(object)this, ForceAfterTickInternal);
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		LogicStateComponentPb = ((!component.ComponentDataMap.TryGetValue("LogicStateComponentPb", out EntityComponentPb value)) ? null : ((value != null) ? value.LogicStateComponentPb : null));
		if (ActorComp.IsAutonomousProxy)
		{
			LogicStateInitRequest();
			Inited = true;
		}
		else if (LogicStateComponentPb != null)
		{
			InitWithPb(LogicStateComponentPb);
		}
		LogicStates = new int[4];
		LastLogicStates = new int[4];
		LogicStates[0] = (int)UnifiedStateComp.PositionState;
		LogicStates[1] = (int)UnifiedStateComp.MoveState;
		LogicStates[2] = (int)UnifiedStateComp.DirectionState;
		LogicStates[3] = (int)UnifiedStateComp.PositionSubState;
		for (int i = 0; i < LogicStates.Length; i++)
		{
			LastLogicStates[i] = LogicStates[i];
		}
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<bool>(((EntityComponent)this).Entity, EEventName.CharSwitchControl, OnSwitchControl);
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoUp, OnRoleGoUp))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoUp, OnRoleGoUp);
		}
		CombatMessageController.Instance.UnregisterAfterTick((EntityComponent)(object)this);
		return true;
	}

	private void LogicStateInitRequest()
	{
		LogicStateInitPush val = LogicStateInitPush.Create();
		if (IsRole)
		{
			val.ClientEntityId = MathUtils.Instance.NumberToLong(GetClientEntityId());
		}
		val.InitData = LogicStateComponentPb.Create();
		val.InitData.PositionState = (int)UnifiedStateComp.PositionState;
		val.InitData.MoveState = (int)UnifiedStateComp.MoveState;
		val.InitData.DirectionState = (int)UnifiedStateComp.DirectionState;
		val.InitData.PositionSubState = (int)UnifiedStateComp.PositionSubState;
		CombatNet.Instance.Send((EPushMessageId)16642, ((EntityComponent)this).Entity, (IMessage)(object)val);
	}

	private void InitWithPb(LogicStateComponentPb data)
	{
		SetLogicState(ELogicStateType.CharPositionState, data.PositionState);
		SetLogicState(ELogicStateType.CharMoveState, data.MoveState);
		SetLogicState(ELogicStateType.CharDirectionState, data.DirectionState);
		SetLogicState(ELogicStateType.CharPositionSubState, data.PositionSubState);
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		(string, object) reference = ("states", new int[4] { data.PositionState, data.MoveState, data.DirectionState, data.PositionSubState });
		instance.Info(CombatLog.EDebugModule.LogicState, entity, "初始化逻辑状态", new ReadOnlySpan<(string, object)>(in reference));
		Inited = true;
	}

	private void SetLogicState(ELogicStateType stateType, int value)
	{
		switch (stateType)
		{
		case ELogicStateType.CharPositionState:
			UnifiedStateComp.SetPositionStateHandle((ECharPositionState)value);
			break;
		case ELogicStateType.CharMoveState:
			UnifiedStateComp.SetMoveStateHandle((ECharMoveState)value);
			break;
		case ELogicStateType.CharDirectionState:
			UnifiedStateComp.SetDirectionStateHandle((ECharDirectionState)value);
			break;
		case ELogicStateType.CharPositionSubState:
			UnifiedStateComp.SetPositionSubStateHandle((ECharPositionSubState)value);
			break;
		}
	}

	public void OnSwitchControl(bool control)
	{
		if (control && !Inited)
		{
			LogicStateInitRequest();
			Inited = true;
		}
	}

	private void OnRoleGoUp()
	{
		ForcePush = true;
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void LogicStateInitNotify(Entity? entity, LogicStateInitNotify data, CombatCommon? combatCommon = null)
	{
		((entity != null) ? entity.GetComponent<CharacterLogicStateSyncComponent>() : null)?.InitWithPb(data.InitData);
	}

	private void ForceAfterTickInternal(float deltaTime)
	{
		if (!ActorComp.IsMoveAutonomousProxy)
		{
			return;
		}
		CharacterUnifiedStateComponent unifiedStateComp = UnifiedStateComp;
		if (unifiedStateComp == null)
		{
			return;
		}
		bool flag = false;
		LogicStates[0] = (int)unifiedStateComp.PositionState;
		LogicStates[1] = (int)unifiedStateComp.MoveState;
		LogicStates[2] = (int)unifiedStateComp.DirectionState;
		LogicStates[3] = (int)unifiedStateComp.PositionSubState;
		for (int i = 0; i < LogicStates.Length; i++)
		{
			if (LogicStates[i] != LastLogicStates[i])
			{
				flag = true;
				break;
			}
		}
		if (flag || ForcePush)
		{
			ForcePush = false;
			SwitchLogicStatePush val = SwitchLogicStatePush.Create();
			val.States = LogicStateComponentPb.Create();
			if (IsRole)
			{
				val.ClientEntityId = MathUtils.Instance.NumberToLong(GetClientEntityId());
			}
			int[] lastLogicStates = LastLogicStates;
			int num = (val.States.PositionState = (int)unifiedStateComp.PositionState);
			lastLogicStates[0] = num;
			int[] lastLogicStates2 = LastLogicStates;
			num = (val.States.MoveState = (int)unifiedStateComp.MoveState);
			lastLogicStates2[1] = num;
			int[] lastLogicStates3 = LastLogicStates;
			num = (val.States.DirectionState = (int)unifiedStateComp.DirectionState);
			lastLogicStates3[2] = num;
			int[] lastLogicStates4 = LastLogicStates;
			num = (val.States.PositionSubState = (int)unifiedStateComp.PositionSubState);
			lastLogicStates4[3] = num;
			CombatNet.Instance.Send((EPushMessageId)18461, ((EntityComponent)this).Entity, (IMessage)(object)val);
		}
	}

	private long GetClientEntityId()
	{
		int valueOrDefault = (ActorComp?.CreatureData?.GetPlayerId()).GetValueOrDefault();
		return (SceneTeamModel.Instance.GetTeamPlayerData(valueOrDefault)?.GetCurrentGroup()?.GetCurrentRole()?.CreatureDataId).GetValueOrDefault();
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void SwitchLogicStateNotify(Entity? entity, SwitchLogicStateNotify data, CombatCommon? combatCommon = null)
	{
		CharacterActorComponent obj = ((entity != null) ? entity.GetComponent<CharacterActorComponent>() : null);
		if (obj == null || !obj.IsMoveAutonomousProxy)
		{
			CharacterLogicStateSyncComponent characterLogicStateSyncComponent = ((entity != null) ? entity.GetComponent<CharacterLogicStateSyncComponent>() : null);
			if (characterLogicStateSyncComponent != null && data.States != null)
			{
				TransferNotifyState(characterLogicStateSyncComponent, 0, data.States.PositionState);
				TransferNotifyState(characterLogicStateSyncComponent, 1, data.States.MoveState);
				TransferNotifyState(characterLogicStateSyncComponent, 2, data.States.DirectionState);
				TransferNotifyState(characterLogicStateSyncComponent, 3, data.States.PositionSubState);
			}
		}
	}

	private static void TransferNotifyState(CharacterLogicStateSyncComponent logicStateSyncComp, int stateType, int state)
	{
		if (state != 0)
		{
			logicStateSyncComp.SetLogicState((ELogicStateType)stateType, (state != 127) ? state : 0);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterLogicStateSyncComponent characterLogicStateSyncComponent = (CharacterLogicStateSyncComponent)(object)componentTemplate;
		if (characterLogicStateSyncComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterLogicStateSyncComponent.UnifiedStateComp == null)
		{
			UnifiedStateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComp), "UnifiedStateComp"))
		{
			return false;
		}
		if (characterLogicStateSyncComponent.LogicStateComponentPb == null)
		{
			LogicStateComponentPb = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LogicStateComponentPb), "LogicStateComponentPb"))
		{
			return false;
		}
		if (characterLogicStateSyncComponent.LogicStates == null)
		{
			LogicStates = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LogicStates), "LogicStates"))
		{
			return false;
		}
		if (characterLogicStateSyncComponent.LastLogicStates == null)
		{
			LastLogicStates = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastLogicStates), "LastLogicStates"))
		{
			return false;
		}
		IsRole = characterLogicStateSyncComponent.IsRole;
		Inited = characterLogicStateSyncComponent.Inited;
		ForcePush = characterLogicStateSyncComponent.ForcePush;
		return true;
	}
}
