using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_CompBase")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public abstract class UKSC_DA_CompBase : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_CompBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RuntimeClass;

	public unsafe TSubclassOf<UKSC_CompBase> RuntimeClass
	{
		get
		{
			return *(TSubclassOf<UKSC_CompBase>*)(NativePtr + __PropertyOffset_RuntimeClass);
		}
		set
		{
			*(TSubclassOf<UKSC_CompBase>*)(NativePtr + __PropertyOffset_RuntimeClass) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UKSC_DA_CompBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_CompBase");
	}

	protected UKSC_DA_CompBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UKSC_DA_CompBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
