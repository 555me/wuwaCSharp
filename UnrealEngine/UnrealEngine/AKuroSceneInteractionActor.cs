using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroSceneInteractionActor")]
[UnrealStructLayout(1040, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1040)]
public class AKuroSceneInteractionActor : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __OnSetState_FunctionParams
	{
		[FieldOffset(0)]
		public EKuroSceneInteractionState TargetState;

		[FieldOffset(1)]
		public bool NeedTransition;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroSceneInteractionActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroSceneInteractionActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroSceneInteractionActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void OnSetState(EKuroSceneInteractionState TargetState, bool NeedTransition)
	{
		__OnSetState_Internal(NativePtr, TargetState, NeedTransition);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnSetState_Internal(nint @this, EKuroSceneInteractionState TargetState, bool NeedTransition);

	static AKuroSceneInteractionActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroSceneInteractionActor");
	}

	protected AKuroSceneInteractionActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
