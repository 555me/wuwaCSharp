using UnrealEngine;
using UnrealEngine.Utils;

public class __TsUiAutoPlayLevelSequenceComponent_InheritProxy : TsUiAutoPlayLevelSequenceComponent
{
	public __TsUiAutoPlayLevelSequenceComponent_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsUiAutoPlayLevelSequenceComponent.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsUiAutoPlayLevelSequenceComponent_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_AwakeBP_Implementation()
	{
		base.AwakeBP_Implementation();
	}

	protected unsafe override void __CPPCALL_OnUIActiveInHierarchyBP_Implementation(__OnUIActiveInHierarchyBP_FunctionParams* __Params)
	{
		base.OnUIActiveInHierarchyBP_Implementation(((__OnUIActiveInHierarchyBP_FunctionParams)__Params).activeOrInactive);
	}

	protected override void __CPPCALL_OnPreDestroyBP_Implementation()
	{
		base.OnPreDestroyBP_Implementation();
	}

	protected unsafe override void __CPPCALL_UpdateBP_Implementation(__UpdateBP_FunctionParams* __Params)
	{
		base.UpdateBP_Implementation(((__UpdateBP_FunctionParams)__Params).DeltaTime);
	}
}
