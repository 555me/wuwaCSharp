using System;
using System.Text;
using Aki.Config;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBdBuffData
{
	public int Id;

	public int Level;

	public TrapDefenseBdGroup Config;

	public TrapDefenseBdBuff BdBuffConfig;

	public bool IsShowStrengthen;

	public bool IsActive;

	public bool IsUnlock;

	public int MaxLevel;

	public static TrapDefenseBdBuffData Create(TrapDefenseBdGroup config)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseBdBuffData trapDefenseBdBuffData = new TrapDefenseBdBuffData(config.Id);
		trapDefenseBdBuffData.Init(config);
		return trapDefenseBdBuffData;
	}

	private TrapDefenseBdBuffData(int id)
	{
		Id = id;
		Level = 1;
		MaxLevel = 1;
	}

	private void Init(TrapDefenseBdGroup config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		MaxLevel = TrapDefenseConfig.Instance.GetBdBuffListByGroupId(config.Id).Count;
		UpdateBdBuffConfig();
	}

	private void UpdateBdBuffConfig()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		int level = Level;
		int id = Config.Id;
		TrapDefenseBdBuff bdBuffConfig = BdBuffConfig;
		BdBuffConfig = TrapDefenseConfig.Instance.GetBdBuffByLevelAndGroup(level, id) ?? bdBuffConfig;
	}

	public void SetLevel(int level)
	{
		if (Level != level && level >= 1 && level <= MaxLevel)
		{
			Level = level;
			UpdateBdBuffConfig();
		}
	}

	public void SetActive(bool active)
	{
		IsActive = active;
	}

	public void SetUnlock(bool unlock)
	{
		IsUnlock = unlock;
	}

	public int GetActiveBdProgressNum()
	{
		if (!IsActive)
		{
			return 0;
		}
		return BdBuffConfig.Level;
	}

	public bool IsStrengthenFinish()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return IsStrengthen(BdBuffConfig);
	}

	public bool IsCanStrengthen()
	{
		return MaxLevel > 1;
	}

	public bool IsStrengthen(TrapDefenseBdBuff config)
	{
		return config.Level > 1;
	}

	public TrapDefenseBdData GetBelongBdData()
	{
		int belongBd = Config.BelongBd;
		return TrapDefenseModel.Instance.RougeModeData.BdDataMap[belongBd];
	}

	public void SetIsShowStrengthen(bool show)
	{
		IsShowStrengthen = show;
	}

	public TrapDefenseBdBuff GetStrengthenConfig()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (IsStrengthenFinish())
		{
			return BdBuffConfig;
		}
		if (!IsCanStrengthen())
		{
			return BdBuffConfig;
		}
		Nullable bdBuffByLevelAndGroup = TrapDefenseConfig.Instance.GetBdBuffByLevelAndGroup(Level + 1, Config.Id);
		if (bdBuffByLevelAndGroup.HasValue)
		{
			return bdBuffByLevelAndGroup.Value;
		}
		return BdBuffConfig;
	}

	public TrapDefenseBdBuff GetStrengthenBeforeConfig()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (IsStrengthenFinish())
		{
			Nullable bdBuffByLevelAndGroup = TrapDefenseConfig.Instance.GetBdBuffByLevelAndGroup(1, Config.Id);
			if (bdBuffByLevelAndGroup.HasValue)
			{
				return bdBuffByLevelAndGroup.Value;
			}
		}
		return BdBuffConfig;
	}

	public TrapDefenseBdBuff GetShowBdBuffConfig(bool? isInst = null)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (isInst.HasValue && isInst.Value)
		{
			return BdBuffConfig;
		}
		if (IsShowStrengthen)
		{
			return GetStrengthenConfig();
		}
		return GetStrengthenBeforeConfig();
	}

	public bool IsCanSwitchStrengthen(bool? isInst = null)
	{
		if (isInst.HasValue && isInst.Value)
		{
			return false;
		}
		if (!IsCanStrengthen())
		{
			return false;
		}
		return IsUnlock;
	}

	public void ActiveAddBuff()
	{
		if (IsActive)
		{
			SetLevel(2);
		}
		else
		{
			SetActive(active: true);
		}
	}

	public string GetShowActorLabelStr()
	{
		int id = Id;
		int quality = Config.Quality;
		int id2 = BdBuffConfig.Id;
		int level = BdBuffConfig.Level;
		bool isActive = IsActive;
		bool isUnlock = IsUnlock;
		int maxLevel = MaxLevel;
		return new StringBuilder().Append("BdBuff_").Append(id).Append("_Bid-")
			.Append(id2)
			.Append("_Quality-")
			.Append(quality)
			.Append("_Lv-")
			.Append(level)
			.Append("_Active-")
			.Append(isActive)
			.Append("_Unlock-")
			.Append(isUnlock)
			.Append("_MaxLv-")
			.Append(maxLevel)
			.ToString();
	}
}
