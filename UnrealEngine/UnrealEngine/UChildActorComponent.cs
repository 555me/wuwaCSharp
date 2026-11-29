using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.ChildActorComponent")]
[UnrealStructLayout(640, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 640)]
public class UChildActorComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.ChildActorComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ChildActorClass;

	internal static int __PropertyOffset_ChildActor;

	internal static int __PropertyOffset_ChildActorTemplate;

	public unsafe TSubclassOf<AActor> ChildActorClass
	{
		get
		{
			return *(TSubclassOf<AActor>*)(NativePtr + __PropertyOffset_ChildActorClass);
		}
		set
		{
			*(TSubclassOf<AActor>*)(NativePtr + __PropertyOffset_ChildActorClass) = value;
		}
	}

	public unsafe AActor? ChildActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_ChildActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ChildActor), value);
		}
	}

	public unsafe AActor? ChildActorTemplate
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_ChildActorTemplate));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ChildActorTemplate), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UChildActorComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UChildActorComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetChildActorClass(TSubclassOf<AActor> InClass)
	{
		__SetChildActorClass_Internal(NativePtr, InClass._NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetChildActorClass_Internal(nint @this, nint InClass);

	static UChildActorComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.ChildActorComponent");
	}

	protected UChildActorComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
