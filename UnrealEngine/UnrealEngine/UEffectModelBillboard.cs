using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelBillboard")]
[UnrealStructLayout(168, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 168)]
public class UEffectModelBillboard : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelBillboard";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_IsUpdateEveryFrame;

	internal static int __PropertyOffset_IsFixSize;

	internal static int __PropertyOffset_ScaleSize;

	internal static int __PropertyOffset_MaxDistance;

	internal static int __PropertyOffset_MinSize;

	public unsafe bool IsUpdateEveryFrame
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsUpdateEveryFrame);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsUpdateEveryFrame) = value;
		}
	}

	public unsafe bool IsFixSize
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsFixSize);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsFixSize) = value;
		}
	}

	public unsafe float ScaleSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScaleSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScaleSize) = value;
		}
	}

	public unsafe float MaxDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDistance) = value;
		}
	}

	public unsafe float MinSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinSize) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelBillboard()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelBillboard(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelBillboard()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelBillboard");
	}

	protected UEffectModelBillboard(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
