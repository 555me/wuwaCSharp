using System;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolForumGameplay : SolarSchoolGameplayBase, ISolarSchoolForumViewHandler
{
	private static class GameplayState
	{
		public const string OpenView = "OpenView";

		public const string ShowPost = "ShowPost";
	}

	private SolarSchoolForumView? View;

	protected override void OnGameplayStart()
	{
		if (!SolarSchoolConfig.Instance.GetForum(GameplayId).HasValue)
		{
			MarkFailed();
			return;
		}
		AddState("OpenView", EnterOpenView);
		AddState("ShowPost", EnterShowPost);
	}

	protected override void OnGameplayEnd()
	{
		CloseView();
	}

	private void EnterOpenView()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolForumView, this);
	}

	private void EnterShowPost()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Nullable forum = SolarSchoolConfig.Instance.GetForum(GameplayId);
		if (forum.HasValue)
		{
			SolarSchoolForum value = forum.Value;
			int[] postListArray = value.GetPostListArray();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("configId", GameplayId);
			buffer[1] = ("posts", postListArray);
			instance.Info((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Forum] 展示论坛帖子", (ReadOnlySpan<(string, object)>)buffer);
			SolarSchoolForumView? view = View;
			if (view != null)
			{
				value = forum.Value;
				view.ShowForum(value.Title, postListArray);
			}
		}
	}

	public void OnViewReady(SolarSchoolForumView view)
	{
		View = view;
		GotoState("ShowPost");
	}

	public void OnLikeSelected()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable forum = SolarSchoolConfig.Instance.GetForum(GameplayId);
		if (forum.HasValue)
		{
			SolarSchoolForum value = forum.Value;
			int likeReward = value.LikeReward;
			SolarSchoolRewardCenter.Instance.TryGiveReward(likeReward);
		}
	}

	public void OnContinueClicked()
	{
		CloseView();
		FinishGameplay();
	}

	public void OnViewClosed()
	{
		View = null;
	}

	private void CloseView()
	{
		if (View == null)
		{
			CloseOpeningView(EUiViewName.SolarSchoolForumView);
			return;
		}
		SolarSchoolForumView? view = View;
		View = null;
		view.CloseMe();
	}
}
