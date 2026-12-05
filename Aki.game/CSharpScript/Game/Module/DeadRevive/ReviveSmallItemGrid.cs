namespace CSharpScript.Game.Module.DeadRevive;

public class ReviveSmallItemGrid : SmallItemGrid
{
	public int? ItemId;

	private TimerHandle? Timer;

	private int RemainCdTime = -1;

	private int TotalCdTime = 1;

	public void Refresh(int itemId, int itemCount)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		ItemId = itemId;
		int num = (int)BuffItemModel.Instance.GetBuffItemRemainCdTime(itemId);
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = itemId,
			ItemConfigId = itemId,
			BottomText = ((itemCount > 0) ? $"{itemCount}" : ""),
			CoolDownTime = num
		};
		Apply(parameters);
		RemainCdTime = num;
		TotalCdTime = (int)BuffItemModel.Instance.GetBuffItemTotalCdTime(ItemId.Value);
		if (Timer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(Timer);
		}
		Timer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnCoolDownRefresh, 20f, 1f, (Stat)null, (string)null, true);
	}

	public void RefreshCoolDown()
	{
		double buffItemRemainCdTime = BuffItemModel.Instance.GetBuffItemRemainCdTime(ItemId.Value);
		SetCoolDown((float)buffItemRemainCdTime, TotalCdTime);
	}

	private void OnCoolDownRefresh(float _)
	{
		if (RemainCdTime <= 0)
		{
			if (Timer != null)
			{
				TimerSystem.GameplayTimeInstance.Remove(Timer);
			}
			Timer = null;
		}
		else
		{
			RefreshCoolDown();
			RemainCdTime = RemainCdTime;
		}
	}

	protected void OnDestroyed()
	{
		ItemId = null;
		if (Timer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(Timer);
		}
		Timer = null;
		RemainCdTime = -1;
		TotalCdTime = 1;
	}
}
