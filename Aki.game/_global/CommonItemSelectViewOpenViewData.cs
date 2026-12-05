using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class CommonItemSelectViewOpenViewData<T> : UiPopViewData
{
	public List<T>? ItemDataBaseList;

	public List<ISelectedData>? SelectedDataList;

	public SelectableComponentData? SelectableComponentData;

	public CommonIntensifyPropExpData? ExpData;

	public ESelectableComponentType SelectableComponentType;

	public EFilterSortGroupId UseWayId;

	public bool InitSortToggleState;
}
