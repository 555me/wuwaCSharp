using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.World.Model;

public class WorldDebugModel : ModelBase
{
	public const int FIGHTING_AOI_WEAPON_MAX_COUNT = 4;

	public const int FIGHTING_AOI_ROLE_MAX_COUNT = 4;

	public const int FIGHTING_AOI_SUMMON_MAX_COUNT = 4;

	public const int FIGHTING_AOI_VISION_MAX_COUNT = 4;

	public const int FIGHTING_AOI_NPC_MONSTER_MAX_COUNT = 50;

	public const int FIGHTING_TOTAL_MAX_COUINT = 97;

	public const int AOI_WEAPON_MAX_COUNT = 6;

	public const int AOI_ROLE_MAX_COUNT = 4;

	public const int AOI_SUMMON_MAX_COUNT = 4;

	public const int AOI_VISION_MAX_COUNT = 4;

	public const int AOI_NPC_MONSTER_MAX_COUNT = 50;

	public const int TOTAL_MAX_COUINT = 95;

	private bool EnableDebugInternal = true;

	public readonly HashSet<EntityHandle> AoiTotalSet = new HashSet<EntityHandle>();

	public readonly HashSet<EntityHandle> AoiSummonSet = new HashSet<EntityHandle>();

	public readonly HashSet<EntityHandle> AoiVisionSet = new HashSet<EntityHandle>();

	public readonly HashSet<EntityHandle> AoiMonsterSet = new HashSet<EntityHandle>();

	public readonly HashSet<EntityHandle> AoiNpcSet = new HashSet<EntityHandle>();

	public readonly HashSet<EntityHandle> AoiRoleSet = new HashSet<EntityHandle>();

	private static WorldDebugModel? _Instance;

	public bool EnableDebug
	{
		get
		{
			return EnableDebugInternal;
		}
		set
		{
			EnableDebugInternal = value;
		}
	}

	public static WorldDebugModel Instance => _Instance;

	public void AddSummonEntity(EntityHandle entity)
	{
		if (!(!entity))
		{
			AoiSummonSet.Add(entity);
			AoiTotalSet.Add(entity);
		}
	}

	public void AddVisionEntity(EntityHandle entity)
	{
		if (!(!entity))
		{
			AoiVisionSet.Add(entity);
			AoiTotalSet.Add(entity);
		}
	}

	public void AddMonsterEntity(EntityHandle entity)
	{
		if (!(!entity))
		{
			AoiMonsterSet.Add(entity);
			AoiTotalSet.Add(entity);
		}
	}

	public void AddNpcEntity(EntityHandle entity)
	{
		if (!(!entity))
		{
			AoiNpcSet.Add(entity);
			AoiTotalSet.Add(entity);
		}
	}

	public void AddRoleEntity(EntityHandle entity)
	{
		if (!(!entity))
		{
			AoiRoleSet.Add(entity);
			AoiTotalSet.Add(entity);
		}
	}

	public void RemoveSummonEntity(EntityHandle entity)
	{
		if (!(!entity))
		{
			AoiSummonSet.Remove(entity);
			AoiTotalSet.Remove(entity);
		}
	}

	public void AddEntity(EEntityType entityType, EntityHandle entity)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (!entity)
		{
			return;
		}
		switch ((int)entityType)
		{
		case 0:
			AddRoleEntity(entity);
			return;
		case 2:
			AddMonsterEntity(entity);
			return;
		case 1:
			AddNpcEntity(entity);
			return;
		}
		if ((int)entityType == 7)
		{
			AddVisionEntity(entity);
		}
	}

	public void RemoveEntity(EEntityType entityType, EntityHandle handle)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (!handle)
		{
			return;
		}
		switch ((int)entityType)
		{
		case 0:
			AoiRoleSet.Remove(handle);
			AoiTotalSet.Remove(handle);
			return;
		case 2:
			AoiMonsterSet.Remove(handle);
			AoiTotalSet.Remove(handle);
			return;
		case 1:
			AoiNpcSet.Remove(handle);
			AoiTotalSet.Remove(handle);
			return;
		}
		if ((int)entityType == 7)
		{
			AoiVisionSet.Remove(handle);
			AoiTotalSet.Remove(handle);
		}
	}

	protected override bool OnLeaveLevel()
	{
		if (!UKuroStaticLibrary.IsEditor((UObject)(object)GlobalData.World))
		{
			return true;
		}
		if (!EnableDebug)
		{
			return true;
		}
		AoiTotalSet.Clear();
		AoiSummonSet.Clear();
		AoiVisionSet.Clear();
		AoiMonsterSet.Clear();
		AoiNpcSet.Clear();
		AoiRoleSet.Clear();
		return true;
	}

	public static WorldDebugModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new WorldDebugModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WorldDebugModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
