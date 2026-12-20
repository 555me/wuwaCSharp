using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMath.KuroSplineSamplingOptions")]
[UnrealStructLayout(12, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 12)]
public class FKuroSplineSamplingOptions : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMath.KuroSplineSamplingOptions";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_NumSamples;

	internal static int __PropertyOffset_ErrorTolerance;

	internal static int __PropertyOffset_SampleSpacing;

	internal static int __PropertyOffset_CoordinateSpace;

	public unsafe int NumSamples
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumSamples);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumSamples) = value;
		}
	}

	public unsafe float ErrorTolerance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ErrorTolerance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ErrorTolerance) = value;
		}
	}

	public unsafe EKuroMathSampleSpacing SampleSpacing
	{
		get
		{
			return *(EKuroMathSampleSpacing*)(NativePtr + __PropertyOffset_SampleSpacing);
		}
		set
		{
			*(EKuroMathSampleSpacing*)(NativePtr + __PropertyOffset_SampleSpacing) = value;
		}
	}

	public unsafe TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace
	{
		get
		{
			return *(TEnumAsByte<ESplineCoordinateSpace>*)(NativePtr + __PropertyOffset_CoordinateSpace);
		}
		set
		{
			*(TEnumAsByte<ESplineCoordinateSpace>*)(NativePtr + __PropertyOffset_CoordinateSpace) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMath.KuroSplineSamplingOptions", ref _ScriptStructPtr);
	}

	public FKuroSplineSamplingOptions()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroSplineSamplingOptions(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroSplineSamplingOptions(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroSplineSamplingOptions(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroSplineSamplingOptions(Pointer, MemoryOwner);
	}
}
