using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;

public class PhantomArenaBattleVsView : UiViewBase
{
	private class EComponentDefine
	{
		public const int OwnArea = 0;

		public const int OpponentArea = 1;

		public const int BackBtn = 2;

		public const int SkipBtn = 3;

		public const int DraggableComponent = 4;

		public const int NiagaraPoint = 5;

		public const int TxtSpeed = 6;

		public const int NiagaraPointMe = 7;

		public const int CameraMoveItem = 8;

		public const int DamageStatisticsItem = 9;
	}

	protected LevelSequencePlayer SequencePlayer;

	public PhantomArenaBattleVsView(UiViewInfo uiViewInfo)
		: base(uiViewInfo)
	{
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnAnimStop);
	}

	protected override void OnAfterShow()
	{
		if (UiManager.Instance.IsViewHide(EUiViewName.PhantomArenaBattleLoading))
		{
			OnLoadingHide();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaBattleLoadingHide, (Action)OnLoadingHide);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaBattleLoadingHide, (Action)OnLoadingHide);
	}

	private void OnAnimStop(string _)
	{
		PhantomArenaBattleDetailsViewProxy param = new PhantomArenaBattleDetailsViewProxy();
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaBattleDetailsView, param, (bool flag, int num) =>
		{
			PhantomArenaBattleController.RequestBvbLoadingFinish();
			CloseMe();
		});
	}

	private void OnLoadingHide()
	{
		SequencePlayer?.PlayLevelSequenceByName("Start01");
		AudioSystem.Instance.SetState("arena_battle", "battle_3d", true);
	}

	protected override string OnGetBgm()
	{
		if (PhantomArenaBattleModel.Instance.IsOldBvb)
		{
			return ViewInfo.LoopAudioEvent;
		}
		return "play_ui_music_3_0_arena_card_battle";
	}
}
