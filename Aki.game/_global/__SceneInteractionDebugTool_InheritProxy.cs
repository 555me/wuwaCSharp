using UnrealEngine;
using UnrealEngine.Utils;

public class __SceneInteractionDebugTool_InheritProxy : SceneInteractionDebugTool
{
	public __SceneInteractionDebugTool_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(SceneInteractionDebugTool.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __SceneInteractionDebugTool_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_AttachInteraction_Implementation()
	{
		AttachInteraction_Implementation();
	}

	protected override void __CPPCALL_RemoveInteraction_Implementation()
	{
		RemoveInteraction_Implementation();
	}
}
