using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.LevelGamePlay.RollBlock.States;
using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RollBlock;

public class RbBlockComponent : RbBaseComponent
{
	private SceneItemActorComponent? ActorComp;

	private CreatureDataComponent? CreatureDataComp;

	public int SizeX = 1;

	public int SizeY = 1;

	public int SizeZ = 1;

	private RbBaseMoveState? CurMoveState;

	private RbRollState? RollState;

	private RbIdleState? IdleState;

	private RbJumpState? JumpState;

	private bool FirstTick;

	public List<RbGridDirection> AvailableInputDirs;

	private int DisableHandle = -1;

	public bool IsVisionBlock;

	private readonly Stack<RbBlockPbState> CacheStateInfo = new Stack<RbBlockPbState>();

	public FTransformDouble Transform
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ActorComp.ActorTransform;
		}
	}

	public long CreatureDataId => CreatureDataComp.GetCreatureDataId();

	public ERollBlockMoveState CurState => CurMoveState?.StateName ?? ERollBlockMoveState.Idle;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[RbBlockComponent] OnStart ActorComp is undefined", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (CreatureDataComp == null)
		{
			return false;
		}
		InitMoveState();
		RbBlockComponentPb rbBlockInfo = CreatureDataComp.RbBlockInfo;
		if (rbBlockInfo == null)
		{
			return false;
		}
		SizeX = rbBlockInfo.SizeX;
		SizeY = rbBlockInfo.SizeY;
		SizeZ = rbBlockInfo.SizeZ;
		IsVisionBlock = rbBlockInfo.VisionBlockType != null;
		if (!IsVisionBlock && rbBlockInfo.DefaultBlockType != null)
		{
			IsMainController = rbBlockInfo.DefaultBlockType.IsMainControl;
		}
		if (IncId.HasValue)
		{
			ChangeMoveState(rbBlockInfo.State, force: true);
			if (CacheStateInfo.Size > 0)
			{
				RbBaseMoveState? curMoveState = CurMoveState;
				if (curMoveState != null && curMoveState.IsFinished())
				{
					ChangeMoveState(CacheStateInfo.Pop(), force: true);
				}
			}
		}
		else
		{
			CacheNewMoveState(rbBlockInfo.State);
		}
		SceneItemActorComponent component = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("SizeX", SizeX);
		buffer[1] = ("SizeY", SizeY);
		buffer[2] = ("location", component?.ActorLocation);
		instance.Info((ELogModule)304, (ELogAuthor)32, "[RbBlockComponent] OnStart", (ReadOnlySpan<(string, object)>)buffer);
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		object obj;
		if (creatureDataComp == null)
		{
			obj = null;
		}
		else
		{
			RbBlockComponentPb? rbBlockInfo2 = creatureDataComp.RbBlockInfo;
			obj = ((rbBlockInfo2 != null) ? rbBlockInfo2.OccupiedCellPositions : null);
		}
		RepeatedField<RbGridPosition> val = (RepeatedField<RbGridPosition>)obj;
		if (val != null)
		{
			foreach (RbGridPosition item in val)
			{
				OccupiedCellIndex.Add(new JigsawIndex(item.X, item.Y));
			}
		}
		return true;
	}

	public override void RegisterToGameplay(int incId)
	{
		base.RegisterToGameplay(incId);
		if (IsVisionBlock)
		{
			RollBlockController.Instance.RegisterVisionRollBlockToGameplay(IncId.Value);
		}
		RollBlockController.Instance.RegisterRollBlockToGameplay(this, IncId.Value);
		if (CacheStateInfo.Size > 0 && IncId.HasValue)
		{
			RbBaseMoveState? curMoveState = CurMoveState;
			if (curMoveState != null && curMoveState.IsFinished())
			{
				ChangeMoveState(CacheStateInfo.Pop(), force: true);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		if (FirstTick)
		{
			FirstTick = false;
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("State", CurMoveState?.StateName);
		buffer[1] = ("IsFinished", CurMoveState?.IsFinished());
		buffer[2] = ("CacheStateInfo.Size", CacheStateInfo.Size);
		instance.Info((ELogModule)304, (ELogAuthor)32, "[OnTick] CurMoveState", (ReadOnlySpan<(string, object)>)buffer);
		if (CurMoveState != null)
		{
			RbBaseMoveState? curMoveState = CurMoveState;
			if (curMoveState == null || !curMoveState.IsFinished())
			{
				goto IL_0184;
			}
		}
		if (CacheStateInfo.Size > 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("CacheStateInfo.Size", CacheStateInfo.Size);
			buffer2[1] = ("State", CacheStateInfo.Peek());
			instance2.Info((ELogModule)304, (ELogAuthor)32, "[OnTick] CurMoveState is finished, pop state", (ReadOnlySpan<(string, object)>)buffer2);
			ChangeMoveState(CacheStateInfo.Pop(), force: true);
		}
		goto IL_0184;
		IL_0184:
		RbBaseMoveState? curMoveState2 = CurMoveState;
		if (curMoveState2 != null && curMoveState2.NeedUpdate)
		{
			CurMoveState?.Update(delta);
		}
		RbBaseMoveState? curMoveState3 = CurMoveState;
		if ((curMoveState3 == null || !curMoveState3.NeedUpdate) && CacheStateInfo.Size == 0 && DisableHandle == -1)
		{
			DisableHandle = ((EntityComponent)this).Disable("[RollBlock] CurMoveState no need update");
		}
	}

	protected override bool OnEnd()
	{
		if (IsVisionBlock)
		{
			RollBlockController.Instance.UnRegisterVisionRollBlockToGameplay(IncId.Value);
		}
		return true;
	}

	private void InitMoveState()
	{
		IdleState = new RbIdleState(this);
		RollState = new RbRollState(this);
		JumpState = new RbJumpState(this);
	}

	public Vector CalculateRotationCenter(float halfHeight, Vector inputVector)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble actorTransform = ActorComp.ActorTransform;
		Vector val = Vector.Create();
		Vector val2 = Vector.Create();
		FVectorDouble location = actorTransform.GetLocation();
		val2.FromUeVector(ref location);
		FQuat rotation = actorTransform.GetRotation();
		Vector val3 = Vector.Create((IVector)(object)rotation.GetAxisZ());
		rotation = actorTransform.GetRotation();
		Vector val4 = Vector.Create((IVector)(object)rotation.GetAxisX());
		rotation = actorTransform.GetRotation();
		Vector val5 = Vector.Create((IVector)(object)rotation.GetAxisY());
		bool flag = Math.Abs(Vector.DotProduct(val3, Vector.UpVectorProxy)) > 0.8999999761581421;
		double value = Vector.DotProduct(val4, inputVector);
		double value2 = Vector.DotProduct(val5, inputVector);
		double value3 = Vector.DotProduct(val3, inputVector);
		bool flag2 = Math.Abs(value) > 0.8999999761581421;
		bool flag3 = Math.Abs(value3) > 0.8999999761581421;
		if (flag)
		{
			val2.SubtractionEqual(Vector.Create(0.0, 0.0, (double)(halfHeight * (float)SizeZ)));
			int num = (flag2 ? Math.Sign(value) : Math.Sign(value2));
			Vector val6 = (flag2 ? val4 : val5);
			val2.AdditionEqual(val6.MultiplyEqual((double)(halfHeight * (float)(flag2 ? SizeX : SizeY) * (float)num)));
		}
		else
		{
			bool flag4 = Math.Abs(Vector.DotProduct(val4, OriginRight)) > 0.8999999761581421;
			val2.SubtractionEqual(Vector.Create(0.0, 0.0, (double)(halfHeight * (float)(flag4 ? SizeX : SizeY))));
			if (flag3)
			{
				int num2 = Math.Sign(value3);
				val2.AdditionEqual(val3.MultiplyEqual((double)(halfHeight * (float)SizeZ * (float)num2)));
			}
			else
			{
				Vector.CrossProduct(val3, inputVector, val);
				val2.AdditionEqual(inputVector.MultiplyEqual((double)(halfHeight * (float)(flag4 ? SizeY : SizeX))));
			}
		}
		return val2;
	}

	public void UpdateAvailableMovement()
	{
	}

	public Vector? PbDirToVector(RbGridDirection pbDir)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[PbDirToVector] ActorComp is undefined", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		Vector val = Vector.Create();
		switch ((int)pbDir)
		{
		case 0:
			val.DeepCopy(OriginForward);
			break;
		case 1:
			val.DeepCopy(OriginForward);
			val.MultiplyEqual(-1.0);
			break;
		case 3:
			val.DeepCopy(OriginRight);
			val.MultiplyEqual(-1.0);
			break;
		case 2:
			val.DeepCopy(OriginRight);
			break;
		default:
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[PbDirToVector] 未知的方向", new ReadOnlySpan<(string, object)>(("Dir", (object)pbDir)));
			return null;
		}
		return val;
	}

	public void ChangeMoveState(RbBlockPbState newState, bool force = false)
	{
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		if (RollState == null || IdleState == null)
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[ChangeMoveState] MoveStates are undefined", default(ReadOnlySpan<(string, object)>));
			if (!((EntityComponent)this).Entity.IsStart)
			{
				CacheNewMoveState(newState);
			}
			return;
		}
		if (!force && !RollBlockController.Instance.IsCurrentIncId(IncId.Value))
		{
			RbBaseMoveState? curMoveState = CurMoveState;
			if (curMoveState == null || !curMoveState.IsFinished())
			{
				CacheNewMoveState(newState);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("IncId", IncId);
				buffer[1] = ("Active", ((EntityComponent)this).Active);
				buffer[2] = ("CacheStateInfo.Size", CacheStateInfo.Size);
				instance.Info((ELogModule)304, (ELogAuthor)32, "[ChangeMoveState] 当前IncId不是当前IncId，不改变状态, 缓存起来", (ReadOnlySpan<(string, object)>)buffer);
				if (DisableHandle != -1)
				{
					((EntityComponent)this).Enable((int?)DisableHandle, "[RollBlock] CurMoveState need update");
					DisableHandle = -1;
				}
				return;
			}
		}
		Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[ChangeMoveState]", new ReadOnlySpan<(string, object)>(("State", (object)newState)));
		if (newState.IdleState != null)
		{
			SetCurMoveState(IdleState, OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement>.op_Implicit(newState.IdleState));
		}
		else if (newState.MovingState != null)
		{
			RbBlockMovementPbAction action = newState.MovingState.Action;
			if (((action != null) ? action.Roll : null) != null)
			{
				SetCurMoveState(RollState, OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement>.op_Implicit(newState.MovingState.Action.Roll));
				return;
			}
			RbBlockMovementPbAction action2 = newState.MovingState.Action;
			if (((action2 != null) ? action2.Jump : null) != null)
			{
				SetCurMoveState(JumpState, OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement>.op_Implicit(newState.MovingState.Action.Jump));
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[ChangeMoveState] 未知的状态", new ReadOnlySpan<(string, object)>(("State", (object)newState)));
		}
	}

	private void SetCurMoveState(RbBaseMoveState? value, OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement> info)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (value == null || CurMoveState == value)
		{
			return;
		}
		CurMoveState?.Exit();
		CurMoveState = value;
		CurMoveState?.Enter(info);
		RbBaseMoveState? curMoveState = CurMoveState;
		if (curMoveState != null && curMoveState.NeedUpdate && DisableHandle != -1)
		{
			((EntityComponent)this).Enable((int?)DisableHandle, "[RollBlock] CurMoveState need update");
			DisableHandle = -1;
			FirstTick = true;
			return;
		}
		RbBaseMoveState? curMoveState2 = CurMoveState;
		if ((curMoveState2 == null || !curMoveState2.NeedUpdate) && DisableHandle == -1 && CacheStateInfo.Size == 0)
		{
			DisableHandle = ((EntityComponent)this).Disable("[RollBlock] CurMoveState no need update");
		}
	}

	private void CacheNewMoveState(RbBlockPbState info)
	{
		if (!IncId.HasValue || !RollBlockController.Instance.IsCurrentIncId(IncId.Value))
		{
			if (info.IdleState != null)
			{
				CacheStateInfo.Clear();
			}
			Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[CacheNewMoveState] RemoveCacheStateInfo", default(ReadOnlySpan<(string, object)>));
		}
		CacheStateInfo.Push(info);
	}

	public void SetActorTransform(FTransformDouble transform)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		SceneItemActorComponent actorComp = ActorComp;
		if (actorComp == null)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[SetActorLocationAndRotation] ActorComp is undefined", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			actorComp.SetActorTransform(transform, "RollBlockController");
		}
	}

	public AActor? GetActor()
	{
		return ActorComp?.Owner;
	}

	public override bool IsMoving()
	{
		if (IsVisionBlock)
		{
			return false;
		}
		return CurState != ERollBlockMoveState.Idle;
	}

	public void SetActorLocationAndRotation(Vector location, Rotator rotation)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		SceneItemActorComponent actorComp = ActorComp;
		if (actorComp == null)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[SetActorLocation] ActorComp is undefined", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			actorComp.SetActorLocationAndRotation(location.ToUeVector(false), rotation.ToUeRotator(), "RollBlockController");
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		RbBlockComponent rbBlockComponent = (RbBlockComponent)(object)componentTemplate;
		if (rbBlockComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (rbBlockComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		SizeX = rbBlockComponent.SizeX;
		SizeY = rbBlockComponent.SizeY;
		SizeZ = rbBlockComponent.SizeZ;
		if (rbBlockComponent.CurMoveState == null)
		{
			CurMoveState = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurMoveState), "CurMoveState"))
		{
			return false;
		}
		if (rbBlockComponent.RollState == null)
		{
			RollState = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RollState), "RollState"))
		{
			return false;
		}
		if (rbBlockComponent.IdleState == null)
		{
			IdleState = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)IdleState), "IdleState"))
		{
			return false;
		}
		if (rbBlockComponent.JumpState == null)
		{
			JumpState = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)JumpState), "JumpState"))
		{
			return false;
		}
		FirstTick = rbBlockComponent.FirstTick;
		if (rbBlockComponent.AvailableInputDirs == null)
		{
			AvailableInputDirs = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AvailableInputDirs), "AvailableInputDirs"))
		{
			return false;
		}
		DisableHandle = rbBlockComponent.DisableHandle;
		IsVisionBlock = rbBlockComponent.IsVisionBlock;
		if (rbBlockComponent.CacheStateInfo != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheStateInfo), "CacheStateInfo"))
		{
			return false;
		}
		return true;
	}
}
