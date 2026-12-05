using CSharpScript.Game.Module.Item;

public class RecoveryRewardItem : LoopScrollSmallItemGrid<DangoAbyssDefine.IRecoveryRewardData>
{
	protected override void OnRefresh(DangoAbyssDefine.IRecoveryRewardData data, bool isSelected, int gridIndex)
	{
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = data.ItemId,
			BottomText = data.Count.ToString()
		};
		Apply(parameters);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		DangoAbyssDefine.IRecoveryRewardData recoveryRewardData = Data as DangoAbyssDefine.IRecoveryRewardData;
		ItemController.Instance.OpenItemTipsByItemId(recoveryRewardData.ItemId);
	}
}
