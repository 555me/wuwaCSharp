using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Brush")]
[UnrealStructLayout(1104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1104)]
public class ABrush : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Brush";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BrushColor;

	internal static int __PropertyOffset_PolyFlags;

	internal static int __PropertyOffset_bColored;

	internal static byte __PropertyMask_bColored;

	internal static int __PropertyOffset_bSolidWhenSelected;

	internal static byte __PropertyMask_bSolidWhenSelected;

	internal static int __PropertyOffset_bPlaceableFromClassBrowser;

	internal static byte __PropertyMask_bPlaceableFromClassBrowser;

	internal static int __PropertyOffset_bNotForClientOrServer;

	internal static byte __PropertyMask_bNotForClientOrServer;

	internal static int __PropertyOffset_BrushComponent;

	internal static int __PropertyOffset_bInManipulation;

	internal static byte __PropertyMask_bInManipulation;

	public unsafe FColor BrushColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_BrushColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_BrushColor) = value;
		}
	}

	public unsafe int PolyFlags
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PolyFlags);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PolyFlags) = value;
		}
	}

	public unsafe bool bColored
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bColored) & __PropertyMask_bColored) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bColored) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bColored) & ~__PropertyMask_bColored) | (value ? __PropertyMask_bColored : 0));
		}
	}

	public unsafe bool bSolidWhenSelected
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSolidWhenSelected) & __PropertyMask_bSolidWhenSelected) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSolidWhenSelected) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSolidWhenSelected) & ~__PropertyMask_bSolidWhenSelected) | (value ? __PropertyMask_bSolidWhenSelected : 0));
		}
	}

	public unsafe bool bPlaceableFromClassBrowser
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPlaceableFromClassBrowser) & __PropertyMask_bPlaceableFromClassBrowser) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPlaceableFromClassBrowser) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPlaceableFromClassBrowser) & ~__PropertyMask_bPlaceableFromClassBrowser) | (value ? __PropertyMask_bPlaceableFromClassBrowser : 0));
		}
	}

	public unsafe bool bNotForClientOrServer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNotForClientOrServer) & __PropertyMask_bNotForClientOrServer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNotForClientOrServer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNotForClientOrServer) & ~__PropertyMask_bNotForClientOrServer) | (value ? __PropertyMask_bNotForClientOrServer : 0));
		}
	}

	public unsafe UBrushComponent? BrushComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBrushComponent>((void**)(NativePtr + __PropertyOffset_BrushComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BrushComponent), value);
		}
	}

	public unsafe bool bInManipulation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInManipulation) & __PropertyMask_bInManipulation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInManipulation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInManipulation) & ~__PropertyMask_bInManipulation) | (value ? __PropertyMask_bInManipulation : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ABrush()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ABrush(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ABrush()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Brush");
	}

	protected ABrush(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
