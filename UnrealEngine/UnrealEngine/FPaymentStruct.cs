using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSDK.PaymentStruct")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FPaymentStruct : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSDK.PaymentStruct";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_OrderId;

	internal static int __PropertyOffset_PaymentType;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_ExtraInfo;

	public unsafe string OrderId
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_OrderId));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_OrderId), value);
		}
	}

	public unsafe EPaymentType PaymentType
	{
		get
		{
			return *(EPaymentType*)(NativePtr + __PropertyOffset_PaymentType);
		}
		set
		{
			*(EPaymentType*)(NativePtr + __PropertyOffset_PaymentType) = value;
		}
	}

	public unsafe string Type
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Type));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Type), value);
		}
	}

	public unsafe string ExtraInfo
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ExtraInfo));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ExtraInfo), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSDK.PaymentStruct", ref _ScriptStructPtr);
	}

	public FPaymentStruct()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FPaymentStruct(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPaymentStruct(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FPaymentStruct(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FPaymentStruct(Pointer, MemoryOwner);
	}
}
