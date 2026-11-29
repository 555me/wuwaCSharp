using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportBulletData.SExportBulletData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportBulletData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportBulletData.SExportBulletData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TemplateId;

	internal static int __PropertyOffset_BulletId;

	internal static int __PropertyOffset_BuffIdsToAttacker;

	private TArray<long>? _BuffIdsToAttacker;

	internal static int __PropertyOffset_BuffIdsToVictim;

	private TArray<long>? _BuffIdsToVictim;

	internal static int __PropertyOffset_BuffIdsEnergyRecovery;

	private TArray<long>? _BuffIdsEnergyRecovery;

	internal static int __PropertyOffset_BuffIdsToRoleInGame;

	private TArray<long>? _BuffIdsToRoleInGame;

	internal static int __PropertyOffset_BuffIdsApplyToVictim;

	private TArray<long>? _BuffIdsApplyToVictim;

	internal static int __PropertyOffset_HitCountLimit;

	internal static int __PropertyOffset_DamageId;

	internal static int __PropertyOffset_ChildrenBullet;

	private TArray<SExportBulletDataChildren>? _ChildrenBullet;

	internal static int __PropertyOffset_AssetPath;

	internal static int __PropertyOffset_DtType;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_RandomBornLocation;

	internal static int __PropertyOffset_RandomSpeedDir;

	internal static int __PropertyOffset_MultiDamageIds;

	private TArray<long>? _MultiDamageIds;

	internal static int __PropertyOffset_VictimTimeDilation;

	internal static int __PropertyOffset_VictimTimeScaleDuration;

	internal static int __PropertyOffset_VictimTimeScalePriority;

	internal static int __PropertyOffset_AtkTimeDilation;

	internal static int __PropertyOffset_AtkTimeScaleDuration;

	internal static int __PropertyOffset_AtkTimeScalePriority;

	internal static int __PropertyOffset_BulletTagIds;

	private TArray<int>? _BulletTagIds;

	internal static int __PropertyOffset_GameplayData;

	private TArray<SExportGameplayData>? _GameplayData;

	public unsafe int TemplateId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TemplateId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TemplateId) = value;
		}
	}

	public unsafe long BulletId
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletId);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletId) = value;
		}
	}

	public TArray<long> BuffIdsToAttacker
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BuffIdsToAttacker ?? (_BuffIdsToAttacker = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIdsToAttacker, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(BuffIdsToAttacker, value);
		}
	}

	public TArray<long> BuffIdsToVictim
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BuffIdsToVictim ?? (_BuffIdsToVictim = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIdsToVictim, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(BuffIdsToVictim, value);
		}
	}

	public TArray<long> BuffIdsEnergyRecovery
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BuffIdsEnergyRecovery ?? (_BuffIdsEnergyRecovery = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIdsEnergyRecovery, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(BuffIdsEnergyRecovery, value);
		}
	}

	public TArray<long> BuffIdsToRoleInGame
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BuffIdsToRoleInGame ?? (_BuffIdsToRoleInGame = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIdsToRoleInGame, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(BuffIdsToRoleInGame, value);
		}
	}

	public TArray<long> BuffIdsApplyToVictim
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BuffIdsApplyToVictim ?? (_BuffIdsApplyToVictim = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIdsApplyToVictim, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(BuffIdsApplyToVictim, value);
		}
	}

	public unsafe int HitCountLimit
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitCountLimit);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitCountLimit) = value;
		}
	}

	public unsafe long DamageId
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_DamageId);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_DamageId) = value;
		}
	}

	public TArray<SExportBulletDataChildren> ChildrenBullet
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ChildrenBullet ?? (_ChildrenBullet = new TArray<SExportBulletDataChildren>(((UnrealObject)this).NativePtr + __PropertyOffset_ChildrenBullet, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SExportBulletDataChildren>(ChildrenBullet, value);
		}
	}

	public unsafe FName AssetPath
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPath));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPath), value);
		}
	}

	public unsafe int DtType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DtType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DtType) = value;
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe FVector RandomBornLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomBornLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomBornLocation), value);
		}
	}

	public unsafe FVector RandomSpeedDir
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomSpeedDir));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomSpeedDir), value);
		}
	}

	public TArray<long> MultiDamageIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MultiDamageIds ?? (_MultiDamageIds = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_MultiDamageIds, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(MultiDamageIds, value);
		}
	}

	public unsafe float VictimTimeDilation
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VictimTimeDilation);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VictimTimeDilation) = value;
		}
	}

	public unsafe float VictimTimeScaleDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VictimTimeScaleDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VictimTimeScaleDuration) = value;
		}
	}

	public unsafe int VictimTimeScalePriority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_VictimTimeScalePriority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_VictimTimeScalePriority) = value;
		}
	}

	public unsafe float AtkTimeDilation
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AtkTimeDilation);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AtkTimeDilation) = value;
		}
	}

	public unsafe float AtkTimeScaleDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AtkTimeScaleDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AtkTimeScaleDuration) = value;
		}
	}

	public unsafe int AtkTimeScalePriority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AtkTimeScalePriority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AtkTimeScalePriority) = value;
		}
	}

	public TArray<int> BulletTagIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BulletTagIds ?? (_BulletTagIds = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_BulletTagIds, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(BulletTagIds, value);
		}
	}

	public TArray<SExportGameplayData> GameplayData
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _GameplayData ?? (_GameplayData = new TArray<SExportGameplayData>(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayData, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SExportGameplayData>(GameplayData, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportBulletData.SExportBulletData", ref _ScriptStructPtr));
	}

	public SExportBulletData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportBulletData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportBulletData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportBulletData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportBulletData(Pointer, MemoryOwner);
	}
}
