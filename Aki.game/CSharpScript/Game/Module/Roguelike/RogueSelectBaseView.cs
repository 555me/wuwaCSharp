using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueSelectBaseView : UiViewBase
{
	protected UiPoolActor? UiPoolActorPrivate;

	public RogueSelectBaseView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoguelikeDataUpdate, (Action)OnDescModelChange);
		EventSystem.Instance.Add(EEventName.RoguelikeCloseGainSelectView, (Action)CloseMySelf);
		EventSystem.Instance.Add(EEventName.RoguelikeChooseDataResult, (Delegate)new Action<RogueGainEntry, RogueGainEntry, bool, int, RoguelikeChooseDataResultResponse>(RoguelikeChooseDataResult));
		EventSystem.Instance.Add(EEventName.RoguelikeRefreshGain, (Delegate)new Action<int>(RoguelikeRefreshGain));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeDataUpdate, (Action)OnDescModelChange);
		EventSystem.Instance.Remove(EEventName.RoguelikeCloseGainSelectView, (Action)CloseMySelf);
		EventSystem.Instance.Remove(EEventName.RoguelikeChooseDataResult, (Delegate)new Action<RogueGainEntry, RogueGainEntry, bool, int, RoguelikeChooseDataResultResponse>(RoguelikeChooseDataResult));
		EventSystem.Instance.Remove(EEventName.RoguelikeRefreshGain, (Delegate)new Action<int>(RoguelikeRefreshGain));
	}

	protected virtual void OnDescModelChange()
	{
	}

	protected void CloseMySelf()
	{
		CloseMe();
	}

	protected virtual void RoguelikeChooseDataResult(RogueGainEntry newRogueGainEntry, RogueGainEntry oldRogueGainEntry, bool isSuccess, int bindId, RoguelikeChooseDataResultResponse response)
	{
	}

	protected virtual void RoguelikeRefreshGain(int index)
	{
	}

	protected void RecycleUiPoolActor()
	{
		if (UiPoolActorPrivate != null)
		{
			UiActorPool.Instance.RecycleAsync(UiPoolActorPrivate, UiPoolActorPrivate.Path);
		}
	}
}
