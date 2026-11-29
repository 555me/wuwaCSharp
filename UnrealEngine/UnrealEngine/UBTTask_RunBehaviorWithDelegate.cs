#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAI.BTTask_RunBehaviorWithDelegate")]
[UnrealStructLayout(224, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 224)]
public class UBTTask_RunBehaviorWithDelegate : UBTTask_RunBehavior, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAI.BTTask_RunBehaviorWithDelegate";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnAfterExecuteDelegate;

	private FOnAfterExecuteRunBehaviorDynamic? _OnAfterExecuteDelegate;

	internal static int __PropertyOffset_OnSubtreeDeactivatedDelegate;

	private FOnSubtreeDeactivatedDynamic? _OnSubtreeDeactivatedDelegate;

	public FOnAfterExecuteRunBehaviorDynamic OnAfterExecuteDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnAfterExecuteDelegate ?? (_OnAfterExecuteDelegate = new FOnAfterExecuteRunBehaviorDynamic(NativePtr + __PropertyOffset_OnAfterExecuteDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnAfterExecuteDelegate, value?.NativePtr ?? 0);
		}
	}

	public FOnSubtreeDeactivatedDynamic OnSubtreeDeactivatedDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnSubtreeDeactivatedDelegate ?? (_OnSubtreeDeactivatedDelegate = new FOnSubtreeDeactivatedDynamic(NativePtr + __PropertyOffset_OnSubtreeDeactivatedDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSubtreeDeactivatedDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBTTask_RunBehaviorWithDelegate()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBTTask_RunBehaviorWithDelegate(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UBTTask_RunBehaviorWithDelegate()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAI.BTTask_RunBehaviorWithDelegate");
	}

	protected UBTTask_RunBehaviorWithDelegate(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
