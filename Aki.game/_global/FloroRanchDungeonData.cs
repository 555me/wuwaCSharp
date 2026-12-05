using System.Collections.Generic;
using Aki.Config;

public class FloroRanchDungeonData
{
	private readonly FloroRanchIns Config;

	private readonly List<FloroRanchSubDungeonData> SubDungeonDataList = new List<FloroRanchSubDungeonData>();

	private bool IsUnLockInternal;

	private int ConditionIdInternal;

	public bool IsUnLock => IsUnLockInternal;

	public int ConditionId
	{
		get
		{
			return ConditionIdInternal;
		}
		set
		{
			ConditionIdInternal = value;
		}
	}

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchIns config = Config;
			return config.Id;
		}
	}

	public int SortId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchIns config = Config;
			return config.SortId;
		}
	}

	public int DelayTime
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchIns config = Config;
			return config.DelayTime;
		}
	}

	public bool IsDifficulty
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchIns config = Config;
			return config.Difficulty == 1;
		}
	}

	public string RomeNumIcon
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchIns config = Config;
			return config.RomeIconPath;
		}
	}

	public bool HasRedDot
	{
		get
		{
			if (!IsUnLock)
			{
				return false;
			}
			foreach (FloroRanchSubDungeonData subDungeonData in SubDungeonDataList)
			{
				if (subDungeonData.HasRedDot)
				{
					return true;
				}
			}
			return false;
		}
	}

	public FloroRanchDungeonData(FloroRanchIns config)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void PushSubDungeonData(FloroRanchSubDungeonData subDungeonData)
	{
		SubDungeonDataList.Add(subDungeonData);
	}

	public void UpdateUnLockState(bool isUnLock)
	{
		IsUnLockInternal = isUnLock;
		foreach (FloroRanchSubDungeonData subDungeonData in SubDungeonDataList)
		{
			subDungeonData.IsInstanceUnlock = true;
		}
	}

	public string GetDungeonName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchIns config = Config;
		return config.Name;
	}

	public List<FloroRanchSubDungeonData> GetSubDungeonData()
	{
		return SubDungeonDataList;
	}

	public FloroRanchSubDungeonData GetLatestSubDungeonData()
	{
		FloroRanchSubDungeonData result = SubDungeonDataList[0];
		foreach (FloroRanchSubDungeonData subDungeonData in SubDungeonDataList)
		{
			if (subDungeonData.IsUnLock)
			{
				result = subDungeonData;
				continue;
			}
			return result;
		}
		return result;
	}
}
