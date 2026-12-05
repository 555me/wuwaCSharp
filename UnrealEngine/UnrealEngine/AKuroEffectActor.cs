using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroEffectActor")]
[UnrealStructLayout(1048, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1048)]
public class AKuroEffectActor : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 28)]
	protected ref struct __GetStreamingBoundsEx_FunctionParams
	{
		[FieldOffset(0)]
		public FBox __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 28)]
	protected ref struct __GetStreamingBoundsEditor_FunctionParams
	{
		[FieldOffset(0)]
		public FBox __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __DoHiddenInGame_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bEditorTickBySelected;

	internal static int __PropertyOffset_bSetActorComponentTickEnabledByFocus;

	public unsafe bool bEditorTickBySelected
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEditorTickBySelected);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEditorTickBySelected) = value;
		}
	}

	public unsafe bool bSetActorComponentTickEnabledByFocus
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSetActorComponentTickEnabledByFocus);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSetActorComponentTickEnabledByFocus) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroEffectActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroEffectActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual FBox GetStreamingBoundsEx()
	{
		return __GetStreamingBoundsEx_Internal(NativePtr);
	}

	protected virtual FBox GetStreamingBoundsEx_Implementation()
	{
		return __GetStreamingBoundsEx_Implementation_Internal(NativePtr);
	}

	public virtual FBox GetStreamingBoundsEditor()
	{
		return __GetStreamingBoundsEditor_Internal(NativePtr);
	}

	protected virtual FBox GetStreamingBoundsEditor_Implementation()
	{
		return __GetStreamingBoundsEditor_Implementation_Internal(NativePtr);
	}

	public virtual void EditorTick(float DeltaSeconds)
	{
		__EditorTick_Internal(NativePtr, DeltaSeconds);
	}

	public void EditorSetActorComponentsTickEnabled(bool bValue)
	{
		__EditorSetActorComponentsTickEnabled_Internal(NativePtr, bValue);
	}

	public virtual void EditorInit()
	{
		__EditorInit_Internal(NativePtr);
	}

	public virtual void EditorFocusOut()
	{
		__EditorFocusOut_Internal(NativePtr);
	}

	public virtual void EditorFocusIn()
	{
		__EditorFocusIn_Internal(NativePtr);
	}

	public virtual void EditorDestroy()
	{
		__EditorDestroy_Internal(NativePtr);
	}

	public virtual void DoHiddenInGame(bool bValue)
	{
		__DoHiddenInGame_Internal(NativePtr, bValue);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox __GetStreamingBoundsEx_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox __GetStreamingBoundsEx_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox __GetStreamingBoundsEditor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox __GetStreamingBoundsEditor_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EditorTick_Internal(nint @this, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EditorSetActorComponentsTickEnabled_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EditorInit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EditorFocusOut_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EditorFocusIn_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EditorDestroy_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DoHiddenInGame_Internal(nint @this, bool bValue);

	static AKuroEffectActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectActor");
	}

	protected AKuroEffectActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
