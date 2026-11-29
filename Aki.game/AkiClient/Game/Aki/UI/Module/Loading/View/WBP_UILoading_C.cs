using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Module.Loading.View;

[UnrealObjectPath("/Game/Aki/UI/Module/Loading/View/WBP_UILoading.WBP_UILoading_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class WBP_UILoading_C : UUserWidget, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __UpdateOtherLoadingProgerss_FunctionParams
	{
		[FieldOffset(0)]
		public float InProgress;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __SetProgress_FunctionParams
	{
		[FieldOffset(0)]
		public float InProgress;

		[FieldOffset(4)]
		public float ClampProgress;

		[FieldOffset(8)]
		public bool Forece;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Module/Loading/View/WBP_UILoading.WBP_UILoading_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Image;

	internal static int __PropertyOffset_Image_0;

	internal static int __PropertyOffset_Image_1;

	internal static int __PropertyOffset_Image_Background;

	internal static int __PropertyOffset_ProgressText;

	internal static int __PropertyOffset_TexBg;

	internal static int __PropertyOffset_TexBgDeco;

	internal static int __PropertyOffset_TexProgressHandle;

	internal static int __PropertyOffset_Tips;

	internal static int __PropertyOffset_Title;

	internal static int __PropertyOffset_Progress;

	internal static int __PropertyOffset_FirstProgressRatio;

	internal static int __PropertyOffset_SecondeLoadingRatio;

	internal static int __PropertyOffset_FirstSpeedRate;

	internal static int __PropertyOffset_SecondSpeedRate;

	internal static int __PropertyOffset_Speed;

	internal static int __PropertyOffset_ClampProgress;

	internal static int __PropertyOffset_SpeedRate;

	internal static int __PropertyOffset_UIOnlyInputModeReply;

	private FInputModeReply? _UIOnlyInputModeReply;

	internal static int __PropertyOffset_ProgressBarWidth;

	private static nint __MoveProgressHandle_NativeFunctionPtr;

	private static nint __RefreshProgressBarWidth_NativeFunctionPtr;

	private static nint __RebootFinished_NativeFunctionPtr;

	private static nint __UpdateOtherLoadingProgerss_NativeFunctionPtr;

	private static nint __SetProgress_NativeFunctionPtr;

	private static nint __Construct_NativeFunctionPtr;

	private static nint __Destruct_NativeFunctionPtr;

	public unsafe UImage? Image
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UImage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Image));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Image), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UImage? Image_0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UImage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Image_0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Image_0), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UImage? Image_1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UImage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Image_1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Image_1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UImage? Image_Background
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UImage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Image_Background));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Image_Background), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextBlock? ProgressText
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextBlock>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ProgressText));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ProgressText), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UImage? TexBg
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UImage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TexBg));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TexBg), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UImage? TexBgDeco
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UImage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TexBgDeco));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TexBgDeco), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UImage? TexProgressHandle
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UImage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TexProgressHandle));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TexProgressHandle), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextBlock? Tips
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextBlock>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Tips));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Tips), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextBlock? Title
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextBlock>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Title));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Title), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Progress
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Progress);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Progress) = value;
		}
	}

	public unsafe float FirstProgressRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstProgressRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstProgressRatio) = value;
		}
	}

	public unsafe float SecondeLoadingRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SecondeLoadingRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SecondeLoadingRatio) = value;
		}
	}

	public unsafe float FirstSpeedRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstSpeedRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstSpeedRate) = value;
		}
	}

	public unsafe float SecondSpeedRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SecondSpeedRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SecondSpeedRate) = value;
		}
	}

	public unsafe float Speed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Speed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Speed) = value;
		}
	}

	public unsafe float ClampProgress
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClampProgress);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClampProgress) = value;
		}
	}

	public unsafe float SpeedRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedRate) = value;
		}
	}

	public FInputModeReply UIOnlyInputModeReply
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FInputModeReply obj = _UIOnlyInputModeReply;
			if (obj == null)
			{
				FInputModeReply val = new FInputModeReply(((UnrealObject)this).NativePtr + __PropertyOffset_UIOnlyInputModeReply, (UnrealObject)(object)this);
				FInputModeReply val2 = val;
				_UIOnlyInputModeReply = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FInputModeReply.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_UIOnlyInputModeReply, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float ProgressBarWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProgressBarWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProgressBarWidth) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/UI/Module/Loading/View/WBP_UILoading.WBP_UILoading_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public WBP_UILoading_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public WBP_UILoading_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void MoveProgressHandle()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __MoveProgressHandle_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void RefreshProgressBarWidth()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RefreshProgressBarWidth_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void RebootFinished()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RebootFinished_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateOtherLoadingProgerss(float InProgress)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateOtherLoadingProgerss_FunctionParams* ptr = (__UpdateOtherLoadingProgerss_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateOtherLoadingProgerss_NativeFunctionPtr), (void*)ptr, 1);
		ptr->InProgress = InProgress;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateOtherLoadingProgerss_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetProgress(float InProgress, float ClampProgress, bool Forece)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__SetProgress_FunctionParams* ptr = (__SetProgress_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetProgress_NativeFunctionPtr), (void*)ptr, 1);
		ptr->InProgress = InProgress;
		ptr->ClampProgress = ClampProgress;
		ptr->Forece = Forece;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetProgress_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void Construct()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Construct_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void Construct_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __Construct_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void Destruct()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Destruct_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void Destruct_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __Destruct_NativeFunctionPtr, (void*)null);
	}

	protected WBP_UILoading_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
