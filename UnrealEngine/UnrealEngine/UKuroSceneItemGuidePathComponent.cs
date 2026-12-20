using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroSceneItemGuidePathComponent")]
[UnrealStructLayout(288, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 288)]
public class UKuroSceneItemGuidePathComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroComponent.KuroSceneItemGuidePathComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_HasFinishTag;

	internal static int __PropertyOffset_HasActiveTag;

	internal static int __PropertyOffset_NiagaraComponent;

	public unsafe bool HasFinishTag
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HasFinishTag);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HasFinishTag) = value;
		}
	}

	public unsafe bool HasActiveTag
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HasActiveTag);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HasActiveTag) = value;
		}
	}

	public unsafe UNiagaraComponent? NiagaraComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(NativePtr + __PropertyOffset_NiagaraComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSceneItemGuidePathComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSceneItemGuidePathComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StartTick(FLinearColor Normal, FLinearColor ChangeCoefficient, FLinearColor Finish, FName ParameterName, float TotalCountDown, float CurCountDown)
	{
		__StartTick_Internal(NativePtr, Normal, ChangeCoefficient, Finish, ParameterName, TotalCountDown, CurCountDown);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartTick_Internal(nint @this, FLinearColor Normal, FLinearColor ChangeCoefficient, FLinearColor Finish, FName ParameterName, float TotalCountDown, float CurCountDown);

	static UKuroSceneItemGuidePathComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroSceneItemGuidePathComponent");
	}

	protected UKuroSceneItemGuidePathComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
