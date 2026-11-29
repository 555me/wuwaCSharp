using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeItemGridProxy : SyncGridProxyAbstract<ComposeItemGridData>
{
	private readonly ComposeMediumItemGridInner InnerGrid = new ComposeMediumItemGridInner();

	public ComposeItemGridData? CurrentData;

	protected override void OnStart()
	{
		InnerGrid.SetUseFixedAsync(bUseFixedAsync: true);
		InnerGrid.Initialize((AActor?)(object)RootActor);
		InnerGrid.SetToggleInteractive(state: true);
		InnerGrid.BindOnExtendToggleStateChanged(OnToggleStateChanged);
	}

	private void OnToggleStateChanged(MediumItemGridExtendCallback callbackParameter)
	{
		CurrentData?.OnToggleStateChanged?.Invoke(callbackParameter);
	}

	public override void Refresh(ComposeItemGridData data)
	{
		CurrentData = data;
		bool isSelected = data.IsSelectedProvider?.Invoke(GridIndex) ?? false;
		InnerGrid.RefreshByBaseItemData(data.ItemData, isSelected);
	}

	public void SetSelected(bool selected)
	{
		InnerGrid.SetSelected(selected);
	}

	public ComposeMediumItemGridInner GetInnerGrid()
	{
		return InnerGrid;
	}
}
