#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.ProductData")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 144)]
public class FProductData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.ProductData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_id;

	internal static int __PropertyOffset_type;

	internal static int __PropertyOffset_price;

	internal static int __PropertyOffset_displayPrice;

	private FText? _displayPrice;

	internal static int __PropertyOffset_description;

	private FText? _description;

	internal static int __PropertyOffset_displayName;

	private FText? _displayName;

	internal static int __PropertyOffset_label;

	private FText? _label;

	internal static int __PropertyOffset_endData;

	private FDateTime? _endData;

	public unsafe string id
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_id));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_id), value);
		}
	}

	public unsafe string type
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_type));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_type), value);
		}
	}

	public unsafe int price
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_price);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_price) = value;
		}
	}

	public unsafe FText displayPrice
	{
		get
		{
			FastCheckIsValid();
			return _displayPrice ?? (_displayPrice = new FText(NativePtr + __PropertyOffset_displayPrice, MemoryOwner ?? this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_displayPrice), (void*)value.NativePtr);
		}
	}

	public unsafe FText description
	{
		get
		{
			FastCheckIsValid();
			return _description ?? (_description = new FText(NativePtr + __PropertyOffset_description, MemoryOwner ?? this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_description), (void*)value.NativePtr);
		}
	}

	public unsafe FText displayName
	{
		get
		{
			FastCheckIsValid();
			return _displayName ?? (_displayName = new FText(NativePtr + __PropertyOffset_displayName, MemoryOwner ?? this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_displayName), (void*)value.NativePtr);
		}
	}

	public unsafe FText label
	{
		get
		{
			FastCheckIsValid();
			return _label ?? (_label = new FText(NativePtr + __PropertyOffset_label, MemoryOwner ?? this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_label), (void*)value.NativePtr);
		}
	}

	public FDateTime endData
	{
		get
		{
			FastCheckIsValid();
			return _endData ?? (_endData = new FDateTime(NativePtr + __PropertyOffset_endData, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FDateTime.StaticStruct(), NativePtr + __PropertyOffset_endData, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.ProductData", ref _ScriptStructPtr);
	}

	public FProductData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FProductData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FProductData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FProductData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FProductData(Pointer, MemoryOwner);
	}
}
