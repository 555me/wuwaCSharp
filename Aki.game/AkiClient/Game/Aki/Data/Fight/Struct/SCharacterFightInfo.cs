using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SCharacterFightInfo.SCharacterFightInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCharacterFightInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SCharacterFightInfo.SCharacterFightInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SkillDataTable;

	internal static int __PropertyOffset_BulletDataTable;

	internal static int __PropertyOffset_PartHitEffect;

	internal static int __PropertyOffset_HitEffectTable;

	internal static int __PropertyOffset_SkillDataTableMap;

	private TMap<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>>? _SkillDataTableMap;

	internal static int __PropertyOffset_BulletDataTableMap;

	private TMap<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>>? _BulletDataTableMap;

	internal static int __PropertyOffset_HitEffectTableMap;

	private TMap<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>>? _HitEffectTableMap;

	internal static int __PropertyOffset_BpInputMap;

	private TMap<TEnumAsByte<ECharacterLoadType>, FSoftClassPath>? _BpInputMap;

	internal static int __PropertyOffset_LinkCharacter;

	internal static int __PropertyOffset_CustomParamTable;

	internal static int __PropertyOffset_MorphModelInfoMap;

	private TMap<TEnumAsByte<EMorphType>, SCharacterMorphInfo>? _MorphModelInfoMap;

	internal static int __PropertyOffset_KuroBulletDataTable;

	internal static int __PropertyOffset_IsDarkTide;

	public TSoftObjectPtr<UDataTable> SkillDataTable
	{
		get
		{
			return new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillDataTable, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SkillDataTable, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UDataTable> BulletDataTable
	{
		get
		{
			return new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_BulletDataTable, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BulletDataTable, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UPrimaryDataAsset> PartHitEffect
	{
		get
		{
			return new TSoftObjectPtr<UPrimaryDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_PartHitEffect, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_PartHitEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UDataTable> HitEffectTable
	{
		get
		{
			return new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_HitEffectTable, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_HitEffectTable, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TMap<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>> SkillDataTableMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillDataTableMap ?? (_SkillDataTableMap = new TMap<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillDataTableMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>>(SkillDataTableMap, value);
		}
	}

	public TMap<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>> BulletDataTableMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BulletDataTableMap ?? (_BulletDataTableMap = new TMap<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>>(((UnrealObject)this).NativePtr + __PropertyOffset_BulletDataTableMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>>(BulletDataTableMap, value);
		}
	}

	public TMap<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>> HitEffectTableMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HitEffectTableMap ?? (_HitEffectTableMap = new TMap<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>>(((UnrealObject)this).NativePtr + __PropertyOffset_HitEffectTableMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>>(HitEffectTableMap, value);
		}
	}

	public TMap<TEnumAsByte<ECharacterLoadType>, FSoftClassPath> BpInputMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BpInputMap ?? (_BpInputMap = new TMap<TEnumAsByte<ECharacterLoadType>, FSoftClassPath>(((UnrealObject)this).NativePtr + __PropertyOffset_BpInputMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<ECharacterLoadType>, FSoftClassPath>(BpInputMap, value);
		}
	}

	public TSoftClassPtr<TsBaseCharacter> LinkCharacter
	{
		get
		{
			return new TSoftClassPtr<TsBaseCharacter>(((UnrealObject)this).NativePtr + __PropertyOffset_LinkCharacter, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_LinkCharacter, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UDataTable> CustomParamTable
	{
		get
		{
			return new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomParamTable, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CustomParamTable, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TMap<TEnumAsByte<EMorphType>, SCharacterMorphInfo> MorphModelInfoMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MorphModelInfoMap ?? (_MorphModelInfoMap = new TMap<TEnumAsByte<EMorphType>, SCharacterMorphInfo>(((UnrealObject)this).NativePtr + __PropertyOffset_MorphModelInfoMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EMorphType>, SCharacterMorphInfo>(MorphModelInfoMap, value);
		}
	}

	public TSoftObjectPtr<UDataTable> KuroBulletDataTable
	{
		get
		{
			return new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_KuroBulletDataTable, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_KuroBulletDataTable, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool IsDarkTide
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDarkTide);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDarkTide) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SCharacterFightInfo.SCharacterFightInfo", ref _ScriptStructPtr));
	}

	public SCharacterFightInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCharacterFightInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCharacterFightInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterFightInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterFightInfo(Pointer, MemoryOwner);
	}
}
