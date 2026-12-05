using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class RoleLevelUpCostMediumItemGrid : LoopScrollMediumItemGrid<ISelectedData>
{
	protected override void OnRefresh(ISelectedData data, bool isSelected, int gridIndex)
	{
		int selectedCount = data.SelectedCount;
		int count = data.Count;
		string bottomText = ((data.Count == 0) ? "0" : $"{selectedCount}/{count}");
		PropMediumItemGrid parameters = new PropMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.ItemId,
			ReduceButtonInfo = new LongPressButton
			{
				IsVisible = (selectedCount > 0),
				LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
			},
			BottomText = bottomText
		};
		Apply(parameters);
	}

	public UUIItem GetUiItemForGuide()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? itemGridExtendToggle = GetItemGridExtendToggle();
		UActorComponent obj = ((itemGridExtendToggle != null) ? ((UActorComponent)itemGridExtendToggle).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		return (UUIItem)(object)((obj is UUIItem) ? obj : null);
	}
}
