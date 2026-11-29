using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Prepare;

public class DartsDartItem : LoopScrollMediumItemGrid<DartsDartDisplayData>
{
	private DartsDartDisplayData? DartData;

	private Func<int, bool>? IsEquippedCallback;

	private Action<int>? SelectCallback;

	protected override void OnRefresh(DartsDartDisplayData data, bool isSelected, int gridIndex)
	{
		DartData = data;
		Apply(new PropMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.RelatedItemId,
			IconPath = data.IconPath,
			QualityId = data.QualityId,
			BottomTextId = data.NameTextId,
			IsCheckTick = (IsEquippedCallback?.Invoke(data.DartItemId) ?? false),
			IsLockVisible = !data.IsUnlocked,
			IsDisable = !data.IsUnlocked,
			IsNewVisible = data.IsNew,
			IsNewOverRedDot = true
		});
		SetSelected(isSelected, bForce: true);
	}

	protected override void OnExtendToggleClicked()
	{
		if (DartData != null)
		{
			SelectCallback?.Invoke(DartData.DartItemId);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	public void SetIsEquippedCallback(Func<int, bool> callback)
	{
		IsEquippedCallback = callback;
	}

	public void SetSelectCallback(Action<int> callback)
	{
		SelectCallback = callback;
	}

	public override object GetKey(DartsDartDisplayData data, int gridIndex)
	{
		return data.DartItemId;
	}
}
