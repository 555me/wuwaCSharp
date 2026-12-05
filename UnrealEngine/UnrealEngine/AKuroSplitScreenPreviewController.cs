#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroSplitScreenPreviewController")]
[UnrealStructLayout(1520, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1520)]
public class AKuroSplitScreenPreviewController : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __OnStopSplitScreenPreview_FunctionParams
	{
		[FieldOffset(0)]
		public FString PreviewOwner;

		[FieldOffset(16)]
		public bool bDeferCameraModelDestruction;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroSplitScreenPreviewController";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MainCameraName;

	internal static int __PropertyOffset_MainCameraBindingTag;

	internal static int __PropertyOffset_MainLayout;

	private FKuroSeparateCameraData? _MainLayout;

	internal static int __PropertyOffset_ActivePreviewOwner;

	public unsafe FName MainCameraName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_MainCameraName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_MainCameraName) = value;
		}
	}

	public unsafe FName MainCameraBindingTag
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_MainCameraBindingTag);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_MainCameraBindingTag) = value;
		}
	}

	public FKuroSeparateCameraData MainLayout
	{
		get
		{
			FastCheckIsValid();
			return _MainLayout ?? (_MainLayout = new FKuroSeparateCameraData(NativePtr + __PropertyOffset_MainLayout, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroSeparateCameraData.StaticStruct(), NativePtr + __PropertyOffset_MainLayout, value.NativePtr);
		}
	}

	public unsafe string ActivePreviewOwner
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ActivePreviewOwner));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ActivePreviewOwner), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroSplitScreenPreviewController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroSplitScreenPreviewController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void StopSplitScreenPreview(string PreviewOwner, bool bDeferCameraModelDestruction = false)
	{
		FString PreviewOwner2 = FString.AllocTemp(PreviewOwner);
		__StopSplitScreenPreview_Internal(NativePtr, in PreviewOwner2, bDeferCameraModelDestruction);
		FString.NativeDestruct(&PreviewOwner2);
	}

	public unsafe static void RequestRuntimeTakeover(string Reason)
	{
		FString Reason2 = FString.AllocTemp(Reason);
		__RequestRuntimeTakeover_Internal(in Reason2);
		FString.NativeDestruct(&Reason2);
	}

	public unsafe virtual void OnStopSplitScreenPreview(string PreviewOwner, bool bDeferCameraModelDestruction)
	{
		FString PreviewOwner2 = FString.AllocTemp(PreviewOwner);
		__OnStopSplitScreenPreview_Internal(NativePtr, in PreviewOwner2, bDeferCameraModelDestruction);
		FString.NativeDestruct(&PreviewOwner2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopSplitScreenPreview_Internal(nint @this, in FString PreviewOwner, bool bDeferCameraModelDestruction);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RequestRuntimeTakeover_Internal(in FString Reason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnStopSplitScreenPreview_Internal(nint @this, in FString PreviewOwner, bool bDeferCameraModelDestruction);

	static AKuroSplitScreenPreviewController()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroSplitScreenPreviewController");
	}

	protected AKuroSplitScreenPreviewController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
