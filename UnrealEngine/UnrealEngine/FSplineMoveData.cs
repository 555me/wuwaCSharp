#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.SplineMoveData")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 104)]
public class FSplineMoveData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroComponent.SplineMoveData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Spline;

	internal static int __PropertyOffset_StaticTimeDisData;

	private FSplineMoveStaticTimeDisData? _StaticTimeDisData;

	internal static int __PropertyOffset_DynamicSpeedData;

	public unsafe USplineComponent? Spline
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(NativePtr + __PropertyOffset_Spline));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Spline), value);
		}
	}

	public FSplineMoveStaticTimeDisData StaticTimeDisData
	{
		get
		{
			FastCheckIsValid();
			return _StaticTimeDisData ?? (_StaticTimeDisData = new FSplineMoveStaticTimeDisData(NativePtr + __PropertyOffset_StaticTimeDisData, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSplineMoveStaticTimeDisData.StaticStruct(), NativePtr + __PropertyOffset_StaticTimeDisData, value.NativePtr);
		}
	}

	public unsafe FSplineMoveDynamicSpeedData DynamicSpeedData
	{
		get
		{
			return *(FSplineMoveDynamicSpeedData*)(NativePtr + __PropertyOffset_DynamicSpeedData);
		}
		set
		{
			*(FSplineMoveDynamicSpeedData*)(NativePtr + __PropertyOffset_DynamicSpeedData) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroComponent.SplineMoveData", ref _ScriptStructPtr);
	}

	public FSplineMoveData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSplineMoveData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSplineMoveData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSplineMoveData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSplineMoveData(Pointer, MemoryOwner);
	}
}
