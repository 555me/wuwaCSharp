using UnrealEngine;
using UnrealEngine.Utils;

public class __ItemMaterialDebugActor_InheritProxy : ItemMaterialDebugActor
{
	public __ItemMaterialDebugActor_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(ItemMaterialDebugActor.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __ItemMaterialDebugActor_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_DisableAllActorData_Implementation()
	{
		DisableAllActorData_Implementation();
	}

	protected override void __CPPCALL_DisableActorData_Implementation()
	{
		DisableActorData_Implementation();
	}

	protected override void __CPPCALL_EnableActorData_Implementation()
	{
		EnableActorData_Implementation();
	}

	protected override void __CPPCALL_SimpleMaterialControllerDisable_Implementation()
	{
		SimpleMaterialControllerDisable_Implementation();
	}

	protected override void __CPPCALL_SimpleMaterialControllerUpdate_Implementation()
	{
		SimpleMaterialControllerUpdate_Implementation();
	}
}
