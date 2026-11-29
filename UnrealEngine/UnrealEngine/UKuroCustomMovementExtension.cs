using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KuroCustomMovementExtension")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public abstract class UKuroCustomMovementExtension : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.KuroCustomMovementExtension";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaxIterationTime;

	internal static int __PropertyOffset_MaxIterationCount;

	internal static int __PropertyOffset_MovementComponent;

	public unsafe float MaxIterationTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxIterationTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxIterationTime) = value;
		}
	}

	public unsafe int MaxIterationCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxIterationCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxIterationCount) = value;
		}
	}

	public unsafe UCharacterMovementComponent? MovementComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCharacterMovementComponent>((void**)(NativePtr + __PropertyOffset_MovementComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MovementComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UKuroCustomMovementExtension()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.KuroCustomMovementExtension");
	}

	protected UKuroCustomMovementExtension()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UKuroCustomMovementExtension(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
