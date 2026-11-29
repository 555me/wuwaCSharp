using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ExploreLevel;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ExploreLevelView : UiTickViewBase
{
	private enum EChildType
	{
		CountryNameText,
		ScoreTexture,
		ScoreProgressBarSprite,
		ScoreItemTexture,
		ScoreCostText,
		ScoreRewardScrollViewWithScrollBar,
		RewardPreviewButton,
		ExploreProgressText,
		ScoreItemLoopScrollView,
		SourceExploreLevelItem,
		CloseButton,
		ExpItem,
		LevelText,
		DoneItem,
		GetExpNiagara
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreLevelView exploreLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					exploreLevelView.CountryExploreLevelData = ExploreLevelModel.Instance.GetCurrentCountryExploreLevelData();
					exploreLevelView.CurrentExploreLevelRewardData = exploreLevelView.CountryExploreLevelData.GetCurrentExploreLevelRewardData();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						UniTask<bool>.op_Implicit(ExploreProgressController.Instance.AllExploreProgressAsyncRequest()),
						ExploreLevelController.Instance.CountryExploreScoreInfoAsyncRequest(exploreLevelView.CountryExploreLevelData.GetCountryId())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int PLAY_PROGRESS_BAR_TIME = 300;

	private CountryExploreLevelData? CountryExploreLevelData;

	private CountryExploreLevelRewardData? CurrentExploreLevelRewardData;

	private GenericScrollView<CommonItemSmallItemGrid>? RewardScrollView;

	private LoopScrollView<ExploreLevelItem, CountryExploreScoreData>? ExploreLevelItemScrollView;

	private int CurrentExploreScore;

	private int CurrentMaxExploreScore;

	private int AnimationCurrentExploreScore;

	private int AnimationCurrentMaxExploreScore;

	private int AnimationTargetExploreScore;

	private int AnimationTargetMaxExploreScore;

	private float AnimationCurrentAnimationTime;

	private bool IsProgressBarPlaying;

	private bool IsPausePlayProgressBar;

	public ExploreLevelView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickRewardPreviewButton));
		num++;
		span2[num] = (10, new Action(OnClickCloseButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollView<CommonItemSmallItemGrid>(GetScrollViewWithScrollbar(5), OnCreateRewardItemGrid);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(8);
		AActor owner = ((UActorComponent)GetItem(9)).GetOwner();
		ExploreLevelItemScrollView = new LoopScrollView<ExploreLevelItem, CountryExploreScoreData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnCreateExploreLevelItem);
		RefreshScoreDisplay();
		RefreshScoreProgress();
		RefreshExploreLevelItemScrollView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnExploreScoreRewardResponse, (Action)OnExploreScoreRewardResponse);
		EventSystem.Instance.Add(EEventName.OnCountryExploreScoreInfoResponse, (Action)OnCountryExploreScoreInfoResponse);
		EventSystem.Instance.Add(EEventName.OnExploreLevelNotify, (Action)OnExploreLevelNotify);
		EventSystem.Instance.Add(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Add(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnExploreScoreRewardResponse, (Action)OnExploreScoreRewardResponse);
		EventSystem.Instance.Remove(EEventName.OnCountryExploreScoreInfoResponse, (Action)OnCountryExploreScoreInfoResponse);
		EventSystem.Instance.Remove(EEventName.OnExploreLevelNotify, (Action)OnExploreLevelNotify);
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
	}

	protected override void OnBeforeDestroy()
	{
		RewardScrollView?.ClearChildren();
		RewardScrollView = null;
		ExploreLevelItemScrollView?.ClearGridProxies();
		ExploreLevelItemScrollView = null;
		CountryExploreLevelData = null;
	}

	private void OnClickCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.ExploreLevelView);
	}

	private void OnExploreScoreRewardResponse()
	{
	}

	private void OnCountryExploreScoreInfoResponse()
	{
		RefreshExploreLevelItemScrollView();
		int exploreScore = CountryExploreLevelData.GetExploreScore();
		int maxExploreScore = CurrentExploreLevelRewardData.GetMaxExploreScore();
		if (maxExploreScore < 0)
		{
			RefreshScoreProgress();
		}
		else
		{
			PlayProgressBar(CurrentExploreScore, CurrentMaxExploreScore, exploreScore, maxExploreScore);
		}
	}

	protected override void OnTick(float delta)
	{
		if (!IsProgressBarPlaying || IsPausePlayProgressBar)
		{
			return;
		}
		if (AnimationTargetExploreScore < AnimationCurrentExploreScore)
		{
			float num = MathUtils.Instance.Lerp((float)AnimationCurrentExploreScore, (float)AnimationCurrentMaxExploreScore, AnimationCurrentAnimationTime / 300f);
			SetExploreScoreDisplay((int)num, AnimationCurrentMaxExploreScore);
			if (num >= (float)AnimationCurrentMaxExploreScore)
			{
				PlayProgressBar(0, AnimationTargetMaxExploreScore, AnimationTargetExploreScore, AnimationTargetMaxExploreScore);
			}
			AnimationCurrentAnimationTime += delta;
			return;
		}
		float num2 = MathUtils.Instance.Lerp((float)AnimationCurrentExploreScore, (float)AnimationTargetExploreScore, AnimationCurrentAnimationTime / 300f);
		SetExploreScoreDisplay((int)num2, AnimationTargetMaxExploreScore);
		if (AnimationCurrentAnimationTime >= 300f)
		{
			RefreshScoreDisplay();
			RefreshScoreProgress();
			StopProgressBar();
		}
		else
		{
			AnimationCurrentAnimationTime += delta;
		}
	}

	private void PlayProgressBar(int exploreScore, int maxExploreScore, int targetExploreScore, int targetMaxExploreScore)
	{
		AnimationCurrentExploreScore = exploreScore;
		AnimationCurrentMaxExploreScore = maxExploreScore;
		AnimationTargetExploreScore = targetExploreScore;
		AnimationTargetMaxExploreScore = targetMaxExploreScore;
		AnimationCurrentAnimationTime = 0f;
		IsProgressBarPlaying = true;
	}

	private void SetPausePlayProgressBar(bool bPause)
	{
		IsPausePlayProgressBar = bPause;
	}

	private void StopProgressBar()
	{
		IsProgressBarPlaying = false;
		AnimationCurrentAnimationTime = 0f;
	}

	private void ActivateGetExpNiagara()
	{
		UUINiagara uiNiagara = GetUiNiagara(14);
		if (((UUIItem)uiNiagara).IsUIActiveSelf())
		{
			uiNiagara.ActivateSystem(true);
		}
		else
		{
			((UUIItem)uiNiagara).SetUIActive(true);
		}
	}

	private void OnExploreLevelNotify()
	{
		CountryExploreLevelData = ExploreLevelModel.Instance.GetCurrentCountryExploreLevelData();
		CurrentExploreLevelRewardData = CountryExploreLevelData.GetCurrentExploreLevelRewardData();
		int exploreScore = CountryExploreLevelData.GetExploreScore();
		int maxExploreScore = CurrentExploreLevelRewardData.GetMaxExploreScore();
		if (maxExploreScore < 0)
		{
			RefreshScoreProgress();
		}
		else
		{
			PlayProgressBar(CurrentExploreScore, CurrentMaxExploreScore, exploreScore, maxExploreScore);
		}
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.ExploreLevelRewardView))
		{
			SetPausePlayProgressBar(bPause: true);
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.ExploreLevelRewardView))
		{
			SetPausePlayProgressBar(bPause: false);
		}
	}

	private ILayoutItem<CommonItemSmallItemGrid> OnCreateRewardItemGrid(object rawData, UUIItem uiItem, int index)
	{
		(int, int) tuple = ((int, int))rawData;
		CommonItemSmallItemGrid commonItemSmallItemGrid = new CommonItemSmallItemGrid();
		commonItemSmallItemGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		commonItemSmallItemGrid.RefreshByConfigId(tuple.Item1, tuple.Item2);
		return new LayoutItem<CommonItemSmallItemGrid>
		{
			Key = index,
			Value = commonItemSmallItemGrid
		};
	}

	private ExploreLevelItem OnCreateExploreLevelItem()
	{
		ExploreLevelItem exploreLevelItem = new ExploreLevelItem();
		exploreLevelItem.BindOnClickedReceiveButton(OnClickedReceiveButton);
		return exploreLevelItem;
	}

	private void OnClickedReceiveButton(CountryExploreScoreData countryExploreScoreData)
	{
		List<CountryExploreScoreData> visibleExploreScoreDataList = CountryExploreLevelData.GetVisibleExploreScoreDataList();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CountryExploreScoreData item in visibleExploreScoreDataList)
		{
			if (item.CanReceive())
			{
				dictionary[item.AreaId] = item.Progress;
			}
		}
		ExploreLevelController.Instance.MultiExploreScoreRewardRequest(dictionary);
		ExploreLevelController.Instance.CountryExploreScoreInfoRequest(countryExploreScoreData.CountryId, OnCountryExploreScoreInfoResponse);
		void OnCountryExploreScoreInfoResponse()
		{
			if (!countryExploreScoreData.GetIsReceived())
			{
				CurrentExploreScore = CountryExploreLevelData.GetExploreScore();
				CurrentMaxExploreScore = CurrentExploreLevelRewardData.GetMaxExploreScore();
				ActivateGetExpNiagara();
			}
		}
	}

	private void OnClickRewardPreviewButton()
	{
		UiManager.Instance.OpenView(EUiViewName.ExploreLevelPreviewView, CountryExploreLevelData, (bool success, int viewId) =>
		{
			if (success)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void RefreshScoreDisplay()
	{
		RefreshLevelText();
		RefreshScoreTexture();
		RefreshRewardScrollView();
	}

	private void RefreshLevelText()
	{
		string scoreNameId = CurrentExploreLevelRewardData.GetScoreNameId();
		LguiUtil.Instance.SetLocalTextNew(GetText(12), scoreNameId);
	}

	private void RefreshScoreTexture()
	{
		string scoreTexturePath = CurrentExploreLevelRewardData.GetScoreTexturePath();
		UUITexture texture = GetTexture(1);
		SetTextureByPath(scoreTexturePath, texture);
	}

	private void RefreshScoreProgress()
	{
		int maxExploreScore = CurrentExploreLevelRewardData.GetMaxExploreScore();
		if (maxExploreScore <= 0)
		{
			GetItem(11).SetUIActive(false);
			return;
		}
		int exploreScore = CountryExploreLevelData.GetExploreScore();
		SetExploreScoreDisplay(exploreScore, maxExploreScore);
		SetTextureByPath(ExploreLevelModel.Instance.ExploreScoreItemTexturePath, GetTexture(3));
		GetItem(11).SetUIActive(true);
	}

	private void SetExploreScoreDisplay(int exploreScore, int maxExploreScore)
	{
		int num = Math.Min(maxExploreScore, exploreScore);
		GetSprite(2).SetFillAmount((float)num / (float)maxExploreScore);
		GetText(4).SetText($"{num}/{maxExploreScore}", true);
	}

	private void RefreshRewardScrollView()
	{
		CountryExploreLevelRewardData exploreLevelRewardData = CountryExploreLevelData.GetExploreLevelRewardData(CurrentExploreLevelRewardData.GetExploreLevel() + 1);
		if (exploreLevelRewardData == null)
		{
			RewardScrollView?.ClearChildren();
			RewardScrollView?.SetActive(bActive: false);
			GetItem(13).SetUIActive(true);
			return;
		}
		Dictionary<int, int> dropItemNumMap = exploreLevelRewardData.GetDropItemNumMap();
		List<(int, int)> list = new List<(int, int)>();
		if (dropItemNumMap != null)
		{
			foreach (KeyValuePair<int, int> item in dropItemNumMap)
			{
				list.Add((item.Key, item.Value));
			}
		}
		RewardScrollView?.RefreshByData(list);
		GetItem(13).SetUIActive(false);
	}

	private void RefreshExploreLevelItemScrollView()
	{
		List<CountryExploreScoreData> visibleExploreScoreDataList = CountryExploreLevelData.GetVisibleExploreScoreDataList();
		visibleExploreScoreDataList.Sort((CountryExploreScoreData a, CountryExploreScoreData b) =>
		{
			int isReceived = (a.GetIsReceived() ? 1 : 0);
			int isReceived2 = (b.GetIsReceived() ? 1 : 0);
			if (isReceived != isReceived2)
			{
				return isReceived.CompareTo(isReceived2);
			}
			int num = (a.CanReceive() ? (-1) : 0);
			int num2 = (b.CanReceive() ? (-1) : 0);
			if (num != num2)
			{
				return num.CompareTo(num2);
			}
			if (a.AreaId != b.AreaId)
			{
				return a.AreaId.CompareTo(b.AreaId);
			}
			return (a.Progress != b.Progress) ? a.Progress.CompareTo(b.Progress) : 0;
		});
		ExploreLevelItemScrollView?.ReloadData(visibleExploreScoreDataList);
	}
}
