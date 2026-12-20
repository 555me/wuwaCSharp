using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class OnlineChallengeStateView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EOnlineChallengeStateView
	{
		TitleText,
		PlayerLayout,
		TeamLeaderText,
		CountDownProgressBar
	}

	private float CountDownNumber = -1f;

	private GenericLayout<OnlineChallengePlayerStateItem, int>? PlayerLayout;

	private UUISprite? CountDownBar;

	private List<OnlineChallengePlayerStateItem> PlayerStateItemList = new List<OnlineChallengePlayerStateItem>();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		CountDownNumber = OnlineModel.Instance.ApplyCd;
		CountDownBar = GetSprite(3);
		PlayerLayout = new GenericLayout<OnlineChallengePlayerStateItem, int>((UUILayoutBase)(object)GetHorizontalLayout(1), InitPlayerItem);
		RefreshView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, EContinuingChallenge>(EEventName.PlayerChallengeStateChange, OnlineTeamPlayerAccept);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PlayerChallengeStateChange, (Delegate)new Action<int, EContinuingChallenge>(OnlineTeamPlayerAccept));
	}

	protected override void OnBeforeDestroy()
	{
		CountDownBar = null;
		CountDownNumber = -1f;
		PlayerStateItemList = new List<OnlineChallengePlayerStateItem>();
	}

	protected override void OnTick(float delta)
	{
		CountDownNumber -= delta * (float)TimeUtil.Instance.Millisecond;
		if (CountDownNumber <= 0f)
		{
			CloseMe();
		}
		else
		{
			CountDownBar.SetFillAmount(CountDownNumber / (float)OnlineModel.Instance.ApplyCd);
		}
	}

	public void RefreshView()
	{
		string item = OnlineModel.Instance.GetCurrentTeamListById(OnlineModel.Instance.OwnerId)?.Name;
		if (!SceneTeamModel.Instance.IsAllNormalRoleDid())
		{
			LguiUtil.Instance.SetLocalText(GetText(0), "ContinueChallenge");
			LguiUtil.Instance.SetLocalText(GetText(2), "HasInviteContinueChallenge", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(0), "ChallengeAgain");
			LguiUtil.Instance.SetLocalText(GetText(2), "HasInviteChallengeAgain", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		}
		List<ScenePlayerData> allScenePlayers = CreatureModel.Instance.GetAllScenePlayers();
		List<int> list = new List<int>();
		foreach (ScenePlayerData item2 in allScenePlayers)
		{
			list.Add(item2.GetPlayerId());
		}
		PlayerLayout.RefreshByData(list);
	}

	private OnlineChallengePlayerStateItem InitPlayerItem()
	{
		OnlineChallengePlayerStateItem onlineChallengePlayerStateItem = new OnlineChallengePlayerStateItem();
		PlayerStateItemList.Add(onlineChallengePlayerStateItem);
		return onlineChallengePlayerStateItem;
	}

	private void OnlineTeamPlayerAccept(int playerId, EContinuingChallenge state)
	{
		if (state == EContinuingChallenge.Leave)
		{
			CloseMe();
			return;
		}
		foreach (OnlineChallengePlayerStateItem playerStateItem in PlayerStateItemList)
		{
			playerStateItem.SetTeamPlayerSprite(playerId, state);
		}
	}
}
