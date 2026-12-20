using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleEffect")]
[UnrealStructLayout(80, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 80)]
public class FKuroDestructibleEffect : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleEffect";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_EffectModelPath;

	internal static int __PropertyOffset_Offset;

	internal static int __PropertyOffset_Socket;

	internal static int __PropertyOffset_AttachLocation;

	internal static int __PropertyOffset_AttachRotation;

	internal static int __PropertyOffset_AttachScale;

	internal static int __PropertyOffset_DetachOnEnd;

	public unsafe FName EffectModelPath
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_EffectModelPath);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_EffectModelPath) = value;
		}
	}

	public unsafe FTransform Offset
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_Offset);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_Offset) = value;
		}
	}

	public unsafe FName Socket
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_Socket);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_Socket) = value;
		}
	}

	public unsafe bool AttachLocation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AttachLocation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AttachLocation) = value;
		}
	}

	public unsafe bool AttachRotation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AttachRotation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AttachRotation) = value;
		}
	}

	public unsafe bool AttachScale
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AttachScale);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AttachScale) = value;
		}
	}

	public unsafe bool DetachOnEnd
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DetachOnEnd);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DetachOnEnd) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleEffect", ref _ScriptStructPtr);
	}

	public FKuroDestructibleEffect()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroDestructibleEffect(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroDestructibleEffect(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroDestructibleEffect(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroDestructibleEffect(Pointer, MemoryOwner);
	}
}
