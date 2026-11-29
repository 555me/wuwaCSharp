#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BTTaskNode")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public abstract class UBTTaskNode : UBTNode, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AIModule.BTTaskNode";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Services;

	private TArray<UBTService>? _Services;

	internal static int __PropertyOffset_bIgnoreRestartSelf;

	internal static byte __PropertyMask_bIgnoreRestartSelf;

	public TArray<UBTService> Services
	{
		get
		{
			FastCheckIsValid();
			return _Services ?? (_Services = new TArray<UBTService>(NativePtr + __PropertyOffset_Services, this));
		}
		set
		{
			Services.CopyAssign(value);
		}
	}

	public unsafe bool bIgnoreRestartSelf
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreRestartSelf) & __PropertyMask_bIgnoreRestartSelf) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreRestartSelf) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreRestartSelf) & ~__PropertyMask_bIgnoreRestartSelf) | (value ? __PropertyMask_bIgnoreRestartSelf : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UBTTaskNode()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BTTaskNode");
	}

	protected UBTTaskNode()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UBTTaskNode(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
