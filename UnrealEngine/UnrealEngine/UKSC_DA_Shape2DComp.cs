using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_Shape2DComp")]
[UnrealStructLayout(240, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 240)]
public class UKSC_DA_Shape2DComp : UKSC_DA_SceneComp, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_Shape2DComp";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Size;

	internal static int __PropertyOffset_Pivot;

	internal static int __PropertyOffset_MaterialID;

	public unsafe FVector2D Size
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Size);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Size) = value;
		}
	}

	public unsafe FVector2D Pivot
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Pivot);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Pivot) = value;
		}
	}

	public unsafe int MaterialID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaterialID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaterialID) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DA_Shape2DComp()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DA_Shape2DComp(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DA_Shape2DComp()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_Shape2DComp");
	}

	protected UKSC_DA_Shape2DComp(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
