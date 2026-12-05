using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUINiagaraComponent")]
[UnrealStructLayout(2544, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2544)]
public class ULGUINiagaraComponent : UNiagaraComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUINiagaraComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_IsUIDrawCallVisible;

	internal static int __PropertyOffset_IsSupportWorldSpace;

	public unsafe bool IsUIDrawCallVisible
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsUIDrawCallVisible);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsUIDrawCallVisible) = value;
		}
	}

	public unsafe bool IsSupportWorldSpace
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsSupportWorldSpace);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsSupportWorldSpace) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUINiagaraComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUINiagaraComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULGUINiagaraComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUINiagaraComponent");
	}

	protected ULGUINiagaraComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
