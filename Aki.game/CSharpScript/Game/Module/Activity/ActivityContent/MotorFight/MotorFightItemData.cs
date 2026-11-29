using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightItemData
{
	private MotorFightItem Config;

	private bool IsUnLockInternal;

	public int? Count;

	public bool IsUnLock
	{
		get
		{
			if (!IsUnLockInternal)
			{
				return Count.HasValue;
			}
			return true;
		}
		set
		{
			IsUnLockInternal = value;
		}
	}

	public bool HasItemRedDot
	{
		get
		{
			if (!IsUnLock)
			{
				return false;
			}
			HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MotorFightItemClicked);
			if (player == null || !player.Contains(Id))
			{
				return true;
			}
			return false;
		}
	}

	public int Id => Config.Id;

	public string Name => Config.Name;

	public string Desc => Config.Desc;

	public string[] DescParams => Config.DescParam();

	public int Type => Config.Type;

	public int Quality => Config.Quality;

	public string Icon => Config.Icon;

	public string BigIcon => Config.IconBig;

	public int ConditionId => Config.UnlockCondition;

	public MotorFightItemData(MotorFightItem config, int? count = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		Count = count;
	}

	public void ReadItemRedDot()
	{
		if (IsUnLock)
		{
			HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MotorFightItemClicked);
			if (player != null)
			{
				player.Add(Id);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorFightItemClicked, player);
			}
			else
			{
				HashSet<int> value = new HashSet<int> { Id };
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorFightItemClicked, value);
			}
		}
	}
}
