using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;

public class SceneGameplayItemRewardView : CommonResultView
{
	public SceneGameplayItemRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, PlotNetworkStartEvent);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, PlotNetworkEndEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<PlotInfo>(EEventName.PlotNetworkStart, PlotNetworkStartEvent);
		EventSystem.Instance.Remove<PlotResultInfo>(EEventName.PlotNetworkEnd, PlotNetworkEndEvent);
	}

	protected override void OnStart()
	{
		base.OnStart();
		UpdateView();
	}

	private void PlotNetworkStartEvent(PlotInfo info)
	{
		SetActive(visibility: false);
	}

	private void PlotNetworkEndEvent(PlotResultInfo info)
	{
		SetActive(visibility: true);
	}

	private void UpdateView()
	{
		UpdateRewardPreview();
	}

	private void UpdateRewardPreview()
	{
		ItemRewardData itemRewardData = ItemHintModel.Instance.ShiftItemRewardListFirst();
		List<TItem> data = ItemHintController.ConvertRewardListToItem(new List<ItemRewardInfo>(ItemHintController.Instance.CombineAllShowItems(itemRewardData.ItemReward, needSort: true)));
		RewardLayout.RebuildLayoutByDataNew(data);
	}

	protected override void SetupButtonFormat()
	{
		List<CommonResultButtonData> dataList = CreateInstanceDungeonCommonButtonData();
		RefreshButtonList(dataList);
	}

	private List<CommonResultButtonData> CreateInstanceDungeonCommonButtonData()
	{
		return new List<CommonResultButtonData> { CreateFirstButtonData() };
	}

	private CommonResultButtonData CreateFirstButtonData()
	{
		CommonResultButtonData commonResultButtonData = new CommonResultButtonData();
		commonResultButtonData.SetRefreshCallBack((CommonResultButton button) =>
		{
			button.SetBtnText("ButtonTextConfirm");
		});
		commonResultButtonData.SetClickCallBack(OnClickBtnConfirm);
		return commonResultButtonData;
	}

	private void OnClickBtnConfirm()
	{
		if (UiManager.Instance.IsViewShow(ViewInfo.Name))
		{
			CloseMe();
		}
	}
}
