using UnrealEngine;
using UnrealEngine.Utils;

public class __SwitcherLibrary_InheritProxy : SwitcherLibrary
{
	public __SwitcherLibrary_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(SwitcherLibrary.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __SwitcherLibrary_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
