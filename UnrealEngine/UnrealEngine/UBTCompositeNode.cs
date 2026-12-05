#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BTCompositeNode")]
[UnrealStructLayout(168, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 168)]
public abstract class UBTCompositeNode : UBTNode, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AIModule.BTCompositeNode";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Children;

	private TArray<FBTCompositeChild>? _Children;

	internal static int __PropertyOffset_Services;

	private TArray<UBTService>? _Services;

	internal static int __PropertyOffset_bApplyDecoratorScope;

	internal static byte __PropertyMask_bApplyDecoratorScope;

	internal static int __PropertyOffset_bCanExecuteMulti;

	internal static byte __PropertyMask_bCanExecuteMulti;

	public TArray<FBTCompositeChild> Children
	{
		get
		{
			FastCheckIsValid();
			return _Children ?? (_Children = new TArray<FBTCompositeChild>(NativePtr + __PropertyOffset_Children, this));
		}
		set
		{
			Children.CopyAssign(value);
		}
	}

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

	public unsafe bool bApplyDecoratorScope
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bApplyDecoratorScope) & __PropertyMask_bApplyDecoratorScope) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bApplyDecoratorScope) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bApplyDecoratorScope) & ~__PropertyMask_bApplyDecoratorScope) | (value ? __PropertyMask_bApplyDecoratorScope : 0));
		}
	}

	public unsafe bool bCanExecuteMulti
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanExecuteMulti) & __PropertyMask_bCanExecuteMulti) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanExecuteMulti) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanExecuteMulti) & ~__PropertyMask_bCanExecuteMulti) | (value ? __PropertyMask_bCanExecuteMulti : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UBTCompositeNode()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BTCompositeNode");
	}

	protected UBTCompositeNode()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UBTCompositeNode(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
