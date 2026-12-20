using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishData")]
[UnrealStructLayout(40, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FKuroNiagaraFishData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Position;

	internal static int __PropertyOffset_Direction;

	internal static int __PropertyOffset_Velocity;

	internal static int __PropertyOffset_Scale;

	public unsafe FVector Position
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Position);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Position) = value;
		}
	}

	public unsafe FVector Direction
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Direction);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Direction) = value;
		}
	}

	public unsafe FVector Velocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Velocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Velocity) = value;
		}
	}

	public unsafe float Scale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Scale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Scale) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishData", ref _ScriptStructPtr);
	}

	public FKuroNiagaraFishData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroNiagaraFishData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroNiagaraFishData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroNiagaraFishData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroNiagaraFishData(Pointer, MemoryOwner);
	}
}
