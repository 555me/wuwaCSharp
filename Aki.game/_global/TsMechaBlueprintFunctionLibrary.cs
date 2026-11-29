using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMechaBlueprintFunctionLibrary.TsMechaBlueprintFunctionLibrary_C")]
public class TsMechaBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetMechaByPlayer_FunctionParams
	{
		[FieldOffset(0)]
		public int playerId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetMechaDriverByPlayer_FunctionParams
	{
		[FieldOffset(0)]
		public int playerId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __MechaGoBattle_FunctionParams
	{
		[FieldOffset(0)]
		public long mechaCreatureId;

		[FieldOffset(8)]
		public bool forceInheritTransform;

		[FieldOffset(9)]
		public bool useGoBattleSkill;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __MechaGoDown_FunctionParams
	{
		[FieldOffset(0)]
		public long mechaCreatureId;

		[FieldOffset(8)]
		public bool forceInheritTransform;

		[FieldOffset(9)]
		public bool useGoBattleSkill;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __MechaGoDownWithCooperative_FunctionParams
	{
		[FieldOffset(0)]
		public long mechaCreatureId;

		[FieldOffset(8)]
		public bool forceInheritTransform;

		[FieldOffset(9)]
		public bool useGoBattleSkill;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __CooperativeMechaGoDown_FunctionParams
	{
		[FieldOffset(0)]
		public long mechaCreatureId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __FindMechaFromTeam_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAllMechasInTeam_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetDriverByMecha_FunctionParams
	{
		[FieldOffset(0)]
		public long mechaCreatureId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __RequestMechaGoDown_FunctionParams
	{
		[FieldOffset(0)]
		public long mechaCreatureId;

		[FieldOffset(8)]
		public bool forceInheritTransform;

		[FieldOffset(9)]
		public bool useGoBattleSkill;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __RequestMechaGoBattle_FunctionParams
	{
		[FieldOffset(0)]
		public long mechaCreatureId;

		[FieldOffset(8)]
		public bool forceInheritTransform;

		[FieldOffset(9)]
		public bool useGoBattleSkill;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetMechaDynamicStuntSkillId_FunctionParams
	{
		[FieldOffset(0)]
		public int mechaDynamicStuntType;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsMechaStuntShortPress_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMechaBlueprintFunctionLibrary.TsMechaBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static long GetMechaByPlayer(int playerId)
	{
		return CharacterUtils.GetPlayerMecha((playerId == 0) ? CreatureModel.Instance.GetPlayerId() : playerId)?.CreatureDataId ?? 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static long GetMechaDriverByPlayer(int playerId)
	{
		return CharacterUtils.GetMechaDriver((playerId == 0) ? ((int?)null) : new int?(playerId));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void MechaGoBattle(long mechaCreatureId, bool forceInheritTransform, bool useGoBattleSkill)
	{
		CooperationController.Instance.TryCooperate(mechaCreatureId, new CooperationParams
		{
			Source = ECooperationActionSource.MechaCommonSkill,
			ForceInheritTransform = forceInheritTransform,
			UseGoBattleSkill = useGoBattleSkill
		});
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static long MechaGoDown(long mechaCreatureId, bool forceInheritTransform, bool useGoBattleSkill)
	{
		EntityHandle? entity = CreatureModel.Instance.GetEntity(mechaCreatureId);
		object obj;
		if (entity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<MechaPerformComponent>() : null);
		}
		long? num = ((MechaPerformComponent)obj)?.GetDriver();
		if (!num.HasValue || num.Value == 0L)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲退场:未找到驾驶员信息,尝试寻找队伍中第一个可用角色", new ReadOnlySpan<(string, object)>(("mecha CreatureId", (object)mechaCreatureId)));
			num = SceneTeamModel.Instance.FindFirstItemCanGoBattle();
		}
		if (!num.HasValue || num.Value == 0L)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲退场:未找到驾驶员信息, 队伍中无可用角色", new ReadOnlySpan<(string, object)>(("mecha CreatureId", (object)mechaCreatureId)));
			return 0L;
		}
		CooperationController.Instance.TryCooperate(num.Value, new CooperationParams
		{
			Source = ECooperationActionSource.MechaCommonSkill,
			ForceInheritTransform = forceInheritTransform,
			UseGoBattleSkill = useGoBattleSkill
		});
		return num.Value;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static long MechaGoDownWithCooperative(long mechaCreatureId, bool forceInheritTransform, bool useGoBattleSkill)
	{
		EntityHandle? entity = CreatureModel.Instance.GetEntity(mechaCreatureId);
		object obj;
		if (entity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<MechaPerformComponent>() : null);
		}
		long? num = ((MechaPerformComponent)obj)?.GetDriver();
		if (!num.HasValue || num.Value == 0L)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲退场:未找到驾驶员信息,尝试寻找队伍中第一个可用角色", new ReadOnlySpan<(string, object)>(("mecha CreatureId", (object)mechaCreatureId)));
			num = SceneTeamModel.Instance.FindFirstItemCanGoBattle();
		}
		if (!num.HasValue || num.Value == 0L)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲退场:未找到驾驶员信息, 队伍中无可用角色", new ReadOnlySpan<(string, object)>(("mecha CreatureId", (object)mechaCreatureId)));
			return 0L;
		}
		CooperationController.Instance.TryCooperate(num.Value, new CooperationParams
		{
			Source = ECooperationActionSource.MechaCommonSkill,
			ForceInheritTransform = forceInheritTransform,
			UseGoBattleSkill = useGoBattleSkill,
			ShouldAiPossess = true
		});
		return num.Value;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void CooperativeMechaGoDown(long mechaCreatureId)
	{
		CooperationController.Instance.TryGoDownOnly(mechaCreatureId, new CooperationParams
		{
			Source = ECooperationActionSource.MechaCommonSkill
		});
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static long FindMechaFromTeam()
	{
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true))
		{
			if (teamItem.IsMecha())
			{
				return teamItem.GetCreatureDataId();
			}
		}
		return 0L;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<long> GetAllMechasInTeam()
	{
		List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems();
		List<long> list = new List<long>();
		foreach (SceneTeamItem item in teamItems)
		{
			if (item.IsMecha())
			{
				list.Add(item.GetCreatureDataId());
			}
		}
		TArray<long> val = new TArray<long>();
		WorldGlobal.ToUeInt64Array(list, val);
		return val;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static long GetDriverByMecha(long mechaCreatureId)
	{
		EntityHandle entity = CreatureModel.Instance.GetEntity(mechaCreatureId);
		if (entity == null || !entity.Valid)
		{
			return 0L;
		}
		WorldEntity? entity2 = entity.Entity;
		return (((entity2 != null) ? ((Entity)entity2).GetComponent<MechaPerformComponent>() : null)?.GetDriver()).GetValueOrDefault();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static long RequestMechaGoDown(long mechaCreatureId, bool forceInheritTransform, bool useGoBattleSkill)
	{
		EntityHandle? entity = CreatureModel.Instance.GetEntity(mechaCreatureId);
		object obj;
		if (entity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<MechaPerformComponent>() : null);
		}
		long? num = ((MechaPerformComponent)obj)?.GetDriver();
		if (!num.HasValue || num.Value == 0L)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲退场:未找到驾驶员信息,尝试寻找队伍中第一个可用角色", new ReadOnlySpan<(string, object)>(("mecha CreatureId", (object)mechaCreatureId)));
			num = SceneTeamModel.Instance.FindFirstItemCanGoBattle();
		}
		if (!num.HasValue || num.Value == 0L)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲退场:未找到驾驶员信息, 队伍中无可用角色", new ReadOnlySpan<(string, object)>(("mecha CreatureId", (object)mechaCreatureId)));
			return 0L;
		}
		SceneTeamController.Instance.RequestChangeRole(num.Value, new RequestChangeRoleParams
		{
			FilterSameRole = true,
			GoDownWaitSkillEnd = true,
			ForceInheritTransform = forceInheritTransform,
			MechaDriverPoly = EMechaDriverUpdatePoly.Clear,
			AiPossessWhenGoDown = false,
			CanUseGoBattleSkill = useGoBattleSkill
		});
		return num.Value;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void RequestMechaGoBattle(long mechaCreatureId, bool forceInheritTransform, bool useGoBattleSkill)
	{
		SceneTeamController.Instance.RequestChangeRole(mechaCreatureId, new RequestChangeRoleParams
		{
			FilterSameRole = true,
			GoDownWaitSkillEnd = true,
			ForceInheritTransform = forceInheritTransform,
			MechaDriverPoly = EMechaDriverUpdatePoly.UseGoDown,
			AiPossessWhenGoDown = false,
			CanUseGoBattleSkill = useGoBattleSkill
		});
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetMechaDynamicStuntSkillId(int mechaDynamicStuntType)
	{
		int modelEquipped = MechaSystemModel.Instance.GetDiyData().GetModelEquipped();
		return MechaSystemModel.Instance.GetMechaData(modelEquipped).GetEquippedDynamicStuntSkillId(mechaDynamicStuntType);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsMechaStuntShortPress(float time)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		foreach (OpenAndCloseViewHotKey item in ViewHotKeyConfig.Instance.GetOpenAndCloseViewHotKeyConfigListByActionName("机甲特技") ?? Array.Empty<OpenAndCloseViewHotKey>())
		{
			OpenAndCloseViewHotKey current = item;
			int pressTriggerTime = current.PressTriggerTime;
			if (pressTriggerTime != 0)
			{
				return time * 1000f < (float)pressTriggerTime;
			}
		}
		return false;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMechaBlueprintFunctionLibrary.TsMechaBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsMechaBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsMechaBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsMechaBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_GetMechaByPlayer_Implementation(__GetMechaByPlayer_FunctionParams* __Params)
	{
		__Params->__Result = GetMechaByPlayer(__Params->playerId);
	}

	protected unsafe static void __CPPCALL_GetMechaDriverByPlayer_Implementation(__GetMechaDriverByPlayer_FunctionParams* __Params)
	{
		__Params->__Result = GetMechaDriverByPlayer(__Params->playerId);
	}

	protected unsafe static void __CPPCALL_MechaGoBattle_Implementation(__MechaGoBattle_FunctionParams* __Params)
	{
		MechaGoBattle(__Params->mechaCreatureId, __Params->forceInheritTransform, __Params->useGoBattleSkill);
	}

	protected unsafe static void __CPPCALL_MechaGoDown_Implementation(__MechaGoDown_FunctionParams* __Params)
	{
		__Params->__Result = MechaGoDown(__Params->mechaCreatureId, __Params->forceInheritTransform, __Params->useGoBattleSkill);
	}

	protected unsafe static void __CPPCALL_MechaGoDownWithCooperative_Implementation(__MechaGoDownWithCooperative_FunctionParams* __Params)
	{
		__Params->__Result = MechaGoDownWithCooperative(__Params->mechaCreatureId, __Params->forceInheritTransform, __Params->useGoBattleSkill);
	}

	protected unsafe static void __CPPCALL_CooperativeMechaGoDown_Implementation(__CooperativeMechaGoDown_FunctionParams* __Params)
	{
		CooperativeMechaGoDown(__Params->mechaCreatureId);
	}

	protected unsafe static void __CPPCALL_FindMechaFromTeam_Implementation(__FindMechaFromTeam_FunctionParams* __Params)
	{
		__Params->__Result = FindMechaFromTeam();
	}

	protected unsafe static void __CPPCALL_GetAllMechasInTeam_Implementation(__GetAllMechasInTeam_FunctionParams* __Params)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TArray<long> allMechasInTeam = GetAllMechasInTeam();
		if (allMechasInTeam != null)
		{
			((UnrealProxyObject)allMechasInTeam).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_GetDriverByMecha_Implementation(__GetDriverByMecha_FunctionParams* __Params)
	{
		__Params->__Result = GetDriverByMecha(__Params->mechaCreatureId);
	}

	protected unsafe static void __CPPCALL_RequestMechaGoDown_Implementation(__RequestMechaGoDown_FunctionParams* __Params)
	{
		__Params->__Result = RequestMechaGoDown(__Params->mechaCreatureId, __Params->forceInheritTransform, __Params->useGoBattleSkill);
	}

	protected unsafe static void __CPPCALL_RequestMechaGoBattle_Implementation(__RequestMechaGoBattle_FunctionParams* __Params)
	{
		RequestMechaGoBattle(__Params->mechaCreatureId, __Params->forceInheritTransform, __Params->useGoBattleSkill);
	}

	protected unsafe static void __CPPCALL_GetMechaDynamicStuntSkillId_Implementation(__GetMechaDynamicStuntSkillId_FunctionParams* __Params)
	{
		__Params->__Result = GetMechaDynamicStuntSkillId(__Params->mechaDynamicStuntType);
	}

	protected unsafe static void __CPPCALL_IsMechaStuntShortPress_Implementation(__IsMechaStuntShortPress_FunctionParams* __Params)
	{
		__Params->__Result = IsMechaStuntShortPress(__Params->time);
	}
}
