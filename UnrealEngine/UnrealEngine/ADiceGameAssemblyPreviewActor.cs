using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMagicDice.DiceGameAssemblyPreviewActor")]
[UnrealStructLayout(1864, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1864)]
public class ADiceGameAssemblyPreviewActor : ADiceGameDiceBoardActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMagicDice.DiceGameAssemblyPreviewActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ADiceGameAssemblyPreviewActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ADiceGameAssemblyPreviewActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetPreviewInteractionEnabled(bool bEnabled)
	{
		__SetPreviewInteractionEnabled_Internal(NativePtr, bEnabled);
	}

	public void SetPreviewHoveredDie(long IncId)
	{
		__SetPreviewHoveredDie_Internal(NativePtr, IncId);
	}

	public bool RefreshPreview(in TArray<string>? DiceBlueprintPaths)
	{
		return __RefreshPreview_Internal(NativePtr, (DiceBlueprintPaths ?? new TArray<string>()).NativePtr);
	}

	public ACameraActor? GetSceneCamera()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ACameraActor>(__GetSceneCamera_Internal(NativePtr));
	}

	public FTransform GetBoardUiTransform()
	{
		return __GetBoardUiTransform_Internal(NativePtr);
	}

	public static ADiceGameAssemblyPreviewActor? CreatePreview(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ADiceGameAssemblyPreviewActor>(__CreatePreview_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public void AttachBoardUi(USceneComponent? UiRoot)
	{
		__AttachBoardUi_Internal(NativePtr, UiRoot?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPreviewInteractionEnabled_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPreviewHoveredDie_Internal(nint @this, long IncId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RefreshPreview_Internal(nint @this, nint DiceBlueprintPaths);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSceneCamera_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetBoardUiTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreatePreview_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AttachBoardUi_Internal(nint @this, nint UiRoot);

	static ADiceGameAssemblyPreviewActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMagicDice.DiceGameAssemblyPreviewActor");
	}

	protected ADiceGameAssemblyPreviewActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
