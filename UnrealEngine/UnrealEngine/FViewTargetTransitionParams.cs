using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.ViewTargetTransitionParams")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FViewTargetTransitionParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.ViewTargetTransitionParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BlendTime;

	internal static int __PropertyOffset_BlendFunction;

	internal static int __PropertyOffset_BlendExp;

	internal static int __PropertyOffset_bLockOutgoing;

	internal static byte __PropertyMask_bLockOutgoing;

	internal static int __PropertyOffset_bKuroEnableBlend;

	internal static int __PropertyOffset_BlendCurve;

	public unsafe float BlendTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendTime) = value;
		}
	}

	public unsafe TEnumAsByte<EViewTargetBlendFunction> BlendFunction
	{
		get
		{
			return *(TEnumAsByte<EViewTargetBlendFunction>*)(NativePtr + __PropertyOffset_BlendFunction);
		}
		set
		{
			*(TEnumAsByte<EViewTargetBlendFunction>*)(NativePtr + __PropertyOffset_BlendFunction) = value;
		}
	}

	public unsafe float BlendExp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendExp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendExp) = value;
		}
	}

	public unsafe bool bLockOutgoing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLockOutgoing) & __PropertyMask_bLockOutgoing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLockOutgoing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLockOutgoing) & ~__PropertyMask_bLockOutgoing) | (value ? __PropertyMask_bLockOutgoing : 0));
		}
	}

	public unsafe bool bKuroEnableBlend
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroEnableBlend);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroEnableBlend) = value;
		}
	}

	public unsafe UCurveFloat? BlendCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_BlendCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BlendCurve), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.ViewTargetTransitionParams", ref _ScriptStructPtr);
	}

	public FViewTargetTransitionParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FViewTargetTransitionParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FViewTargetTransitionParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FViewTargetTransitionParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FViewTargetTransitionParams(Pointer, MemoryOwner);
	}
}
