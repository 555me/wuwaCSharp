#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplayUI.DamageBatchView")]
[UnrealStructLayout(320, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 320)]
public class UDamageBatchView : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplayUI.DamageBatchView";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RootActor;

	internal static int __PropertyOffset_TextList;

	private TArray<UUIText>? _TextList;

	internal static int __PropertyOffset_TextUvModifierList;

	private TArray<UUITextAdditionalUVModifier>? _TextUvModifierList;

	internal static int __PropertyOffset_DynamicBatch;

	internal static int __PropertyOffset_AnchorItem;

	internal static int __PropertyOffset_UnusedSimpleDamageViewInfoList;

	private TArray<USimpleDamageViewInfo>? _UnusedSimpleDamageViewInfoList;

	internal static int __PropertyOffset_SimpleDamageViewInfoList;

	private TArray<USimpleDamageViewInfo>? _SimpleDamageViewInfoList;

	internal static int __PropertyOffset_PendingBakeViewInfo;

	public unsafe AUIBaseActor? RootActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AUIBaseActor>((void**)(NativePtr + __PropertyOffset_RootActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RootActor), value);
		}
	}

	public TArray<UUIText> TextList
	{
		get
		{
			FastCheckIsValid();
			return _TextList ?? (_TextList = new TArray<UUIText>(NativePtr + __PropertyOffset_TextList, this));
		}
		set
		{
			TextList.CopyAssign(value);
		}
	}

	public TArray<UUITextAdditionalUVModifier> TextUvModifierList
	{
		get
		{
			FastCheckIsValid();
			return _TextUvModifierList ?? (_TextUvModifierList = new TArray<UUITextAdditionalUVModifier>(NativePtr + __PropertyOffset_TextUvModifierList, this));
		}
		set
		{
			TextUvModifierList.CopyAssign(value);
		}
	}

	public unsafe UUIDynamicBatchMesh? DynamicBatch
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIDynamicBatchMesh>((void**)(NativePtr + __PropertyOffset_DynamicBatch));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DynamicBatch), value);
		}
	}

	public unsafe UUIItem? AnchorItem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIItem>((void**)(NativePtr + __PropertyOffset_AnchorItem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AnchorItem), value);
		}
	}

	public TArray<USimpleDamageViewInfo> UnusedSimpleDamageViewInfoList
	{
		get
		{
			FastCheckIsValid();
			return _UnusedSimpleDamageViewInfoList ?? (_UnusedSimpleDamageViewInfoList = new TArray<USimpleDamageViewInfo>(NativePtr + __PropertyOffset_UnusedSimpleDamageViewInfoList, this));
		}
		set
		{
			UnusedSimpleDamageViewInfoList.CopyAssign(value);
		}
	}

	public TArray<USimpleDamageViewInfo> SimpleDamageViewInfoList
	{
		get
		{
			FastCheckIsValid();
			return _SimpleDamageViewInfoList ?? (_SimpleDamageViewInfoList = new TArray<USimpleDamageViewInfo>(NativePtr + __PropertyOffset_SimpleDamageViewInfoList, this));
		}
		set
		{
			SimpleDamageViewInfoList.CopyAssign(value);
		}
	}

	public unsafe USimpleDamageViewInfo? PendingBakeViewInfo
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USimpleDamageViewInfo>((void**)(NativePtr + __PropertyOffset_PendingBakeViewInfo));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PendingBakeViewInfo), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDamageBatchView()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDamageBatchView(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void OnPendingTextGeometryReady()
	{
		__OnPendingTextGeometryReady_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPendingTextGeometryReady_Internal(nint @this);

	static UDamageBatchView()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplayUI.DamageBatchView");
	}

	protected UDamageBatchView(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
