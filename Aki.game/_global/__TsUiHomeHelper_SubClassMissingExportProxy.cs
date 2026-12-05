using UnrealEngine;
using UnrealEngine.Utils;

public class __TsUiHomeHelper_SubClassMissingExportProxy : __TsUiHomeHelper_InheritProxy
{
	protected __TsUiHomeHelper_SubClassMissingExportProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsUiHomeHelper.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsUiHomeHelper_SubClassMissingExportProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
