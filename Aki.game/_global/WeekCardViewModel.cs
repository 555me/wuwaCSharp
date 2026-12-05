using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.PayShop;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class WeekCardViewModel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnReceiveReward_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int contentId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = WeekCardController.Instance.RequestWeekCardReward(contentId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnReceiveReward_003Ed__28>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestInfo_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public WeekCardViewModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeekCardViewModel weekCardViewModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				}
				int num2 = weekCardViewModel.ResolveTargetWeekCardId();
				if (num2 != 0)
				{
					val = WeekCardController.Instance.RequestWeekCardInfo(num2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestInfo_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_007f;
				}
				result = false;
				goto end_IL_000e;
				IL_007f:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private readonly EWeekCardKind Kind;

	public WeekCardViewModel(EWeekCardKind kind)
	{
		Kind = kind;
	}

	private ActivityNewPlayerSupportActivityV2Controller? GetNewPlayerActivityController()
	{
		return ActivityManager.GetActivityController((ActivityType)108) as ActivityNewPlayerSupportActivityV2Controller;
	}

	private int ResolveTargetWeekCardId()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		List<WeekCard> configListByKind = WeekCardConfig.Instance.GetConfigListByKind(Kind);
		if (configListByKind.Count == 0)
		{
			return 0;
		}
		WeekCard val;
		if (configListByKind.Count == 1)
		{
			val = configListByKind[0];
			return val.Id;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		foreach (WeekCard item in configListByKind)
		{
			WeekCard current = item;
			WeekCardData? byId = WeekCardModel.Instance.GetById(current.Id);
			if (byId != null && byId.GetIsWeekCardInRewardStage())
			{
				return current.Id;
			}
		}
		foreach (WeekCard item2 in configListByKind)
		{
			WeekCard current2 = item2;
			PayPackageData payGiftDataById = PayGiftModel.Instance.GetPayGiftDataById(current2.PayGiftId);
			if (payGiftDataById != null && serverTime >= (double)payGiftDataById.BeginTime && (double)payGiftDataById.EndTime > serverTime)
			{
				return current2.Id;
			}
		}
		val = configListByKind[0];
		return val.Id;
	}

	public int GetTargetWeekCardId()
	{
		return ResolveTargetWeekCardId();
	}

	public WeekCardData? GetTargetCard()
	{
		int num = ResolveTargetWeekCardId();
		if (num == 0)
		{
			return null;
		}
		return WeekCardModel.Instance.GetById(num);
	}

	private PayPackageData? GetTargetPayGift()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int num = ResolveTargetWeekCardId();
		if (num == 0)
		{
			return null;
		}
		Nullable config = WeekCardConfig.Instance.GetConfig(num);
		if (!config.HasValue)
		{
			return null;
		}
		PayGiftModel instance = PayGiftModel.Instance;
		WeekCard value = config.Value;
		return instance.GetPayGiftDataById(value.PayGiftId);
	}

	private bool IsConfigBuyOpen()
	{
		PayPackageData targetPayGift = GetTargetPayGift();
		if (targetPayGift == null)
		{
			return false;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= (double)targetPayGift.BeginTime)
		{
			return (double)targetPayGift.EndTime > serverTime;
		}
		return false;
	}

	public bool IsBuy()
	{
		return GetTargetCard()?.GetHasBuyWeekCard() ?? false;
	}

	public bool IsBuyOpen()
	{
		return IsConfigBuyOpen();
	}

	public bool IsInRewardStage()
	{
		return GetTargetCard()?.GetIsWeekCardInRewardStage() ?? false;
	}

	public bool IsKindOpen()
	{
		if (IsBuy())
		{
			return IsInRewardStage();
		}
		return IsConfigBuyOpen();
	}

	public double GetCountDownLeftSec()
	{
		WeekCardData targetCard = GetTargetCard();
		if (targetCard != null && targetCard.GetHasBuyWeekCard())
		{
			return TimeUtil.Instance.SetTimeSecond(targetCard.EndTimeStamp) - TimeUtil.Instance.GetServerTime();
		}
		if (Kind == EWeekCardKind.NewPlayer)
		{
			ActivityNewPlayerSupportActivityV2Data activityNewPlayerSupportActivityV2Data = GetNewPlayerActivityController()?.ActivityData;
			if (activityNewPlayerSupportActivityV2Data == null)
			{
				return 0.0;
			}
			return (double)activityNewPlayerSupportActivityV2Data.GetDisplayRemainEndTime() - TimeUtil.Instance.GetServerTime();
		}
		PayPackageData targetPayGift = GetTargetPayGift();
		if (targetPayGift == null)
		{
			return 0.0;
		}
		return (double)targetPayGift.EndTime - TimeUtil.Instance.GetServerTime();
	}

	public string GetCountDownTextKey()
	{
		if (!IsBuy())
		{
			return "WeekCard_1004";
		}
		return "WeekCard_1005";
	}

	public WeekCardContentInfo? GetWeekCardContentInfo(int index)
	{
		WeekCardData targetCard = GetTargetCard();
		if (targetCard == null)
		{
			return null;
		}
		List<WeekCardContentInfo> allWeekCardContentInfos = targetCard.GetAllWeekCardContentInfos();
		if (index < 0 || index >= allWeekCardContentInfos.Count)
		{
			return null;
		}
		return targetCard.GetWeekCardContentInfo(index);
	}

	public string? GetContentRewardTexturePath(int contentId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable contentConfig = WeekCardConfig.Instance.GetContentConfig(contentId);
		object obj;
		if (!contentConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			WeekCardContent valueOrDefault = contentConfig.GetValueOrDefault();
			obj = valueOrDefault.RewardTexture;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return text;
	}

	public List<IWeekCostData> GetTotalRewardData()
	{
		List<WeekCardContentInfo> obj = GetTargetCard()?.GetAllWeekCardContentInfos() ?? new List<WeekCardContentInfo>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (WeekCardContentInfo item in obj)
		{
			foreach (KeyValuePair<int, int> item2 in item.RewardContent)
			{
				int key = item2.Key;
				int value = item2.Value;
				if (dictionary.ContainsKey(key))
				{
					dictionary[key] += value;
				}
				else
				{
					dictionary[key] = value;
				}
			}
		}
		List<IWeekCostData> list = new List<IWeekCostData>();
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			list.Add(new WeekCostData
			{
				ItemId = item3.Key,
				Count = item3.Value,
				Tips = ""
			});
		}
		list.Sort((IWeekCostData a, IWeekCostData b) => a.ItemId - b.ItemId);
		return list;
	}

	public IWeekScoreData? GetSendCostItemData()
	{
		PayPackageData targetPayGift = GetTargetPayGift();
		if (targetPayGift == null)
		{
			return null;
		}
		TotalTopUpController instance = TotalTopUpController.Instance;
		if (instance == null)
		{
			return null;
		}
		TotalTopUpData singleActivityData = instance.GetSingleActivityData();
		if (singleActivityData == null)
		{
			return null;
		}
		string totalUpScoreIcon = TotalTopUpConfig.Instance.GetTotalUpScoreIcon(singleActivityData.Id);
		if (string.IsNullOrEmpty(totalUpScoreIcon))
		{
			return null;
		}
		PayShopGoods payShopGoods = targetPayGift.GetPayShopGoods();
		if (payShopGoods == null)
		{
			return null;
		}
		int goodsScore = instance.GetGoodsScore(payShopGoods.GetGoodsData().Id);
		if (goodsScore <= 0)
		{
			return null;
		}
		return new WeekScoreData
		{
			Tips = "WeekCard_1009",
			IconPath = totalUpScoreIcon,
			Count = goodsScore
		};
	}

	public string GetPrice()
	{
		return (GetTargetPayGift()?.GetPayShopGoods())?.GetDirectPriceText() ?? "";
	}

	public string GetBuyButtonText()
	{
		if (!IsBuy())
		{
			return "WeekCard_1007";
		}
		return "WeekCard_1008";
	}

	public int? GetHelpGroupId()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		int num = ResolveTargetWeekCardId();
		if (num == 0)
		{
			return null;
		}
		Nullable config = WeekCardConfig.Instance.GetConfig(num);
		if (!config.HasValue)
		{
			return null;
		}
		WeekCard value = config.Value;
		return value.HelpGroupId;
	}

	public string? GetTitleTextKey()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int num = ResolveTargetWeekCardId();
		if (num == 0)
		{
			return null;
		}
		Nullable config = WeekCardConfig.Instance.GetConfig(num);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			WeekCard valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Title;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return text;
	}

	public string? GetDiscountTexturePath()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int num = ResolveTargetWeekCardId();
		if (num == 0)
		{
			return null;
		}
		Nullable config = WeekCardConfig.Instance.GetConfig(num);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			WeekCard valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.DiscountTexture;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return text;
	}

	public bool GetRedDotState()
	{
		return GetTargetCard()?.GetWeekCardRedDotState() ?? false;
	}

	public int? GetPayGiftId()
	{
		return GetTargetPayGift()?.Id;
	}

	public int? GetPayShopGoodsId()
	{
		return GetTargetPayGift()?.GetPayShopGoods()?.GetGoodsId();
	}

	[AsyncStateMachine(typeof(_003CRequestInfo_003Ed__26))]
	public UniTask<bool> RequestInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestInfo_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestInfo_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnBuy()
	{
		int num = ResolveTargetWeekCardId();
		if (num != 0)
		{
			WeekCardConfig.Instance.GetConfig(num);
		}
		int? payGiftId = GetPayGiftId();
		if (payGiftId.HasValue)
		{
			PayGiftController.Instance.SdkPay(payGiftId.Value);
		}
	}

	[AsyncStateMachine(typeof(_003COnReceiveReward_003Ed__28))]
	public UniTask<bool> OnReceiveReward(int contentId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnReceiveReward_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.contentId = contentId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnReceiveReward_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnAfterShow()
	{
		(GetTargetPayGift()?.GetPayShopGoods())?.SaveRemindState((long)TimeUtil.Instance.GetServerTime());
	}
}
