using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroLevelPlayPointLight")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FKuroLevelPlayPointLight : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.KuroLevelPlayPointLight";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_bLit;

	internal static int __PropertyOffset_Position;

	public unsafe float Radius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	public unsafe bool bLit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLit) = value;
		}
	}

	public unsafe FVectorDouble Position
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_Position);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_Position) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroLevelPlayPointLight", ref _ScriptStructPtr);
	}

	public FKuroLevelPlayPointLight()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroLevelPlayPointLight(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroLevelPlayPointLight(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroLevelPlayPointLight(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroLevelPlayPointLight(Pointer, MemoryOwner);
	}
}
