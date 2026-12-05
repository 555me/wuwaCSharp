using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Framework;

[UnrealObjectPath("/Game/Aki/UI/Framework/BP_3DTextAdaptSize.BP_3DTextAdaptSize_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_3DTextAdaptSize_C : UActorComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetAppropriateScale_FunctionParams
	{
		[FieldOffset(0)]
		public float Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __AdjustTextSize_FunctionParams
	{
		[FieldOffset(0)]
		public float ToAdjustSize;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __CalculateTargetDistance_FunctionParams
	{
		[FieldOffset(0)]
		public float FontSize;

		[FieldOffset(8)]
		public double TargetDistance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __CalculatePower_FunctionParams
	{
		[FieldOffset(0)]
		public float FontSize;

		[FieldOffset(4)]
		public float Power;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Framework/BP_3DTextAdaptSize.BP_3DTextAdaptSize_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CurrentLocation;

	internal static int __PropertyOffset_UIText;

	internal static int __PropertyOffset_TargetDistance;

	internal static int __PropertyOffset_OriginalSize;

	internal static int __PropertyOffset_bSetOriginRealSize;

	internal static int __PropertyOffset_OriginalRealSize;

	internal static int __PropertyOffset_AdaptEnabled;

	internal static int __PropertyOffset_Vertical;

	internal static int __PropertyOffset_FontSizeMax;

	private static nint __GetAppropriateScale_NativeFunctionPtr;

	private static nint __AdjustTextSize_NativeFunctionPtr;

	private static nint __CalculateTargetDistance_NativeFunctionPtr;

	private static nint __CalculatePower_NativeFunctionPtr;

	private static nint __RefreshOriginalInfo_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe FVectorDouble CurrentLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentLocation), value);
		}
	}

	public unsafe UUIText? UIText
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIText>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_UIText));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_UIText), (IUnrealUObject)(object)value);
		}
	}

	public unsafe double TargetDistance
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetDistance);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetDistance) = value;
		}
	}

	public unsafe float OriginalSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriginalSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriginalSize) = value;
		}
	}

	public unsafe bool bSetOriginRealSize
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bSetOriginRealSize);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bSetOriginRealSize) = value;
		}
	}

	public unsafe FVector2D OriginalRealSize
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriginalRealSize));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriginalRealSize), value);
		}
	}

	public unsafe bool AdaptEnabled
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdaptEnabled);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdaptEnabled) = value;
		}
	}

	public unsafe bool Vertical
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Vertical);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Vertical) = value;
		}
	}

	public unsafe float FontSizeMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FontSizeMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FontSizeMax) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/UI/Framework/BP_3DTextAdaptSize.BP_3DTextAdaptSize_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_3DTextAdaptSize_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_3DTextAdaptSize_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void GetAppropriateScale(ref float Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetAppropriateScale_FunctionParams* ptr = (__GetAppropriateScale_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAppropriateScale_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Result = Result;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetAppropriateScale_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void AdjustTextSize(float ToAdjustSize)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__AdjustTextSize_FunctionParams* ptr = (__AdjustTextSize_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AdjustTextSize_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ToAdjustSize = ToAdjustSize;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AdjustTextSize_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void CalculateTargetDistance(float FontSize, ref double TargetDistance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__CalculateTargetDistance_FunctionParams* ptr = (__CalculateTargetDistance_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CalculateTargetDistance_NativeFunctionPtr), (void*)ptr, 1);
		ptr->FontSize = FontSize;
		ptr->TargetDistance = TargetDistance;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CalculateTargetDistance_NativeFunctionPtr, (void*)ptr);
		TargetDistance = ptr->TargetDistance;
	}

	[SkipLocalsInit]
	public unsafe virtual void CalculatePower(float FontSize, ref float Power)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__CalculatePower_FunctionParams* ptr = (__CalculatePower_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CalculatePower_NativeFunctionPtr), (void*)ptr, 1);
		ptr->FontSize = FontSize;
		ptr->Power = Power;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CalculatePower_NativeFunctionPtr, (void*)ptr);
		Power = ptr->Power;
	}

	[SkipLocalsInit]
	public unsafe virtual void RefreshOriginalInfo()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RefreshOriginalInfo_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_3DTextAdaptSize_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
