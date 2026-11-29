using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Interaction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Interaction/BP_CameraShot.BP_CameraShot_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_CameraShot_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Interaction/BP_CameraShot.BP_CameraShot_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KuroPostProcess;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_BackgroundStrength;

	internal static int __PropertyOffset_Material;

	internal static int __PropertyOffset_DynamicMaterial;

	internal static int __PropertyOffset_RotationAngle;

	internal static int __PropertyOffset_BlurIntensity;

	internal static int __PropertyOffset_CircleRadius;

	internal static int __PropertyOffset_FrameThickness;

	internal static int __PropertyOffset_mode;

	internal static int __PropertyOffset_FrameX;

	internal static int __PropertyOffset_FrameY;

	internal static int __PropertyOffset_Line1X;

	internal static int __PropertyOffset_Line1Y;

	internal static int __PropertyOffset_Line2X;

	internal static int __PropertyOffset_Line2Y;

	internal static int __PropertyOffset_LineAlpha;

	internal static int __PropertyOffset_LineThickness;

	internal static int __PropertyOffset_EmissionPower;

	internal static int __PropertyOffset_EmissionRange;

	internal static int __PropertyOffset_EmissionStrength;

	internal static int __PropertyOffset_ShadowPower;

	internal static int __PropertyOffset_ShadowRange;

	internal static int __PropertyOffset_ShadowStrength;

	internal static int __PropertyOffset_MaskWidth;

	internal static int __PropertyOffset_MaskHeight;

	internal static int __PropertyOffset_MaskColor;

	internal static int __PropertyOffset_EmissionColor;

	internal static int __PropertyOffset_ShadowColor;

	private static nint __SetParameter_NativeFunctionPtr;

	private static nint __纯色遮罩_NativeFunctionPtr;

	private static nint __默认_NativeFunctionPtr;

	private static nint __艺术画框_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	public unsafe UKuroPostProcessComponent? KuroPostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float BackgroundStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BackgroundStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BackgroundStrength) = value;
		}
	}

	public unsafe UMaterialInterface? Material
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Material));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Material), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DynamicMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float RotationAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationAngle) = value;
		}
	}

	public unsafe float BlurIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlurIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlurIntensity) = value;
		}
	}

	public unsafe float CircleRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CircleRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CircleRadius) = value;
		}
	}

	public unsafe float FrameThickness
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameThickness);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameThickness) = value;
		}
	}

	public unsafe float mode
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_mode);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_mode) = value;
		}
	}

	public unsafe float FrameX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameX) = value;
		}
	}

	public unsafe float FrameY
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameY);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameY) = value;
		}
	}

	public unsafe float Line1X
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line1X);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line1X) = value;
		}
	}

	public unsafe float Line1Y
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line1Y);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line1Y) = value;
		}
	}

	public unsafe float Line2X
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line2X);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line2X) = value;
		}
	}

	public unsafe float Line2Y
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line2Y);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line2Y) = value;
		}
	}

	public unsafe float LineAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LineAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LineAlpha) = value;
		}
	}

	public unsafe float LineThickness
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LineThickness);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LineThickness) = value;
		}
	}

	public unsafe float EmissionPower
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionPower);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionPower) = value;
		}
	}

	public unsafe float EmissionRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionRange) = value;
		}
	}

	public unsafe float EmissionStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionStrength) = value;
		}
	}

	public unsafe float ShadowPower
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowPower);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowPower) = value;
		}
	}

	public unsafe float ShadowRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowRange) = value;
		}
	}

	public unsafe float ShadowStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowStrength) = value;
		}
	}

	public unsafe float MaskWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskWidth) = value;
		}
	}

	public unsafe float MaskHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskHeight) = value;
		}
	}

	public unsafe FColor MaskColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskColor), value);
		}
	}

	public unsafe FColor EmissionColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionColor), value);
		}
	}

	public unsafe FColor ShadowColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowColor), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Interaction/BP_CameraShot.BP_CameraShot_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_CameraShot_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_CameraShot_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SetParameter()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetParameter_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 纯色遮罩()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __纯色遮罩_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 默认()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __默认_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 艺术画框()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __艺术画框_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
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

	[SkipLocalsInit]
	public unsafe override void EditorTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_CameraShot_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
