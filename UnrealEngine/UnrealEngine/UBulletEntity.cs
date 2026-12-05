#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.BulletEntity")]
[UnrealStructLayout(1424, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1424)]
public class UBulletEntity : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBulletCore.BulletEntity";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Actor;

	internal static int __PropertyOffset_EntityId;

	internal static int __PropertyOffset_ConfigId;

	internal static int __PropertyOffset_BulletContext;

	internal static int __PropertyOffset_CollisionComponent;

	internal static int __PropertyOffset_bNeedDetach;

	internal static int __PropertyOffset_ObstacleTraceSphere;

	internal static int __PropertyOffset_ObstacleTraceBox;

	internal static int __PropertyOffset_ObstacleTraceLine;

	internal static int __PropertyOffset_TickActions;

	private TArray<UBulletActionBase>? _TickActions;

	public unsafe AActor? Actor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_Actor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Actor), value);
		}
	}

	public unsafe int EntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EntityId) = value;
		}
	}

	public unsafe long ConfigId
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_ConfigId);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_ConfigId) = value;
		}
	}

	public unsafe IBulletContext? BulletContext
	{
		get
		{
			return (IBulletContext)BuiltinUtils.GetOrCreateUObjectByNativePointer(*(nint*)(NativePtr + __PropertyOffset_BulletContext));
		}
		set
		{
			*(FScriptInterface*)(NativePtr + __PropertyOffset_BulletContext) = new FScriptInterface(value, value?.InterfaceOffset() ?? 0);
		}
	}

	public unsafe UPrimitiveComponent? CollisionComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrimitiveComponent>((void**)(NativePtr + __PropertyOffset_CollisionComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CollisionComponent), value);
		}
	}

	public unsafe bool bNeedDetach
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bNeedDetach);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bNeedDetach) = value;
		}
	}

	public unsafe UTraceSphereElement? ObstacleTraceSphere
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTraceSphereElement>((void**)(NativePtr + __PropertyOffset_ObstacleTraceSphere));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ObstacleTraceSphere), value);
		}
	}

	public unsafe UTraceBoxElement? ObstacleTraceBox
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTraceBoxElement>((void**)(NativePtr + __PropertyOffset_ObstacleTraceBox));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ObstacleTraceBox), value);
		}
	}

	public unsafe UTraceLineElement? ObstacleTraceLine
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTraceLineElement>((void**)(NativePtr + __PropertyOffset_ObstacleTraceLine));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ObstacleTraceLine), value);
		}
	}

	public TArray<UBulletActionBase> TickActions
	{
		get
		{
			FastCheckIsValid();
			return _TickActions ?? (_TickActions = new TArray<UBulletActionBase>(NativePtr + __PropertyOffset_TickActions, this));
		}
		set
		{
			TickActions.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBulletEntity()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBulletEntity(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void OnObstacleTrace(bool Result, UTraceBaseElement? Element, double Frame, double Index)
	{
		__OnObstacleTrace_Internal(NativePtr, Result, Element?.NativePtr ?? IntPtr.Zero, Frame, Index);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnObstacleTrace_Internal(nint @this, bool Result, nint Element, double Frame, double Index);

	static UBulletEntity()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBulletCore.BulletEntity");
	}

	protected UBulletEntity(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
