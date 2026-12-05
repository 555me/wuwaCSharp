using AkiClient.Game.Aki.UI.Module.Loading.View;
using UnrealEngine;

public class BackToGameLoadingViewData
{
	public WBP_UILoading_C? LoadingWidget;

	public void RebootFinished()
	{
		LoadingWidget.RebootFinished();
	}

	public void SetProgress(float progress)
	{
		LoadingWidget.UpdateOtherLoadingProgerss(progress);
	}

	public void Close()
	{
		WBP_UILoading_C? loadingWidget = LoadingWidget;
		if (loadingWidget != null && ((UnrealObject)loadingWidget).IsValid())
		{
			((UWidget)LoadingWidget).RemoveFromParent();
		}
	}
}
