using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPageViewModel
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public UniTask<bool> task;

		public TotalTopUpPageViewModel _003C_003E4__this;

		public TotalTopUpData data;
	}

	public TotalTopUpData? ActData;

	public readonly List<TotalTopUpPageRewardViewModel> RewardViewModels = new List<TotalTopUpPageRewardViewModel>();

	private readonly List<TotalTopUpRotation> RotationConfigList = new List<TotalTopUpRotation>();

	private readonly Dictionary<int, TotalTopUpRotation> RotationConfigMap = new Dictionary<int, TotalTopUpRotation>();

	private bool RequestScoreInfoInProgress;

	public IReadOnlyList<TotalTopUpRotation> RotationList => RotationConfigList;

	public int CurrentScore => ActData?.ProgressData.CurrentScore ?? 0;

	public int NextScore => ActData?.ProgressData.NextScore ?? 0;

	public float ProgressPercent
	{
		get
		{
			float num = CurrentScore;
			float num2 = NextScore;
			if (num2 <= 0f)
			{
				return 1f;
			}
			return Math.Min(num / num2, 1f);
		}
	}

	public bool HasRotation(int rewardId)
	{
		return RotationConfigMap.ContainsKey(rewardId);
	}

	public Nullable GetRotation(int rewardId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (RotationConfigMap.TryGetValue(rewardId, out var value))
		{
			return value;
		}
		return null;
	}

	public TotalTopUpPageRewardViewModel? GetRewardViewModel(int rewardId)
	{
		foreach (TotalTopUpPageRewardViewModel rewardViewModel in RewardViewModels)
		{
			if (rewardViewModel.RewardConfigId == rewardId)
			{
				return rewardViewModel;
			}
		}
		return null;
	}

	public int GetRewardScore(int rewardId)
	{
		if (ActData != null && ActData.RewardDataMap.TryGetValue(rewardId, out TotalTopUpRewardData value))
		{
			return value.Score;
		}
		return 0;
	}

	public void InitData(TotalTopUpData actData, int activityId)
	{
		TotalTopUpUtil.Debug("初始化数据", default(ReadOnlySpan<(string, object)>));
		RewardViewModels.Clear();
		ActData = actData;
		List<TotalTopUpRewardData> rewardDataList = actData.RewardDataList;
		if (rewardDataList.Count <= 1)
		{
			TotalTopUpUtil.Debug("数据数量异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = 0;
		foreach (TotalTopUpRewardData item in rewardDataList)
		{
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("RewardId", item.Id);
			buffer[1] = ("Score", item.Score);
			buffer[2] = ("State", item.State);
			buffer[3] = ("ButtonSlot", item.PreviewButtonRegistry);
			TotalTopUpUtil.Debug("初始化奖励", buffer);
			TotalTopUpPageRewardViewModel totalTopUpPageRewardViewModel = new TotalTopUpPageRewardViewModel(item, this, num);
			totalTopUpPageRewardViewModel.InitData();
			RewardViewModels.Add(totalTopUpPageRewardViewModel);
			num++;
		}
		LoadRotationConfig(activityId);
	}

	private void LoadRotationConfig(int activityId)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		RotationConfigList.Clear();
		RotationConfigMap.Clear();
		bool flag = TotalTopUpConfig.Instance != null;
		IReadOnlyList<TotalTopUpRotation> readOnlyList = TotalTopUpConfig.Instance?.GetRotationListByActivityId(activityId);
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActivityId", activityId);
		buffer[1] = ("HasTotalTopUpConfig", flag);
		buffer[2] = ("RotationListIsUndefined", readOnlyList == null);
		buffer[3] = ("RotationListLength", readOnlyList?.Count ?? (-1));
		TotalTopUpUtil.Debug("加载轮播配置", buffer);
		if (readOnlyList == null || readOnlyList.Count <= 0)
		{
			return;
		}
		foreach (TotalTopUpRotation item in readOnlyList)
		{
			TotalTopUpRotation current = item;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("Id", current.Id);
			buffer2[1] = ("ActivityId", current.ActivityId);
			buffer2[2] = ("Sort", current.Sort);
			buffer2[3] = ("PreviewType", current.PreviewType);
			buffer2[4] = ("ShowDuration", current.ShowDuration);
			TotalTopUpUtil.Debug("轮播配置条目", buffer2);
			RotationConfigList.Add(current);
			RotationConfigMap[current.Id] = current;
		}
		RotationConfigList.Sort((TotalTopUpRotation a, TotalTopUpRotation b) => b.Sort - a.Sort);
	}

	public void Claim(TotalTopUpPageRewardViewModel rewardViewModel)
	{
		if (rewardViewModel.State == ETotalTopUpRewardState.CanClaim)
		{
			if (rewardViewModel.ClaimFunction != ETotalTopUpClaimFunction.None)
			{
				DoSpecialClaim(rewardViewModel);
				return;
			}
			TotalTopUpUtil.Debug("请求领取奖励", ("RewardId", (object)rewardViewModel.RewardConfigId));
			TotalTopUpController.Instance.RequestClaim(rewardViewModel.RewardConfigId);
		}
	}

	private void DoSpecialClaim(TotalTopUpPageRewardViewModel rewardViewModel)
	{
		ETotalTopUpClaimFunction claimFunction = rewardViewModel.ClaimFunction;
		if (claimFunction == ETotalTopUpClaimFunction.CharPick)
		{
			TotalTopUpPickRoleViewModel totalTopUpPickRoleViewModel = new TotalTopUpPickRoleViewModel();
			totalTopUpPickRoleViewModel.LoadFromActivityData(ActData, rewardViewModel.Index);
			UiManager.Instance.OpenView(EUiViewName.TotalTopUpPickRoleRewardView, totalTopUpPickRoleViewModel);
		}
		else
		{
			TotalTopUpUtil.Error("未知的特殊领奖功能", ("Function", (object)claimFunction));
		}
	}

	public void Preview(TotalTopUpPageRewardViewModel rewardViewModel)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		Nullable rewardConfigById = TotalTopUpConfig.Instance.GetRewardConfigById(rewardViewModel.RewardConfigId);
		if (!rewardConfigById.HasValue)
		{
			TotalTopUpUtil.Error("[打开预览界面]预览奖励配置不存在", ("RewardId", (object)rewardViewModel.RewardConfigId));
		}
		else if (rewardViewModel.PreviewFunction == ETotalTopUpPreviewFunction.MotorCustomize)
		{
			TotalTopUpReward value = rewardConfigById.Value;
			(string, object) reference = ("PreviewId", value.MotorPreviewId);
			TotalTopUpUtil.Debug("打开摩托车定制界面", new ReadOnlySpan<(string, object)>(in reference));
			MotorcycleDiyController instance = MotorcycleDiyController.Instance;
			value = rewardConfigById.Value;
			instance.OpenMotorGeneralPreviewView(value.MotorPreviewId);
		}
		else if (rewardViewModel.PreviewFunction == ETotalTopUpPreviewFunction.SummonPreview)
		{
			UiManager.Instance.OpenView(EUiViewName.SpecialItemSummonShowView, rewardViewModel.RewardItemId);
		}
		else if (rewardViewModel.PreviewFunction == ETotalTopUpPreviewFunction.OrnamentPreview)
		{
			RoleController.Instance.OpenOrnamentPreviewView(rewardViewModel.RewardItemId, null);
		}
		else if (rewardViewModel.PreviewFunction == ETotalTopUpPreviewFunction.None)
		{
			ItemController.Instance.OpenItemTipsByItemId(rewardViewModel.RewardItemId, canSkip: false);
		}
		else
		{
			ITotalTopUpPreviewViewParam param = new TotalTopUpPreviewViewParam
			{
				RewardConfig = rewardConfigById.Value,
				RewardData = ActData.RewardDataList[rewardViewModel.Index]
			};
			UiManager.Instance.OpenView(EUiViewName.TotalTopUpPreviewView, param);
		}
	}

	public void GotoStore()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass22_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass22_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.data = ActData;
		if (CS_0024_003C_003E8__locals5.data != null && !RequestScoreInfoInProgress)
		{
			RequestScoreInfoInProgress = true;
			CS_0024_003C_003E8__locals5.task = TotalTopUpController.Instance.RequestScoreInfoAsync();
			UniTaskExtensions.Forget(GotoStoreAfterRequest());
		}
		[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass22_0._003C_003CGotoStore_003Eg__GotoStoreAfterRequest_007C0_003Ed))]
		UniTask GotoStoreAfterRequest()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass22_0._003C_003CGotoStore_003Eg__GotoStoreAfterRequest_007C0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass22_0._003C_003CGotoStore_003Eg__GotoStoreAfterRequest_007C0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private static bool CheckWeekCardAvail()
	{
		WeekCardViewModel weekCardViewModel = WeekCardModel.Instance?.GetViewModel(EWeekCardKind.Normal);
		if (weekCardViewModel == null || !weekCardViewModel.IsBuyOpen() || weekCardViewModel.IsBuy())
		{
			return false;
		}
		return TotalTopUpController.Instance.GetGoodsScore(weekCardViewModel.GetPayShopGoodsId().GetValueOrDefault()) > 0;
	}

	private bool CheckGiftPackAvail()
	{
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData(PayShopDefine.EPayShopTabType.GiftBag);
		if (payShopTabData == null || payShopTabData.Count <= 0)
		{
			return false;
		}
		foreach (PayShopGoods item in payShopTabData)
		{
			if (item != null && !item.IsSoldOut() && item.IsShowInShop() && !item.CheckIfMonthCardItem())
			{
				int num = ((ActData != null && ActData.GoodsScoreMap.TryGetValue(item.GetGoodsId(), out var value)) ? value : 0);
				if (num > 0)
				{
					_003C_003Ey__InlineArray6<(string, object)> buffer = default;
					buffer[0] = ("GoodsId", item.GetGoodsId());
					buffer[1] = ("Score", num);
					buffer[2] = ("SoldOut", item.IsSoldOut());
					buffer[3] = ("BoughtCount", ((object)item.GetGoodsData()?.BoughtCount) ?? ((object)0));
					buffer[4] = ("Limit", ((object)item.GetGoodsData()?.BuyLimit) ?? ((object)0));
					buffer[5] = ("ShowInShop", item.IsShowInShop());
					TotalTopUpUtil.Debug("发现可购买礼包", buffer);
					return true;
				}
			}
		}
		return false;
	}
}
