using System;
using CSharpScript.Game.Module.UiComponent.UiHomeButton;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public class UiBehaviourHomeBtn : IUiBehavior
{
	private UiViewBase? CurrentView;

	public void SetViewInfo(UiViewBase baseView)
	{
		CurrentView = baseView;
	}

	public UniTask OnUiCreateAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public void OnUiStart()
	{
		if (CurrentView != null)
		{
			HomeBtnController.Instance.CreateHomeBtnFromView(CurrentView);
		}
	}

	public void OnUiShow()
	{
	}

	public void OnUiHide()
	{
	}

	public void OnDestroy()
	{
		if (CurrentView != null)
		{
			HomeBtnController.Instance.RemoveExtraCallback(CurrentView.ViewInfo.Name);
		}
	}

	public void AddExtraAsyncCallback(Func<UniTask> callback)
	{
		if (CurrentView != null)
		{
			HomeBtnController.Instance.AddExtraAsyncCallback(CurrentView.ViewInfo.Name, callback);
		}
	}

	public void AddExtraCallback(Action callback)
	{
		if (CurrentView != null)
		{
			HomeBtnController.Instance.AddExtraCallback(CurrentView.ViewInfo.Name, callback);
		}
	}
}
