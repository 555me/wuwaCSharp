using System;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class PawnTurnActionController
{
	private const int TURN_ANGLE_MAX = 60;

	private readonly Entity? Entity;

	private bool? HasInteractTurned;

	private readonly Vector DefaultDirect = Vector.Create();

	private readonly BaseActorComponent? ActorComp;

	private BaseMoveComponent? MoveComp;

	public bool NeedTurn;

	public bool WaitTurnEnd;

	public Vector PlayerOffset = Vector.Create();

	protected bool IsPlayerInputLocked;

	public Action? OnTurnEndHandle;

	public Action? OnTurnToDefaultForwardEndHandle;

	public Action? OnTurnToInteractTargetEndHandle;

	public PawnTurnActionController(Entity entity)
	{
		Entity = entity;
		MoveComp = entity.GetComponent<BaseMoveComponent>();
		ActorComp = entity.GetComponent<BaseActorComponent>();
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp != null && ((EntityComponent)moveComp).Valid)
		{
			DefaultDirect.DeepCopy(ActorComp.ActorForwardProxy);
		}
	}

	public void AddEvents()
	{
		if (!EventSystem.Instance.HasWithTarget(Entity, EEventName.CharTurnBegin, OnCharTurnBegin))
		{
			EventSystem.Instance.AddWithTarget(Entity, EEventName.CharTurnBegin, OnCharTurnBegin);
			EventSystem.Instance.AddWithTarget(Entity, EEventName.CharTurnEnd, OnCharTurnEnd);
		}
	}

	public void RemoveEvents()
	{
		if (EventSystem.Instance.HasWithTarget(Entity, EEventName.CharTurnBegin, OnCharTurnBegin))
		{
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharTurnBegin, OnCharTurnBegin);
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharTurnEnd, OnCharTurnEnd);
		}
	}

	private void OnCharTurnBegin()
	{
	}

	private void OnCharTurnEnd()
	{
		RemoveEvents();
		if (OnTurnEndHandle != null)
		{
			OnTurnEndHandle();
		}
	}

	public void TurnToInteractTarget()
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		if (!NeedTurn)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataID", ActorComp?.CreatureData.GetPbDataId());
			instance.Warn((ELogModule)189, (ELogAuthor)51, "[PawnTurnActionController.TurnToInteractTarget][交互转身] NeedTurn为False", new ReadOnlySpan<(string, object)>(in reference));
			if (OnTurnToInteractTargetEndHandle != null)
			{
				OnTurnToInteractTargetEndHandle();
			}
			return;
		}
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp == null || !((EntityComponent)moveComp).Valid)
		{
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("PbDataID", ActorComp?.CreatureData.GetPbDataId());
			instance2.Warn((ELogModule)189, (ELogAuthor)51, "[PawnTurnActionController.TurnToInteractTarget][交互转身] MoveComp不合法", new ReadOnlySpan<(string, object)>(in reference2));
			if (OnTurnToInteractTargetEndHandle != null)
			{
				OnTurnToInteractTargetEndHandle();
			}
			return;
		}
		if (MoveComp.CharacterMovement.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1) && (MoveComp.CharacterMovement.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6) || MoveComp.CharacterMovement.CustomMovementMode != 11))
		{
			if (OnTurnToInteractTargetEndHandle != null)
			{
				OnTurnToInteractTargetEndHandle();
			}
			return;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
		Entity entity = ((EntityComponent)MoveComp).Entity;
		CommonNpcPerformComponent component = entity.GetComponent<CommonNpcPerformComponent>();
		CharacterActorComponent component2 = entity.GetComponent<CharacterActorComponent>();
		if (component2 == null)
		{
			return;
		}
		Vector val = Vector.Create((IVector)(object)characterActorComponent.ActorLocationProxy);
		val.AdditionEqual(PlayerOffset);
		Vector inputFacingProxy = component2.InputFacingProxy;
		Vector val2 = val.SubtractionEqual(component2.ActorLocationProxy);
		val2.Z = 0.0;
		val2.Normalize(9.99999993922529E-09);
		val2.ToOrientationRotator((IRotator)(object)MathUtils.Instance.CommonTempRotator);
		double angleByVectorDot = MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(inputFacingProxy), Vector.op_Implicit(val2));
		if (angleByVectorDot < 60.0)
		{
			component?.SightTarget(OneOf<BaseActorComponent, Vector, AActor>.op_Implicit((BaseActorComponent)characterActorComponent), EStareActionType.TurnToPlayer);
			if (OnTurnToInteractTargetEndHandle != null)
			{
				OnTurnToInteractTargetEndHandle();
			}
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("PbDataID", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("Angle", angleByVectorDot);
			buffer[2] = ("TurnAngleMax", 60);
			buffer[3] = ("CurRot", component2.ActorRotationProxy);
			buffer[4] = ("CurInputRot", component2.InputRotatorProxy);
			buffer[5] = ("TarRot", MathUtils.Instance.CommonTempRotator);
			instance3.Info((ELogModule)189, (ELogAuthor)51, "[PawnTurnActionController.TurnToInteractTarget][交互转身] 夹角小于阈值，转头不转身", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (WaitTurnEnd)
		{
			SetPlayerLock(value: true);
		}
		else if (OnTurnToInteractTargetEndHandle != null)
		{
			OnTurnToInteractTargetEndHandle();
		}
		Vector val3 = Vector.Create((IVector)(object)characterActorComponent.ActorLocationProxy);
		val3.AdditionEqual(PlayerOffset);
		Entity.GetComponent<BasePerformComponent>().PerformTurn(EPerformMode.Action, new TurnParam
		{
			TargetLocation = val3
		});
		OnTurnEndHandle = TurnToInteractTargetEnd;
		AddEvents();
		Log instance4 = Log.Instance;
		(string, object) reference3 = ("PbDataID", ActorComp?.CreatureData.GetPbDataId());
		instance4.Info((ELogModule)189, (ELogAuthor)51, "[PawnTurnActionController.TurnToInteractTarget][交互转身] 添加转身监听事件", new ReadOnlySpan<(string, object)>(in reference3));
		HasInteractTurned = true;
	}

	private void TurnToInteractTargetEnd()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp == null || !((EntityComponent)moveComp).Valid)
		{
			if (OnTurnToInteractTargetEndHandle != null)
			{
				OnTurnToInteractTargetEndHandle();
			}
			return;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
		((EntityComponent)MoveComp).Entity.GetComponent<CommonNpcPerformComponent>()?.SightTarget(OneOf<BaseActorComponent, Vector, AActor>.op_Implicit((BaseActorComponent)characterActorComponent), EStareActionType.TurnToPlayer);
		if (WaitTurnEnd)
		{
			SetPlayerLock(value: false);
			if (OnTurnToInteractTargetEndHandle != null)
			{
				OnTurnToInteractTargetEndHandle();
			}
		}
	}

	private void SetPlayerLock(bool value)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		Entity val = (Entity)obj;
		if (val != null)
		{
			CharacterInputComponent component = val.GetComponent<CharacterInputComponent>();
			if (value)
			{
				val.GetComponent<CharacterActorComponent>().SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(Vector.ZeroVectorProxy));
				component.ClearMoveVectorCache();
				component.SetActive(value: false);
			}
			else
			{
				component.SetActive(value: true);
			}
			IsPlayerInputLocked = value;
		}
	}

	public void TurnToDefaultForward()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp == null || !((EntityComponent)moveComp).Valid)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataID", ActorComp?.CreatureData.GetPbDataId());
			instance.Warn((ELogModule)189, (ELogAuthor)51, "[PawnTurnActionController.TurnToDefaultForward][结束交互转身] MoveComp不合法", new ReadOnlySpan<(string, object)>(in reference));
			if (OnTurnToDefaultForwardEndHandle != null)
			{
				OnTurnToDefaultForwardEndHandle();
			}
			return;
		}
		Entity entity = ((EntityComponent)MoveComp).Entity;
		entity.GetComponent<CommonNpcPerformComponent>()?.SightTarget(null, EStareActionType.TurnToPlayer);
		if (!NeedTurn || HasInteractTurned != true)
		{
			if (OnTurnToDefaultForwardEndHandle != null)
			{
				OnTurnToDefaultForwardEndHandle();
			}
			return;
		}
		if (MoveComp.CharacterMovement.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1) && (MoveComp.CharacterMovement.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6) || MoveComp.CharacterMovement.CustomMovementMode != 11))
		{
			if (OnTurnToDefaultForwardEndHandle != null)
			{
				OnTurnToDefaultForwardEndHandle();
			}
			return;
		}
		if (entity.GetComponent<CharacterActorComponent>() != null)
		{
			Entity.GetComponent<BasePerformComponent>().PerformTurn(EPerformMode.Action, new TurnParam
			{
				Direction = DefaultDirect
			});
			OnTurnEndHandle = TurnToDefaultForwardEnd;
			AddEvents();
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("PbDataID", ActorComp?.CreatureData.GetPbDataId());
			instance2.Info((ELogModule)189, (ELogAuthor)51, "[PawnTurnActionController.TurnToDefaultForward][结束交互转身] 添加转身监听事件", new ReadOnlySpan<(string, object)>(in reference2));
		}
		HasInteractTurned = false;
	}

	private void TurnToDefaultForwardEnd()
	{
		if (OnTurnToDefaultForwardEndHandle != null)
		{
			OnTurnToDefaultForwardEndHandle();
		}
	}

	public void UpdateDefaultDirect(Vector newDirect)
	{
		DefaultDirect.DeepCopy(newDirect);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("PbDataID", ActorComp?.CreatureData.GetPbDataId());
		buffer[1] = ("NewDirect", newDirect);
		instance.Info((ELogModule)189, (ELogAuthor)51, "[PawnTurnActionController.UpdateDefaultDirect]更新默认朝向", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void Dispose()
	{
		RemoveEvents();
		MoveComp = null;
		if (IsPlayerInputLocked)
		{
			SetPlayerLock(value: false);
		}
	}
}
