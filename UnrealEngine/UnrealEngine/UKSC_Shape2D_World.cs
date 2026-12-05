#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Shape2D_World")]
[UnrealStructLayout(3248, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3248)]
public class UKSC_Shape2D_World : UKSC_World, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Shape2D_World";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ShapeMaterialDataTable;

	internal static int __PropertyOffset_CurrentPlayer;

	internal static int __PropertyOffset_MainPlayer;

	internal static int __PropertyOffset_TeamPlayer;

	internal static int __PropertyOffset_TeamPlayerEntities;

	private TArray<AKSC_Shape2D_Entity_Player>? _TeamPlayerEntities;

	internal static int __PropertyOffset_TeamPlayerEntityIds;

	private TArray<int>? _TeamPlayerEntityIds;

	internal static int __PropertyOffset_TeamPlayerEntityIdsOriginal;

	private TArray<int>? _TeamPlayerEntityIdsOriginal;

	internal static int __PropertyOffset_DA_Shape2D_World;

	internal static int __PropertyOffset_Temp_DA_WorldBounds;

	internal static int __PropertyOffset_DamageHandler_WF;

	public unsafe UDataTable? ShapeMaterialDataTable
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(NativePtr + __PropertyOffset_ShapeMaterialDataTable));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ShapeMaterialDataTable), value);
		}
	}

	public unsafe AKSC_Shape2D_Entity_Player? CurrentPlayer
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AKSC_Shape2D_Entity_Player>((void**)(NativePtr + __PropertyOffset_CurrentPlayer));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CurrentPlayer), value);
		}
	}

	public unsafe AKSC_Shape2D_Entity_Player? MainPlayer
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AKSC_Shape2D_Entity_Player>((void**)(NativePtr + __PropertyOffset_MainPlayer));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MainPlayer), value);
		}
	}

	public unsafe AKSC_Shape2D_Entity_TeamPlayer? TeamPlayer
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AKSC_Shape2D_Entity_TeamPlayer>((void**)(NativePtr + __PropertyOffset_TeamPlayer));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TeamPlayer), value);
		}
	}

	public TArray<AKSC_Shape2D_Entity_Player> TeamPlayerEntities
	{
		get
		{
			FastCheckIsValid();
			return _TeamPlayerEntities ?? (_TeamPlayerEntities = new TArray<AKSC_Shape2D_Entity_Player>(NativePtr + __PropertyOffset_TeamPlayerEntities, this));
		}
		set
		{
			TeamPlayerEntities.CopyAssign(value);
		}
	}

	public TArray<int> TeamPlayerEntityIds
	{
		get
		{
			FastCheckIsValid();
			return _TeamPlayerEntityIds ?? (_TeamPlayerEntityIds = new TArray<int>(NativePtr + __PropertyOffset_TeamPlayerEntityIds, this));
		}
		set
		{
			TeamPlayerEntityIds.CopyAssign(value);
		}
	}

	public TArray<int> TeamPlayerEntityIdsOriginal
	{
		get
		{
			FastCheckIsValid();
			return _TeamPlayerEntityIdsOriginal ?? (_TeamPlayerEntityIdsOriginal = new TArray<int>(NativePtr + __PropertyOffset_TeamPlayerEntityIdsOriginal, this));
		}
		set
		{
			TeamPlayerEntityIdsOriginal.CopyAssign(value);
		}
	}

	public unsafe UKSC_DA_Shape2D_World? DA_Shape2D_World
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DA_Shape2D_World>((void**)(NativePtr + __PropertyOffset_DA_Shape2D_World));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DA_Shape2D_World), value);
		}
	}

	public unsafe UKSC_DA_WorldBounds? Temp_DA_WorldBounds
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DA_WorldBounds>((void**)(NativePtr + __PropertyOffset_Temp_DA_WorldBounds));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Temp_DA_WorldBounds), value);
		}
	}

	public unsafe UKSC_DamageHandler_WF? DamageHandler_WF
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DamageHandler_WF>((void**)(NativePtr + __PropertyOffset_DamageHandler_WF));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DamageHandler_WF), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_Shape2D_World()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_Shape2D_World(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetWorldOrigin(in FVectorDouble NewOrigin)
	{
		__SetWorldOrigin_Internal(NativePtr, in NewOrigin);
	}

	public void SetVictory()
	{
		__SetVictory_Internal(NativePtr);
	}

	public void SetShapeMaterialDT(UDataTable? DataTable)
	{
		__SetShapeMaterialDT_Internal(NativePtr, DataTable?.NativePtr ?? IntPtr.Zero);
	}

	public void SetShape2DWorldDA(UKSC_DA_Shape2D_World? DA_ShapeWorld)
	{
		__SetShape2DWorldDA_Internal(NativePtr, DA_ShapeWorld?.NativePtr ?? IntPtr.Zero);
	}

	public void SetGameEnd()
	{
		__SetGameEnd_Internal(NativePtr);
	}

	public void ReviveTeam()
	{
		__ReviveTeam_Internal(NativePtr);
	}

	public void RebuildWorldBounds(UKSC_DA_WorldBounds? DA_WorldBounds)
	{
		__RebuildWorldBounds_Internal(NativePtr, DA_WorldBounds?.NativePtr ?? IntPtr.Zero);
	}

	public void InitTeamPlayerEntityIds(in TArray<int>? PlayerEntityIds)
	{
		__InitTeamPlayerEntityIds_Internal(NativePtr, (PlayerEntityIds ?? new TArray<int>()).NativePtr);
	}

	public void GetDamageTotalInfo(ref TArray<FKSC_Shape2D_DamageTotalInfo>? OutInfos)
	{
		__GetDamageTotalInfo_Internal(NativePtr, (OutInfos ?? new TArray<FKSC_Shape2D_DamageTotalInfo>()).NativePtr);
	}

	public void GetDamageInfo(ref TMap<int, int>? OutInfos)
	{
		__GetDamageInfo_Internal(NativePtr, (OutInfos ?? new TMap<int, int>()).NativeMapPtr);
	}

	public void ClearDamageTotalInfo()
	{
		__ClearDamageTotalInfo_Internal(NativePtr);
	}

	public void ClearDamageInfo()
	{
		__ClearDamageInfo_Internal(NativePtr);
	}

	public void AssignWorldUpdateOnce(in FOnWorldUpdateOnce? InDelegate)
	{
		__AssignWorldUpdateOnce_Internal(NativePtr, InDelegate?.NativePtr ?? 0);
	}

	public void AssignTeamAllDead(in FOnTeamAllDead? InDelegate)
	{
		__AssignTeamAllDead_Internal(NativePtr, InDelegate?.NativePtr ?? 0);
	}

	public void AssignRelaunchPlayer(in FOnRelaunchPlayer? InDelegate)
	{
		__AssignRelaunchPlayer_Internal(NativePtr, InDelegate?.NativePtr ?? 0);
	}

	public void AddDamageEffectData(int DamageId, in FKSC_Shape2D_DamageEffect? Data)
	{
		__AddDamageEffectData_Internal(NativePtr, DamageId, (Data ?? new FKSC_Shape2D_DamageEffect()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldOrigin_Internal(nint @this, in FVectorDouble NewOrigin);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVictory_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShapeMaterialDT_Internal(nint @this, nint DataTable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShape2DWorldDA_Internal(nint @this, nint DA_ShapeWorld);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGameEnd_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReviveTeam_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RebuildWorldBounds_Internal(nint @this, nint DA_WorldBounds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitTeamPlayerEntityIds_Internal(nint @this, nint PlayerEntityIds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetDamageTotalInfo_Internal(nint @this, nint OutInfos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetDamageInfo_Internal(nint @this, nint OutInfos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearDamageTotalInfo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearDamageInfo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignWorldUpdateOnce_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignTeamAllDead_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignRelaunchPlayer_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddDamageEffectData_Internal(nint @this, int DamageId, nint Data);

	static UKSC_Shape2D_World()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Shape2D_World");
	}

	protected UKSC_Shape2D_World(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
