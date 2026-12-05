using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.MingSu;

public class MingSuInstance
{
	public readonly int DragonPoolId;

	protected int DragonPoolState;

	protected int DragonPoolLevel;

	protected int HadCoreCount;

	protected ItemDict[]? DropItemList;

	protected readonly Nullable DragonPoolConfig;

	public MingSuInstance(int id)
	{
		DragonPoolId = id;
		DragonPoolConfig = ConfigDragonPoolById.GetConfig(DragonPoolId, true);
		DragonPoolState = 0;
		DragonPoolLevel = 0;
		HadCoreCount = 0;
	}

	public virtual void SetDragonPoolLevel(int level)
	{
		DragonPoolLevel = level;
	}

	public int GetDragonPoolLevel()
	{
		return DragonPoolLevel;
	}

	public void SetDragonPoolState(int finishedLevel)
	{
		int dragonPoolMaxLevel = GetDragonPoolMaxLevel();
		DragonPoolState = ((finishedLevel < dragonPoolMaxLevel) ? 1 : 2);
	}

	public int GetDragonPoolState()
	{
		return DragonPoolState;
	}

	public void SetHadCoreCount(int count)
	{
		HadCoreCount = count;
	}

	public int GetHadCoreCount()
	{
		return HadCoreCount;
	}

	public int GetDragonPoolMaxLevel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DragonPool value = DragonPoolConfig.Value;
		return value.GetGoalArray().Length;
	}

	public int GetNeedCoreCount(int level)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DragonPool value = DragonPoolConfig.Value;
		int[] goalArray = value.GetGoalArray();
		if (level >= goalArray.Length)
		{
			return 0;
		}
		return goalArray[level];
	}

	public bool IsMaxLevel()
	{
		return GetDragonPoolLevel() >= GetDragonPoolMaxLevel();
	}

	public int[] GetGoalList()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DragonPool value = DragonPoolConfig.Value;
		return value.GetGoalArray();
	}

	public int GetRewardId(int level)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DragonPool value = DragonPoolConfig.Value;
		return value.GetDropIdsArray()[level];
	}

	public int GetCoreId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DragonPool value = DragonPoolConfig.Value;
		return value.CoreId;
	}

	public virtual void SetLevelGainList(int levelGain)
	{
	}

	public void SetDropItemList(ItemDict[] items)
	{
		DropItemList = items;
	}

	public ItemDict[]? GetDropItemList()
	{
		return DropItemList;
	}
}
