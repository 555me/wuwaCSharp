using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.ItemReward;

[Model(0)]
public class ItemRewardModel : ModelBase
{
	private IRewardDataInterface? CurrentRewardDataInternal;

	public int? CurrentReasonId;

	public List<RewardData<ICommonRewardInfo>> CacheCommonRewardDataList = new List<RewardData<ICommonRewardInfo>>();

	private static ItemRewardModel? _Instance;

	public static ItemRewardModel Instance => _Instance;

	private RewardData<T>? CurrentRewardData<T>() where T : IRewardInfo
	{
		if (CurrentRewardDataInternal is RewardData<T> result)
		{
			return result;
		}
		return null;
	}

	private IRewardDataInterface? CurrentRewardData()
	{
		return CurrentRewardDataInternal;
	}

	protected override bool OnClear()
	{
		CurrentRewardDataInternal = null;
		CurrentReasonId = null;
		return true;
	}

	public RewardData<IRewardInfo>? RefreshRewardData(EUiViewName viewName, List<RewardItemData>? rewardItemDataList = null)
	{
		RewardInfo rewardInfo = new RewardInfo
		{
			Type = ERewardInfoType.Default,
			ViewName = viewName
		};
		NewRewardData<IRewardInfo>(inheritData: true);
		CurrentRewardData<IRewardInfo>().SetRewardInfo(rewardInfo);
		CurrentRewardData<IRewardInfo>().SetItemList(rewardItemDataList);
		return CurrentRewardData<IRewardInfo>();
	}

	public RewardData<IExploreLevelRewardInfo>? RefreshExploreLevelRewardData(EUiViewName viewName, int currentExploreLevel, int targetExploreLevel, List<RewardItemData>? rewardItemDataList = null)
	{
		ExploreLevelRewardInfo rewardInfo = new ExploreLevelRewardInfo
		{
			Type = ERewardInfoType.Default,
			ViewName = viewName,
			CurrentExploreLevel = currentExploreLevel,
			TargetExploreLevel = targetExploreLevel
		};
		NewRewardData<IExploreLevelRewardInfo>(inheritData: true);
		CurrentRewardData<IExploreLevelRewardInfo>().SetRewardInfo(rewardInfo);
		CurrentRewardData<IExploreLevelRewardInfo>().SetItemList(rewardItemDataList);
		return CurrentRewardData<IExploreLevelRewardInfo>();
	}

	public RewardData<IExploreLevelRewardInfo>? GetExploreLevelRewardData(EUiViewName viewName, int currentExploreLevel, int targetExploreLevel, List<RewardItemData>? rewardItemDataList = null)
	{
		ExploreLevelRewardInfo rewardInfo = new ExploreLevelRewardInfo
		{
			Type = ERewardInfoType.Default,
			ViewName = viewName,
			CurrentExploreLevel = currentExploreLevel,
			TargetExploreLevel = targetExploreLevel
		};
		RewardData<IExploreLevelRewardInfo> rewardData = new RewardData<IExploreLevelRewardInfo>();
		rewardData.SetRewardInfo(rewardInfo);
		rewardData.SetItemList(rewardItemDataList);
		return rewardData;
	}

	public RewardData<ICommonRewardInfo>? RefreshCommonRewardDataFromConfig(int configId, EUiViewName viewName, List<RewardItemData>? rewardItemDataList = null, Action? onCloseCallback = null, string? leftBtnTextId = null, string? rightBtnTextId = null, Action? leftAction = null, Action? rightAction = null, bool tipsCanSkip = true, bool disableMaskClose = false)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable commonRewardViewDisplayConfig = ItemRewardConfig.Instance.GetCommonRewardViewDisplayConfig(configId);
		if (!commonRewardViewDisplayConfig.HasValue)
		{
			return null;
		}
		CommonRewardViewDisplay value = commonRewardViewDisplayConfig.Value;
		CommonRewardInfo rewardInfo = new CommonRewardInfo
		{
			Type = ERewardInfoType.Common,
			ViewName = viewName,
			AudioId = value.AudioId,
			Title = value.Title,
			ContinueText = value.ContinueText,
			IsItemVisible = value.IsItemVisible,
			OnCloseCallback = onCloseCallback,
			LeftBtnTextId = leftBtnTextId,
			RightBtnTextId = rightBtnTextId,
			LeftAction = leftAction,
			RightAction = rightAction,
			DisableMaskClose = disableMaskClose,
			TipsCanSkip = tipsCanSkip
		};
		NewRewardData<ICommonRewardInfo>(inheritData: true);
		CurrentRewardData<ICommonRewardInfo>().SetRewardInfo(rewardInfo);
		CurrentRewardData<ICommonRewardInfo>().SetItemList(rewardItemDataList);
		return CurrentRewardData<ICommonRewardInfo>();
	}

	public RewardData<ICommonRewardInfo>? CreateCommonRewardDataFromConfig(int configId, EUiViewName viewName, List<RewardItemData>? rewardItemDataList = null, Action? onCloseCallback = null, string? leftBtnTextId = null, string? rightBtnTextId = null, Action? leftAction = null, Action? rightAction = null, bool tipsCanSkip = true, bool disableMaskClose = false)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable commonRewardViewDisplayConfig = ItemRewardConfig.Instance.GetCommonRewardViewDisplayConfig(configId);
		if (!commonRewardViewDisplayConfig.HasValue)
		{
			return null;
		}
		CommonRewardViewDisplay value = commonRewardViewDisplayConfig.Value;
		CommonRewardInfo rewardInfo = new CommonRewardInfo
		{
			Type = ERewardInfoType.Common,
			ViewName = viewName,
			AudioId = value.AudioId,
			Title = value.Title,
			ContinueText = value.ContinueText,
			IsItemVisible = value.IsItemVisible,
			OnCloseCallback = onCloseCallback,
			LeftBtnTextId = leftBtnTextId,
			RightBtnTextId = rightBtnTextId,
			LeftAction = leftAction,
			RightAction = rightAction,
			DisableMaskClose = disableMaskClose,
			TipsCanSkip = tipsCanSkip
		};
		RewardData<ICommonRewardInfo> rewardData = new RewardData<ICommonRewardInfo>();
		rewardData.SetRewardInfo(rewardInfo);
		rewardData.SetItemList(rewardItemDataList);
		return rewardData;
	}

	public RewardData<ICompositeRewardInfo>? RefreshCompositeRewardDataFromConfig(int configId, bool isSuccess = true, List<RewardItemData>? rewardItemDataList = null, List<IRewardProgress>? progressQueue = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable compositeRewardViewDisplayConfig = ItemRewardConfig.Instance.GetCompositeRewardViewDisplayConfig(configId);
		if (!compositeRewardViewDisplayConfig.HasValue)
		{
			return null;
		}
		CompositeRewardDisplay value = compositeRewardViewDisplayConfig.Value;
		CompositeRewardInfo rewardInfo = new CompositeRewardInfo
		{
			Type = ERewardInfoType.Composite,
			ViewName = EUiViewName.CompositeRewardView,
			Id = value.Id,
			AudioId = value.AudioId,
			IsSuccess = isSuccess,
			Title = value.Title,
			ContinueText = value.ContinueText,
			TitleIconPath = value.TitleIconPath,
			IsProgressVisible = value.IsProgressVisible,
			ProgressBarTitle = value.ProgressBarTitle,
			ProgressBarAnimationTime = value.ProgressBarAnimationTime,
			IsItemVisible = value.IsItemVisible
		};
		NewRewardData<ICompositeRewardInfo>(inheritData: true);
		CurrentRewardData<ICompositeRewardInfo>().SetRewardInfo(rewardInfo);
		CurrentRewardData<ICompositeRewardInfo>().SetItemList(rewardItemDataList);
		if (progressQueue != null)
		{
			CurrentRewardData<ICompositeRewardInfo>().SetProgressQueue(progressQueue);
		}
		return CurrentRewardData<ICompositeRewardInfo>();
	}

	public RewardData<IExploreRewardInfo>? RefreshExploreRewardDataFromConfig(int configId, bool isSuccess = true, List<RewardItemData>? rewardItemDataList = null, IRewardExploreRecord? exploreRecordInfo = null, List<IRewardExploreBar>? exploreBarDataList = null, List<IRewardExploreConfirmButton>? buttonInfoList = null, List<IRewardExploreTargetReached>? targetReached = null, IRewardExploreToggle? stateToggle = null, Action? onCloseCallback = null, string? tip = null, bool? isShowOnlineChallengePlayer = null, List<IRewardExploreFriendData>? exploreFriendDataList = null, ReachTargetData? scoreReachedData = null, bool? isRewardMultiLine = null, AccumulatedScoreData? accumulatedScoreData = null, string? titleTextId = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreRewardDisplayConfig = ItemRewardConfig.Instance.GetExploreRewardDisplayConfig(configId);
		if (!exploreRewardDisplayConfig.HasValue)
		{
			return null;
		}
		ExploreRewardDisplay value = exploreRewardDisplayConfig.Value;
		ExploreRewardInfo rewardInfo = new ExploreRewardInfo
		{
			Type = ERewardInfoType.Explore,
			ViewName = EUiViewName.ExploreRewardView,
			AudioId = value.AudioId,
			IsSuccess = isSuccess,
			Title = (titleTextId ?? value.Title),
			TitleHexColor = value.TitleHexColor,
			TitleIconPath = value.TitleIconPath,
			TitleIconHexColor = value.TitleIconHexColor,
			IsRecordVisible = value.IsRecordVisible,
			IsItemVisible = value.IsItemVisible,
			IsExploreProgressVisible = value.IsExploreProgressVisible,
			ExploreBarTipsTextId = value.ExploreBarTipsTextId,
			IsDescription = value.IsDescription,
			Description = value.Description,
			OnCloseCallback = onCloseCallback,
			Tip = tip,
			IsShowOnlineChallengePlayer = isShowOnlineChallengePlayer,
			IsRewardMultiLine = isRewardMultiLine
		};
		NewRewardData<IExploreRewardInfo>(inheritData: true);
		CurrentRewardData<IExploreRewardInfo>().SetRewardInfo(rewardInfo);
		if (rewardItemDataList != null)
		{
			ItemRewardRoleDevelopStateTagUtil.FillRewardRoleDevelopStateTagType(rewardItemDataList);
		}
		CurrentRewardData<IExploreRewardInfo>().SetItemList(rewardItemDataList);
		if (exploreRecordInfo != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetExploreRecordInfo(exploreRecordInfo);
		}
		if (exploreBarDataList != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetExploreBarDataList(exploreBarDataList);
		}
		if (buttonInfoList != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetButtonInfoList(buttonInfoList);
		}
		if (targetReached != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetTargetReached(targetReached);
		}
		if (stateToggle != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetStateToggle(stateToggle);
		}
		if (exploreFriendDataList != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetExploreFriendDataList(exploreFriendDataList);
		}
		if (scoreReachedData != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetScoreReached(scoreReachedData);
		}
		if (accumulatedScoreData != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetAccumulatedScoreData(accumulatedScoreData);
		}
		return CurrentRewardData<IExploreRewardInfo>();
	}

	public RewardData<IExploreRewardInfo>? RefreshExploreRewardDataFromConfigNew(IExploreRewardViewData data)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreRewardDisplayConfig = ItemRewardConfig.Instance.GetExploreRewardDisplayConfig(data.ConfigId);
		if (!exploreRewardDisplayConfig.HasValue)
		{
			return null;
		}
		ExploreRewardDisplay value = exploreRewardDisplayConfig.Value;
		ExploreRewardInfo rewardInfo = new ExploreRewardInfo
		{
			Type = ERewardInfoType.Explore,
			ViewName = EUiViewName.ExploreRewardView,
			AudioId = value.AudioId,
			IsSuccess = data.IsSuccess,
			Title = (data.TitleTextId ?? value.Title),
			TitleHexColor = value.TitleHexColor,
			TitleIconPath = value.TitleIconPath,
			TitleIconHexColor = value.TitleIconHexColor,
			IsRecordVisible = value.IsRecordVisible,
			IsItemVisible = value.IsItemVisible,
			IsExploreProgressVisible = value.IsExploreProgressVisible,
			ExploreBarTipsTextId = value.ExploreBarTipsTextId,
			IsDescription = value.IsDescription,
			Description = value.Description,
			OnCloseCallback = data.OnCloseCallback,
			Tip = data.Tip,
			IsShowOnlineChallengePlayer = data.IsShowOnlineChallengePlayer,
			IsRewardMultiLine = data.IsRewardMultiLine,
			IsBagFull = data.IsBagFull
		};
		NewRewardData<IExploreRewardInfo>(inheritData: true);
		CurrentRewardData<IExploreRewardInfo>().SetRewardInfo(rewardInfo);
		if (data.RewardItemDataList != null)
		{
			ItemRewardRoleDevelopStateTagUtil.FillRewardRoleDevelopStateTagType(data.RewardItemDataList);
		}
		CurrentRewardData<IExploreRewardInfo>().SetItemList(data.RewardItemDataList);
		if (data.ExploreRecordInfo != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetExploreRecordInfo(data.ExploreRecordInfo);
		}
		if (data.ExploreBarDataList != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetExploreBarDataList(data.ExploreBarDataList);
		}
		if (data.ButtonInfoList != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetButtonInfoList(data.ButtonInfoList);
		}
		if (data.TargetReached != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetTargetReached(data.TargetReached);
		}
		if (data.StateToggle != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetStateToggle(data.StateToggle);
		}
		if (data.ExploreFriendDataList != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetExploreFriendDataList(data.ExploreFriendDataList);
		}
		if (data.ScoreReachedData != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetScoreReached(data.ScoreReachedData);
		}
		if (data.AccumulatedScoreData != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetAccumulatedScoreData(data.AccumulatedScoreData);
		}
		if (data.BabelTowerSuccessData != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetBabelTowerSuccessData(data.BabelTowerSuccessData);
		}
		if (data.DangoAbyssSuccessData != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetDangoAbyssSuccessData(data.DangoAbyssSuccessData);
		}
		if (data.HonamiTowerSuccessData != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetHonamiTowerSuccessData(data.HonamiTowerSuccessData);
		}
		if (data.RoguelikeBossChallengeData != null)
		{
			CurrentRewardData<IExploreRewardInfo>().SetRoguelikeBossChallengeData(data.RoguelikeBossChallengeData);
		}
		return CurrentRewardData<IExploreRewardInfo>();
	}

	public void SetItemList(List<RewardItemData> rewardItemList)
	{
		if (CurrentRewardData() == null)
		{
			NewRewardData<IRewardInfo>();
		}
		if (rewardItemList != null && rewardItemList.Count >= 1)
		{
			CurrentRewardData().SetItemList(rewardItemList);
			EventSystem.Instance.Emit(EEventName.OnRefreshRewardViewItemList, (IReadOnlyList<RewardItemData>)rewardItemList);
		}
	}

	public void AddItemList(List<RewardItemData> rewardItemList)
	{
		if (CurrentRewardData() == null)
		{
			NewRewardData<IRewardInfo>();
		}
		if (rewardItemList != null && rewardItemList.Count >= 1)
		{
			CurrentRewardData().AddItemList(rewardItemList);
			EventSystem.Instance.Emit(EEventName.OnRefreshRewardViewItemList, (IReadOnlyList<RewardItemData>)rewardItemList);
		}
	}

	public void SetProgressQueue(List<IRewardProgress> progressQueue)
	{
		if (CurrentRewardData() == null)
		{
			NewRewardData<IRewardInfo>();
		}
		CurrentRewardData().SetProgressQueue(progressQueue);
		EventSystem.Instance.Emit(EEventName.OnRefreshRewardProgressBar);
	}

	public void SetExploreBarDataList(List<IRewardExploreBar> exploreBarDataList)
	{
		if (CurrentRewardData() == null)
		{
			NewRewardData<IRewardInfo>();
		}
		CurrentRewardData().SetExploreBarDataList(exploreBarDataList);
	}

	public void SetExploreRecordInfo(IRewardExploreRecord exploreRecordInfo)
	{
		if (CurrentRewardData() == null)
		{
			NewRewardData<IRewardInfo>();
		}
		CurrentRewardData().SetExploreRecordInfo(exploreRecordInfo);
	}

	public void SetExploreFriendDataList(List<IRewardExploreFriendData> exploreFriendDataList)
	{
		if (CurrentRewardData() == null)
		{
			NewRewardData<IRewardInfo>();
		}
		CurrentRewardData().SetExploreFriendDataList(exploreFriendDataList);
	}

	public void SetButtonList(List<IRewardExploreConfirmButton> rewardButtonList)
	{
		if (CurrentRewardData() == null)
		{
			NewRewardData<IRewardInfo>();
		}
		if (rewardButtonList != null && rewardButtonList.Count >= 1)
		{
			CurrentRewardData().SetButtonInfoList(rewardButtonList);
			EventSystem.Instance.Emit(EEventName.OnRefreshRewardButton);
		}
	}

	public RewardData<T> NewRewardData<T>(bool inheritData = false) where T : IRewardInfo
	{
		if (CurrentRewardDataInternal != null && CurrentRewardDataInternal is RewardData<T> result)
		{
			return result;
		}
		RewardData<T> rewardData = new RewardData<T>();
		if (inheritData)
		{
			rewardData.InheritData(CurrentRewardDataInternal);
		}
		CurrentRewardDataInternal = rewardData;
		return rewardData;
	}

	public void ClearCurrentRewardData()
	{
		CurrentRewardDataInternal = null;
	}

	public RewardData<IRewardInfo>? GetCurrentRewardData()
	{
		return CurrentRewardData<IRewardInfo>();
	}

	public static ItemRewardModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ItemRewardModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemRewardModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
