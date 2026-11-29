using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroEditorTickActor")]
[UnrealStructLayout(1440, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1440)]
public class AKuroEditorTickActor : AKuroGameBudgetBlueprintActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroEditorTickActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bEditorTickBySelected;

	internal static int __PropertyOffset_bSetActorComponentTickEnabledByFocus;

	internal static int __PropertyOffset_KuroEditorTickActorId;

	internal static int __PropertyOffset_bSyncFolderPathToAttachChildren;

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

	public unsafe int KuroEditorTickActorId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_KuroEditorTickActorId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_KuroEditorTickActorId) = value;
		}
	}

	public unsafe bool bSyncFolderPathToAttachChildren
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSyncFolderPathToAttachChildren);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSyncFolderPathToAttachChildren) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroEditorTickActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroEditorTickActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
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

	static AKuroEditorTickActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroEditorTickActor");
	}

	protected AKuroEditorTickActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
