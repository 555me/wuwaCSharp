using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportKuroBulletData.SExportKuroBulletData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportKuroBulletData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportKuroBulletData.SExportKuroBulletData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TemplateId;

	internal static int __PropertyOffset_BulletId;

	internal static int __PropertyOffset_DestroyOnHitCharacter;

	internal static int __PropertyOffset_DestroyOnHitObstacle;

	internal static int __PropertyOffset_BuffIdsToAttacker;

	private TArray<long>? _BuffIdsToAttacker;

	internal static int __PropertyOffset_BuffIdsToVictim;

	private TArray<long>? _BuffIdsToVictim;

	internal static int __PropertyOffset_HitCountLimit;

	internal static int __PropertyOffset_DamageId;

	internal static int __PropertyOffset_ChildrenBullet;

	private TArray<SExportBulletDataChildren>? _ChildrenBullet;

	internal static int __PropertyOffset_AssetPath;

	internal static int __PropertyOffset_DtType;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_RandomBornLocation;

	internal static int __PropertyOffset_RandomSpeedDir;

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

	public unsafe bool DestroyOnHitCharacter
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyOnHitCharacter);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyOnHitCharacter) = value;
		}
	}

	public unsafe bool DestroyOnHitObstacle
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyOnHitObstacle);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyOnHitObstacle) = value;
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

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportKuroBulletData.SExportKuroBulletData", ref _ScriptStructPtr));
	}

	public SExportKuroBulletData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportKuroBulletData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportKuroBulletData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportKuroBulletData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportKuroBulletData(Pointer, MemoryOwner);
	}
}
