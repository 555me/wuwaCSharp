using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoItemData
{
	private readonly KurotatoItem Config;

	private bool IsUnLockInternal;

	private readonly int ActivityId;

	public bool IsUnLock
	{
		get
		{
			return IsUnLockInternal;
		}
		set
		{
			IsUnLockInternal = value;
		}
	}

	public bool HasRedDot
	{
		get
		{
			if (!IsUnLock || ConditionId == 0)
			{
				return false;
			}
			return ActivityModel.Instance.GetActivityCacheData(ActivityId, 0, 3, Id, 0) == 0;
		}
	}

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoItem config = Config;
			return config.Id;
		}
	}

	public string Name
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoItem config = Config;
			return config.Name;
		}
	}

	public string Desc
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoItem config = Config;
			return config.Desc;
		}
	}

	public string[] DescParam
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			KurotatoItem config = Config;
			int descParamsLength = config.DescParamsLength;
			string[] array = new string[descParamsLength];
			for (int i = 0; i < descParamsLength; i++)
			{
				int num = i;
				config = Config;
				array[num] = config.DescParams(i);
			}
			return array;
		}
	}

	public int ConditionId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoItem config = Config;
			return config.UnlockConditionId;
		}
	}

	public int Quality
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoItem config = Config;
			return config.Quality;
		}
	}

	public KurotatoItemData(KurotatoItem config, int activityId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		ActivityId = activityId;
	}

	public void ReadRedDot(bool emitEvent = true)
	{
		if (IsUnLock && HasRedDot)
		{
			ActivityModel.Instance.SaveActivityData(ActivityId, 3, Id, 0, 1);
			if (emitEvent)
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
				EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoWeaponAndPropRedDot);
			}
		}
	}
}
