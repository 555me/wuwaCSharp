using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.UI;

[UnrealObjectPath("/Game/Aki/Data/Fight/UI/SSpecialEnergyBar.SSpecialEnergyBar")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSpecialEnergyBar : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/UI/SSpecialEnergyBar.SSpecialEnergyBar";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_PrefabType;

	internal static int __PropertyOffset_ExtraType;

	internal static int __PropertyOffset_SlotNum;

	internal static int __PropertyOffset_ExtraFloatParams;

	private TArray<float>? _ExtraFloatParams;

	internal static int __PropertyOffset_PrefabPath;

	internal static int __PropertyOffset_AttributeId;

	internal static int __PropertyOffset_MaxAttributeId;

	internal static int __PropertyOffset_BuffId;

	internal static int __PropertyOffset_TagEnergyBarIdMap;

	private TMap<FGameplayTag, int>? _TagEnergyBarIdMap;

	internal static int __PropertyOffset_EffectColor;

	internal static int __PropertyOffset_PointColor;

	internal static int __PropertyOffset_TexturePath;

	internal static int __PropertyOffset_EnableTexturePath;

	internal static int __PropertyOffset_FrontTexturePath;

	internal static int __PropertyOffset_NiagaraList;

	private TArray<TSoftObjectPtr<UNiagaraSystem>>? _NiagaraList;

	internal static int __PropertyOffset_KeyEnableNiagaraIndex;

	internal static int __PropertyOffset_KeyType;

	internal static int __PropertyOffset_DisableKeyOnPercent;

	internal static int __PropertyOffset_KeyEnableTag;

	internal static int __PropertyOffset_KeyInfoList;

	private TArray<SSpecialEnergyBarKey>? _KeyInfoList;

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe TEnumAsByte<ESpecialEnergyBarPrefabType> PrefabType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESpecialEnergyBarPrefabType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrefabType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrefabType), value);
		}
	}

	public unsafe int ExtraType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraType) = value;
		}
	}

	public unsafe int SlotNum
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlotNum);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlotNum) = value;
		}
	}

	public TArray<float> ExtraFloatParams
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ExtraFloatParams ?? (_ExtraFloatParams = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraFloatParams, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(ExtraFloatParams, value);
		}
	}

	public TSoftObjectPtr<UPrefabAsset> PrefabPath
	{
		get
		{
			return new TSoftObjectPtr<UPrefabAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_PrefabPath, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_PrefabPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe int AttributeId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttributeId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttributeId) = value;
		}
	}

	public unsafe int MaxAttributeId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxAttributeId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxAttributeId) = value;
		}
	}

	public unsafe long BuffId
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffId);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffId) = value;
		}
	}

	public TMap<FGameplayTag, int> TagEnergyBarIdMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TagEnergyBarIdMap ?? (_TagEnergyBarIdMap = new TMap<FGameplayTag, int>(((UnrealObject)this).NativePtr + __PropertyOffset_TagEnergyBarIdMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, int>(TagEnergyBarIdMap, value);
		}
	}

	public unsafe string EffectColor
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectColor));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectColor), value);
		}
	}

	public unsafe string PointColor
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointColor));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointColor), value);
		}
	}

	public TSoftObjectPtr<UTexture2D> TexturePath
	{
		get
		{
			return new TSoftObjectPtr<UTexture2D>(((UnrealObject)this).NativePtr + __PropertyOffset_TexturePath, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_TexturePath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UTexture2D> EnableTexturePath
	{
		get
		{
			return new TSoftObjectPtr<UTexture2D>(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTexturePath, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTexturePath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UTexture2D> FrontTexturePath
	{
		get
		{
			return new TSoftObjectPtr<UTexture2D>(((UnrealObject)this).NativePtr + __PropertyOffset_FrontTexturePath, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_FrontTexturePath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TArray<TSoftObjectPtr<UNiagaraSystem>> NiagaraList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NiagaraList ?? (_NiagaraList = new TArray<TSoftObjectPtr<UNiagaraSystem>>(((UnrealObject)this).NativePtr + __PropertyOffset_NiagaraList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TSoftObjectPtr<UNiagaraSystem>>(NiagaraList, value);
		}
	}

	public unsafe int KeyEnableNiagaraIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyEnableNiagaraIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyEnableNiagaraIndex) = value;
		}
	}

	public unsafe int KeyType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyType) = value;
		}
	}

	public unsafe int DisableKeyOnPercent
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableKeyOnPercent);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableKeyOnPercent) = value;
		}
	}

	public unsafe FGameplayTag KeyEnableTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyEnableTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyEnableTag), value);
		}
	}

	public TArray<SSpecialEnergyBarKey> KeyInfoList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _KeyInfoList ?? (_KeyInfoList = new TArray<SSpecialEnergyBarKey>(((UnrealObject)this).NativePtr + __PropertyOffset_KeyInfoList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSpecialEnergyBarKey>(KeyInfoList, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/UI/SSpecialEnergyBar.SSpecialEnergyBar", ref _ScriptStructPtr));
	}

	public SSpecialEnergyBar()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSpecialEnergyBar(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSpecialEnergyBar(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSpecialEnergyBar(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSpecialEnergyBar(Pointer, MemoryOwner);
	}
}
