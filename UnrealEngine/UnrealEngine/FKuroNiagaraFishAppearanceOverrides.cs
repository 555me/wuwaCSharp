using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishAppearanceOverrides")]
[UnrealStructLayout(20, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 20)]
public class FKuroNiagaraFishAppearanceOverrides : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishAppearanceOverrides";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bOverride_SizeScale;

	internal static int __PropertyOffset_SizeScale;

	internal static int __PropertyOffset_bOverride_RandomScaleRange;

	internal static int __PropertyOffset_RandomScaleRange;

	public unsafe bool bOverride_SizeScale
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_SizeScale);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_SizeScale) = value;
		}
	}

	public unsafe float SizeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SizeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SizeScale) = value;
		}
	}

	public unsafe bool bOverride_RandomScaleRange
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_RandomScaleRange);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_RandomScaleRange) = value;
		}
	}

	public unsafe FVector2D RandomScaleRange
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_RandomScaleRange);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_RandomScaleRange) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishAppearanceOverrides", ref _ScriptStructPtr);
	}

	public FKuroNiagaraFishAppearanceOverrides()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroNiagaraFishAppearanceOverrides(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroNiagaraFishAppearanceOverrides(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroNiagaraFishAppearanceOverrides(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroNiagaraFishAppearanceOverrides(Pointer, MemoryOwner);
	}
}
