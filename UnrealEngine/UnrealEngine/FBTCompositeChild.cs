#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BTCompositeChild")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FBTCompositeChild : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/AIModule.BTCompositeChild";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ChildComposite;

	internal static int __PropertyOffset_ChildTask;

	internal static int __PropertyOffset_Decorators;

	private TArray<UBTDecorator>? _Decorators;

	public unsafe UBTCompositeNode? ChildComposite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBTCompositeNode>((void**)(NativePtr + __PropertyOffset_ChildComposite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ChildComposite), value);
		}
	}

	public unsafe UBTTaskNode? ChildTask
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBTTaskNode>((void**)(NativePtr + __PropertyOffset_ChildTask));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ChildTask), value);
		}
	}

	public TArray<UBTDecorator> Decorators
	{
		get
		{
			FastCheckIsValid();
			return _Decorators ?? (_Decorators = new TArray<UBTDecorator>(NativePtr + __PropertyOffset_Decorators, MemoryOwner ?? this));
		}
		set
		{
			Decorators.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/AIModule.BTCompositeChild", ref _ScriptStructPtr);
	}

	public FBTCompositeChild()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FBTCompositeChild(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBTCompositeChild(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FBTCompositeChild(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FBTCompositeChild(Pointer, MemoryOwner);
	}
}
