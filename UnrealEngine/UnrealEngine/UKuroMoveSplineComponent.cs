#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSplines.KuroMoveSplineComponent")]
[UnrealStructLayout(2032, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2032)]
public class UKuroMoveSplineComponent : USplineComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSplines.KuroMoveSplineComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MoveStates;

	private TArray<int>? _MoveStates;

	internal static int __PropertyOffset_MoveSpeeds;

	private TArray<int>? _MoveSpeeds;

	internal static int __PropertyOffset_IgnorePoints;

	private TArray<int>? _IgnorePoints;

	internal static int __PropertyOffset_StayTimes;

	private TArray<int>? _StayTimes;

	internal static int __PropertyOffset_IsHides;

	private TArray<int>? _IsHides;

	public TArray<int> MoveStates
	{
		get
		{
			FastCheckIsValid();
			return _MoveStates ?? (_MoveStates = new TArray<int>(NativePtr + __PropertyOffset_MoveStates, this));
		}
		set
		{
			MoveStates.CopyAssign(value);
		}
	}

	public TArray<int> MoveSpeeds
	{
		get
		{
			FastCheckIsValid();
			return _MoveSpeeds ?? (_MoveSpeeds = new TArray<int>(NativePtr + __PropertyOffset_MoveSpeeds, this));
		}
		set
		{
			MoveSpeeds.CopyAssign(value);
		}
	}

	public TArray<int> IgnorePoints
	{
		get
		{
			FastCheckIsValid();
			return _IgnorePoints ?? (_IgnorePoints = new TArray<int>(NativePtr + __PropertyOffset_IgnorePoints, this));
		}
		set
		{
			IgnorePoints.CopyAssign(value);
		}
	}

	public TArray<int> StayTimes
	{
		get
		{
			FastCheckIsValid();
			return _StayTimes ?? (_StayTimes = new TArray<int>(NativePtr + __PropertyOffset_StayTimes, this));
		}
		set
		{
			StayTimes.CopyAssign(value);
		}
	}

	public TArray<int> IsHides
	{
		get
		{
			FastCheckIsValid();
			return _IsHides ?? (_IsHides = new TArray<int>(NativePtr + __PropertyOffset_IsHides, this));
		}
		set
		{
			IsHides.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMoveSplineComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMoveSplineComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public int GetStayTime(int Index)
	{
		return __GetStayTime_Internal(NativePtr, Index);
	}

	public int GetMoveState(int Index)
	{
		return __GetMoveState_Internal(NativePtr, Index);
	}

	public int GetMoveSpeed(int Index)
	{
		return __GetMoveSpeed_Internal(NativePtr, Index);
	}

	public int GetIsHide(int Index)
	{
		return __GetIsHide_Internal(NativePtr, Index);
	}

	public int GetIgnorePoint(int Index)
	{
		return __GetIgnorePoint_Internal(NativePtr, Index);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetStayTime_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMoveState_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMoveSpeed_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetIsHide_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetIgnorePoint_Internal(nint @this, int Index);

	static UKuroMoveSplineComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSplines.KuroMoveSplineComponent");
	}

	protected UKuroMoveSplineComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
