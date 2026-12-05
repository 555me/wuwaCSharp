using UnrealEngine;
using UnrealEngine.Utils;

public class __TsSceneDecorativeUiActor_InheritProxy : TsSceneDecorativeUiActor
{
	public __TsSceneDecorativeUiActor_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsSceneDecorativeUiActor.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsSceneDecorativeUiActor_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_Create3dUi_Implementation()
	{
		Create3dUi_Implementation();
	}

	protected override void __CPPCALL_Destroy3dUi_Implementation()
	{
		Destroy3dUi_Implementation();
	}

	protected override void __CPPCALL_DrawDistance_Implementation()
	{
		DrawDistance_Implementation();
	}
}
