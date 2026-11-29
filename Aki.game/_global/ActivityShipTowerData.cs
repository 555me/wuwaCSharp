using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

public class ActivityShipTowerData : ActivityBaseData
{
	protected override void OnInit(ActivityData data)
	{
		ServerStorageUtil.OverrideLocalNumberToServerNumber(ELocalStoragePlayerKey.ShipTowerSeason, (EClientStorageSystemIdType)14);
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!HasNewCycle())
		{
			return ShipTowerModel.Instance.IsCanReceiveAward();
		}
		return true;
	}

	public bool HasNewCycle()
	{
		int curSeason = ShipTowerModel.Instance.CurSeason;
		if (curSeason <= 0)
		{
			return false;
		}
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)14) as ServerStorageNumber).Get().GetValueOrDefault() < curSeason;
	}

	protected override bool GetExDataFinishShowState()
	{
		return ShipTowerModel.Instance.IsRewardAllReceived;
	}
}
