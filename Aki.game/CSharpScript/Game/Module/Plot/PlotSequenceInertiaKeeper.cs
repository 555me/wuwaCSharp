using System;
using CSharpScript.Game.Module.Plot.Sequence;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

public class PlotSequenceInertiaKeeper : Singleton
{
	private const float INERTIA_DEBUG_DURATION = 10f;

	private int TickHandleId = -1;

	private bool IsActive;

	private readonly Vector CachedHorizontalVelocity = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector CachedInputDirect = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector TmpVector = Vector.Create(0.0, 0.0, 0.0);

	private Nullable CachedMovementMode;

	private int? InputCompDisableHandle;

	private int CachedEntityId = -1;

	private CharacterActorComponent? CachedActorComp;

	private CharacterInputComponent? CachedInputComp;

	private static PlotSequenceInertiaKeeper? _instance;

	public bool Active => IsActive;

	public static PlotSequenceInertiaKeeper Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PlotSequenceInertiaKeeper();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Start(string reason)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		if (IsActive)
		{
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		UCharacterMovementComponent val = ((baseCharacter != null) ? ((ACharacter)baseCharacter).CharacterMovement : null);
		if (baseCharacter == null || val == null)
		{
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>() : null);
		}
		CharacterDriveVehicleComponent characterDriveVehicleComponent = (CharacterDriveVehicleComponent)obj;
		if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsOnVehicle && (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() == 5)
		{
			return;
		}
		TEnumAsByte<EMovementMode> movementMode = val.MovementMode;
		if (movementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1))
		{
			return;
		}
		CharacterActorComponent characterActorComponent = baseCharacter.CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || characterActorComponent.MoveComp == null)
		{
			return;
		}
		FVector velocity = ((UMovementComponent)val).Velocity;
		CachedHorizontalVelocity.Set((double)velocity.X, (double)velocity.Y, 0.0);
		CachedHorizontalVelocity.GetSafeNormal2D(CachedInputDirect, 9.99999993922529E-09);
		if (CachedInputDirect.SizeSquared2D() <= 0.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("velocityXY", CachedHorizontalVelocity);
			instance.Info((ELogModule)112, (ELogAuthor)75, "[PlotSequenceInertiaKeeper] 起始水平速度过小，跳过维持", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		CachedMovementMode = TEnumAsByte<EMovementMode>.op_Implicit(movementMode);
		CachedEntityId = ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id;
		CachedActorComp = characterActorComponent;
		IsActive = true;
		TickHandleId = PlotController.Instance.AddTick(OnTick);
		CharacterInputComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterInputComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			InputCompDisableHandle = ((EntityComponent)component).Disable("PlotSequenceInertiaKeeper");
			CachedInputComp = component;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
		buffer2[0] = ("reason", reason);
		buffer2[1] = ("entityId", CachedEntityId);
		buffer2[2] = ("velocityXY", CachedHorizontalVelocity);
		buffer2[3] = ("inputDirect", CachedInputDirect);
		buffer2[4] = ("movementMode", movementMode);
		buffer2[5] = ("inputCompDisabled", InputCompDisableHandle.HasValue);
		instance2.Info((ELogModule)112, (ELogAuthor)75, "[PlotSequenceInertiaKeeper] 开始维持角色运动惯性", (ReadOnlySpan<(string, object)>)buffer2);
		DebugPrintScreen($"开始维持 reason={reason} velocityXY={CachedHorizontalVelocity}", new FLinearColor(0f, 1f, 0f, 1f));
	}

	public void Stop(string reason)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsActive)
		{
			return;
		}
		IsActive = false;
		if (TickHandleId != -1)
		{
			PlotController.Instance.RemoveTick(TickHandleId);
			TickHandleId = -1;
		}
		CharacterActorComponent? cachedActorComp = CachedActorComp;
		CharacterActorComponent characterActorComponent = ((cachedActorComp != null && ((EntityComponent)cachedActorComp).Valid) ? CachedActorComp : null);
		BaseMoveComponent baseMoveComponent = characterActorComponent?.MoveComp;
		if (baseMoveComponent != null)
		{
			TmpVector.Set(0.0, 0.0, 0.0);
			baseMoveComponent.SetForceSpeed((IVector)(object)TmpVector);
		}
		characterActorComponent?.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(Vector.ZeroVectorProxy));
		if (InputCompDisableHandle.HasValue)
		{
			CharacterInputComponent? cachedInputComp = CachedInputComp;
			if (cachedInputComp != null && ((EntityComponent)cachedInputComp).Valid)
			{
				((EntityComponent)CachedInputComp).Enable(InputCompDisableHandle, "PlotSequenceInertiaKeeper");
			}
			InputCompDisableHandle = null;
		}
		Nullable cachedMovementMode = CachedMovementMode;
		int cachedEntityId = CachedEntityId;
		CachedMovementMode = null;
		CachedEntityId = -1;
		CachedActorComp = null;
		CachedInputComp = null;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("reason", reason);
		buffer[1] = ("entityId", cachedEntityId);
		buffer[2] = ("cachedMovementMode", cachedMovementMode);
		buffer[3] = ("velocityCleared", baseMoveComponent != null);
		buffer[4] = ("inputDirectCleared", characterActorComponent != null);
		instance.Info((ELogModule)112, (ELogAuthor)75, "[PlotSequenceInertiaKeeper] 停止维持角色运动惯性", (ReadOnlySpan<(string, object)>)buffer);
		DebugPrintScreen($"停止维持 reason={reason} entityId={cachedEntityId}", new FLinearColor(1f, 0.5f, 0f, 1f));
	}

	private void DebugPrintScreen(string text, FLinearColor color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (SequenceDefine.SHOW_SEAMLESS_SCREEN_DEBUG_INFO)
		{
			UWorld world = GlobalData.World;
			if (world != null)
			{
				UKismetSystemLibrary.PrintString((UObject)(object)world, "[PlotSequenceInertiaKeeper] " + text, true, false, (Nullable)color, 10f);
			}
		}
	}

	private void OnTick(float delta)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (!IsActive)
		{
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		UCharacterMovementComponent val = ((baseCharacter != null) ? ((ACharacter)baseCharacter).CharacterMovement : null);
		if (baseCharacter == null || val == null)
		{
			Stop("BaseCharacter or CharacterMovement invalid");
			return;
		}
		CharacterActorComponent characterActorComponent = baseCharacter.CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || characterActorComponent.MoveComp == null || ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id != CachedEntityId)
		{
			Stop("Entity changed or invalid");
			return;
		}
		if (CachedMovementMode.HasValue)
		{
			TEnumAsByte<EMovementMode> movementMode = val.MovementMode;
			Nullable cachedMovementMode = CachedMovementMode;
			Nullable val2 = (cachedMovementMode.HasValue ? new Nullable(TEnumAsByte<EMovementMode>.op_Implicit(cachedMovementMode.GetValueOrDefault())) : ((Nullable)null));
			if (!val2.HasValue || movementMode != val2.GetValueOrDefault())
			{
				Stop("MovementMode changed");
				return;
			}
		}
		TmpVector.Set(CachedHorizontalVelocity.X, CachedHorizontalVelocity.Y, (double)((UMovementComponent)val).Velocity.Z);
		characterActorComponent.MoveComp.SetForceSpeed((IVector)(object)TmpVector);
		characterActorComponent.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(CachedInputDirect));
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		PlotSequenceInertiaKeeper? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PlotSequenceInertiaKeeper()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
