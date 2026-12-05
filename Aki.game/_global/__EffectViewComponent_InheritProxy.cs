using UnrealEngine;
using UnrealEngine.Utils;

public class __EffectViewComponent_InheritProxy : EffectViewComponent
{
	public __EffectViewComponent_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(EffectViewComponent.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __EffectViewComponent_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_EditorTick_Implementation(__EditorTick_FunctionParams* __Params)
	{
		EditorTick_Implementation(__Params->deltaSecond);
	}

	protected unsafe override void __CPPCALL_SetAutoPlay_Implementation(__SetAutoPlay_FunctionParams* __Params)
	{
		SetAutoPlay_Implementation(__Params->autoPlay);
	}

	protected override void __CPPCALL_Play_Implementation()
	{
		Play_Implementation();
	}

	protected unsafe override void __CPPCALL_Stop_Implementation(__Stop_FunctionParams* __Params)
	{
		Stop_Implementation(__Params->immediately);
	}
}
