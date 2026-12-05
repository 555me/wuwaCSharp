using UnrealEngine;
using UnrealEngine.Utils;

public class __SceneInteractionDebugActor_InheritProxy : SceneInteractionDebugActor
{
	public __SceneInteractionDebugActor_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(SceneInteractionDebugActor.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __SceneInteractionDebugActor_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		base.ReceiveBeginPlay_Implementation();
	}

	protected override void __CPPCALL_ChangeState1_Implementation()
	{
		ChangeState1_Implementation();
	}

	protected override void __CPPCALL_ChangeState2_Implementation()
	{
		ChangeState2_Implementation();
	}

	protected override void __CPPCALL_ChangeState3_Implementation()
	{
		ChangeState3_Implementation();
	}

	protected override void __CPPCALL_ChangeState4_Implementation()
	{
		ChangeState4_Implementation();
	}

	protected override void __CPPCALL_ChangeState5_Implementation()
	{
		ChangeState5_Implementation();
	}

	protected override void __CPPCALL_ChangeState6_Implementation()
	{
		ChangeState6_Implementation();
	}

	protected override void __CPPCALL_ChangeState7_Implementation()
	{
		ChangeState7_Implementation();
	}

	protected override void __CPPCALL_ChangeState8_Implementation()
	{
		ChangeState8_Implementation();
	}

	protected override void __CPPCALL_Create_Implementation()
	{
		Create_Implementation();
	}

	protected override void __CPPCALL_Remove_Implementation()
	{
		Remove_Implementation();
	}

	protected override void __CPPCALL_PrintState_Implementation()
	{
		PrintState_Implementation();
	}

	protected override void __CPPCALL_PlaySceneEffect_Implementation()
	{
		PlaySceneEffect_Implementation();
	}

	protected override void __CPPCALL_ChangeDirection_Implementation()
	{
		ChangeDirection_Implementation();
	}

	protected override void __CPPCALL_GetDebugActorRefByKey_Implementation()
	{
		GetDebugActorRefByKey_Implementation();
	}
}
