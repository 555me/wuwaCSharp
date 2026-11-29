using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroRenderingStampConsumer")]
public interface IKuroRenderingStampConsumer : IUnrealNativeInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetRenderTargetWorldRadius_FunctionParams
	{
		[FieldOffset(0)]
		public float InRadius;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetRenderTargetWorldCenter_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble InCenter;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetRenderTargetSize_FunctionParams
	{
		[FieldOffset(0)]
		public int InSizeX;

		[FieldOffset(4)]
		public int InSizeY;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetRenderTarget_FunctionParams
	{
		[FieldOffset(0)]
		public nint InRenderTarget;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetClearColor_FunctionParams
	{
		[FieldOffset(0)]
		public FLinearColor InClearColor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetAutoFadeEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnabled;

		[FieldOffset(4)]
		public float Duration;
	}

	const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroRenderingStampConsumer";

	int InterfaceOffset();

	[SkipLocalsInit]
	unsafe void SetRenderTargetWorldRadius(float InRadius)
	{
		__SetRenderTargetWorldRadius_FunctionParams* ptr = (__SetRenderTargetWorldRadius_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetRenderTargetWorldRadius_NativeFunctionPtr, ptr);
		ptr->InRadius = InRadius;
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetRenderTargetWorldRadius_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void SetRenderTargetWorldCenter(in FVectorDouble InCenter)
	{
		__SetRenderTargetWorldCenter_FunctionParams* ptr = (__SetRenderTargetWorldCenter_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetRenderTargetWorldCenter_NativeFunctionPtr, ptr);
		ptr->InCenter = InCenter;
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetRenderTargetWorldCenter_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void SetRenderTargetSize(int InSizeX, int InSizeY)
	{
		__SetRenderTargetSize_FunctionParams* ptr = (__SetRenderTargetSize_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetRenderTargetSize_NativeFunctionPtr, ptr);
		ptr->InSizeX = InSizeX;
		ptr->InSizeY = InSizeY;
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetRenderTargetSize_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void SetRenderTarget(UTextureRenderTarget2D? InRenderTarget)
	{
		__SetRenderTarget_FunctionParams* ptr = (__SetRenderTarget_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetRenderTarget_NativeFunctionPtr, ptr);
		ptr->InRenderTarget = InRenderTarget?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetRenderTarget_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void SetClearColor(in FLinearColor InClearColor)
	{
		__SetClearColor_FunctionParams* ptr = (__SetClearColor_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetClearColor_NativeFunctionPtr, ptr);
		ptr->InClearColor = InClearColor;
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetClearColor_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void SetAutoFadeEnabled(bool bEnabled, float Duration = 1f)
	{
		__SetAutoFadeEnabled_FunctionParams* ptr = (__SetAutoFadeEnabled_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetAutoFadeEnabled_NativeFunctionPtr, ptr);
		ptr->bEnabled = bEnabled;
		ptr->Duration = Duration;
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroRenderingStampConsumer_ReflectionImplementationFields.__SetAutoFadeEnabled_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void InitializeWithCurrentValues()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroRenderingStampConsumer_ReflectionImplementationFields.__InitializeWithCurrentValues_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	unsafe void DrawOnce()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroRenderingStampConsumer_ReflectionImplementationFields.__DrawOnce_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	unsafe void ClearRT()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroRenderingStampConsumer_ReflectionImplementationFields.__ClearRT_NativeFunctionPtr, null);
	}
}
