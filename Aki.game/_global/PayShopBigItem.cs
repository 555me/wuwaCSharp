using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PayShopBigItem : GridProxyAbstract<IPayShopUnionData>
{
	private class EComponents
	{
		public const int BtnBuy = 0;

		public const int TextureQuality = 1;

		public const int TextureIcon = 2;

		public const int TextName = 3;

		public const int TextLeftTimes = 4;

		public const int TextPrice = 5;

		public const int TextOriginalPrice = 6;

		public const int BtnHelp = 7;

		public const int ItemRedDot = 8;

		public const int ItemCountDown = 9;

		public const int TextCountDown = 10;

		public const int ItemStatePanel = 11;

		public const int ItemTagPanel = 12;

		public const int TexturePriceIcon = 13;

		public const int TextureTimeBg = 14;

		public const int GachaDescItem = 15;

		public const int GachaRewardText = 16;

		public const int GachaRewardPriceText = 17;

		public const int TextureQualityLine = 18;

		public const int TextureQualityLineLight = 19;

		public const int PurpleNiagaraEffect = 21;

		public const int PurpleStarEffect = 22;

		public const int GoldNiagaraEffect = 23;

		public const int GoldStarEffect = 24;

		public const int SpecialGoldNiagaraEffect = 25;

		public const int SpecialGoldStarEffect = 26;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBuildTag_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayShopBigItem _003C_003E4__this;

		public PayShopDefine.EPayShopTagType tagType;

		public Action callback;

		public bool inLeftTop;

		private PayShopTagItem _003CnewTagItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayShopBigItem payShopBigItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0195;
					}
					if (!payShopBigItem.TagConstructPromise.HasValue)
					{
						goto IL_008c;
					}
					val2 = payShopBigItem.TagConstructPromise.Value;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBuildTag_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_008c;
				IL_0195:
				val.GetResult();
				if (_003CnewTagItem_003E5__2 is PayShopExtraTagItem payShopExtraTagItem)
				{
					payShopExtraTagItem.Refresh(payShopBigItem.Data);
				}
				IEnumerator<PayShopDefine.EPayShopTagType> enumerator = PayShopDefine.payShopTagSortList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						PayShopDefine.EPayShopTagType current = enumerator.Current;
						if (payShopBigItem.TagItemMap.TryGetValue(current, out PayShopTagItem value) && value != null)
						{
							UUIItem? rootItem = value.GetRootItem();
							if (rootItem != null)
							{
								rootItem.SetAsLastHierarchy();
							}
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
				}
				callback();
				goto end_IL_000e;
				IL_008c:
				if (payShopBigItem.TagItemMap.TryGetValue(tagType, out PayShopTagItem value2) && value2 != null)
				{
					callback();
				}
				else
				{
					string tagResourceId = payShopBigItem.GetTagResourceId(tagType);
					if (!(tagResourceId == ""))
					{
						PayShopDefine.payShopTagTypeToExtraConstructor.TryGetValue(tagType, out Func<PayShopExtraTagItem> value3);
						_003CnewTagItem_003E5__2 = ((value3 != null) ? value3() : new PayShopTagItem());
						payShopBigItem.TagItemMap[tagType] = _003CnewTagItem_003E5__2;
						UUIItem parentItem = (inLeftTop ? payShopBigItem.GetItem(12) : payShopBigItem.GetItem(11));
						val2 = _003CnewTagItem_003E5__2.CreateThenShowByResourceIdAsync(tagResourceId, parentItem);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBuildTag_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_0195;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnewTagItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnewTagItem_003E5__2 = null;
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

	private const string NORMALCOLOR = "FFEF6FFF";

	private const string REDCOLOR = "F55E66FF";

	private IPayShopUnionData? Data;

	private PayShopItemBaseSt? DataSt;

	private readonly Dictionary<PayShopDefine.EPayShopTagType, PayShopTagItem?> TagItemMap = new Dictionary<PayShopDefine.EPayShopTagType, PayShopTagItem>();

	private Nullable TagConstructPromise;

	private IPriceData? CachePriceData;

	private Action<PayItemData>? OnClickRechargeCallback;

	private bool CurrentDiscountItemState;

	private int CurrentDiscountValue;

	private bool CurrentCountDownState = true;

	private EPayCountTimeType CountDownType;

	private string CurrentPriceColor = "";

	private int CurrentTagType;

	private List<int> PurpleEffectArray = new List<int> { 21, 22 };

	private List<int> GoldEffectArray = new List<int> { 23, 24 };

	private List<int> SpecialGoldEffectArray = new List<int> { 25, 26 };

	protected override void OnRegisterComponent()
	{
		int num = 26;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUITexture));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickExplainBtn));
		num++;
		span2[num] = (0, new Action(OnClickItem));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		((UUISelectableComponent)GetButton(0)).SetCanClickWhenDisable(true);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		((UUIItem)GetTexture(14)).SetUIActive(false);
	}

	public void SetOnClickRechargeCallback(Action<PayItemData> callback)
	{
		OnClickRechargeCallback = callback;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.DiscountShopTimerRefresh, (Action)OnDiscountShopTimerRefresh);
		EventSystem.Instance.Add<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
	}

	public override void Refresh(IPayShopUnionData? data, bool isSelected, int gridIndex)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			Data = data;
			if (data is PayShopGoods payShopGoods)
			{
				DataSt = payShopGoods.ConvertToPayShopBaseSt();
				(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = payShopGoods.GetCountDownData();
				CurrentCountDownState = countDownData.Item3 != 0.0;
				CountDownType = countDownData.Item1;
				CurrentDiscountItemState = payShopGoods.HasDiscount();
				CurrentDiscountValue = payShopGoods.GetDiscountNew();
			}
			else if (data is PayItemData source)
			{
				DataSt = PayItemModel.Instance.ConvertPayItemDataToPayShopItemBaseSt(source);
			}
			GetText(3).SetText(DataSt.ItemName, true);
			UUITexture texture = GetTexture(2);
			if (DataSt.StageImage != "")
			{
				string stageImage = DataSt.StageImage;
				SetTextureByPath(stageImage, texture);
			}
			else
			{
				SetItemIcon(texture, DataSt.ItemId);
			}
			RefreshQualityTexture(DataSt.Quality, DataSt.QualityType);
			RefreshEffect(DataSt.Quality, DataSt.QualityType);
			int monthCardShopId = PayShopConfig.Instance.GetMonthCardShopId();
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(DataSt.Id == monthCardShopId);
			UUITexture texture2 = GetTexture(13);
			IPriceData priceData = DataSt.PriceData;
			if (DataSt.IsDirect || priceData.NowPrice == 0)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			else
			{
				((UUIItem)texture2).SetUIActive(true);
				SetItemIcon(texture2, priceData.CurrencyId);
			}
			RefreshOriginalPriceText();
			RefreshPrice();
			RefreshGachaDescItem();
			RefreshLeftTimesText();
			RefreshRedDot();
			RefreshCommonItem();
			RefreshRechargeItem();
		}
	}

	private void RefreshQualityTexture(int quality, EItemQualityType qualityType)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		Nullable qualityConfig = ItemConfig.Instance.GetQualityConfig(quality);
		string text = "";
		string text2 = "";
		string text3 = "";
		QualityInfo value;
		if (qualityType == EItemQualityType.Item)
		{
			value = qualityConfig.Value;
			text = value.PayShopQualityTexture;
			value = qualityConfig.Value;
			text2 = value.PayShopQualityLightTexture;
			value = qualityConfig.Value;
			text3 = value.PayShopLineColor;
		}
		else
		{
			value = qualityConfig.Value;
			text = value.PayShopItemQualityTexture;
			value = qualityConfig.Value;
			text2 = value.PayShopItemQualityLightTexture;
			value = qualityConfig.Value;
			text3 = value.PayShopItemLineColor;
		}
		SetTextureByPath(text, GetTexture(1));
		SetTextureByPath(text2, GetTexture(19));
		((UUIItem)GetTexture(18)).SetColor(FColor.FromHex(text3));
	}

	public void RefreshCommonItem()
	{
		if (Data != null && !(Data is PayItemData))
		{
			RefreshCommonItemTag((PayShopGoods)Data);
			RefreshShopItemState((PayShopGoods)Data);
			RefreshDiscount((PayShopGoods)Data);
			RefreshCountDown((PayShopGoods)Data);
			RefreshTotalScoreTagForGoods((PayShopGoods)Data);
		}
	}

	public void RefreshRechargeItem()
	{
		if (Data != null && !(Data is PayShopGoods))
		{
			RefreshRechargeItemTag((PayItemData)Data);
			RefreshTotalScoreTagForItem((PayItemData)Data);
		}
	}

	private void RefreshDiscount(PayShopGoods data)
	{
		if (CurrentTagType != 0)
		{
			if (TagItemMap.TryGetValue(PayShopDefine.EPayShopTagType.Discount, out PayShopTagItem value))
			{
				value?.SetUiActive(visibility: false);
			}
		}
		else
		{
			bool isVisible = data.HasDiscount();
			SetTagVisible(PayShopDefine.EPayShopTagType.Discount, isVisible, callback);
		}
		void callback()
		{
			if (TagItemMap.TryGetValue(PayShopDefine.EPayShopTagType.Discount, out PayShopTagItem value2))
			{
				int discountNew = data.GetDiscountNew();
				value2?.SetText(StringUtils.Format("+{0}%", new string[1] { discountNew.ToString() }));
				bool maskVisible = (data.IsLimitGoods() && data.IsSoldOut()) || !data.IfCanBuy();
				value2?.SetMaskVisible(maskVisible);
			}
		}
	}

	private void RefreshTotalScoreTagForGoods(PayShopGoods data)
	{
		SetTagVisible(PayShopDefine.EPayShopTagType.TotalTopUp, data.GetIfShowTotalTopUpScore(), callback);
		static void callback()
		{
		}
	}

	private void RefreshTotalScoreTagForItem(PayItemData data)
	{
		SetTagVisible(PayShopDefine.EPayShopTagType.TotalTopUp, data.GetIfShowTotalTopUpScore(), callback);
		static void callback()
		{
		}
	}

	private void RefreshCountDown(PayShopGoods data)
	{
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = data.GetCountDownData();
		IPayShowCountDownRemainTime countDownText;
		(CountDownType, countDownText, _) = countDownData;
		if (countDownData.Item3 == 0.0)
		{
			GetItem(9).SetUIActive(false);
			((UUIItem)GetTexture(14)).SetUIActive(false);
		}
		else
		{
			SetCountDownText(countDownText);
		}
	}

	private void SetCountDownText(IPayShowCountDownRemainTime countDownTime)
	{
		GetItem(9).SetUIActive(true);
		((UUIItem)GetTexture(14)).SetUIActive(true);
		UUIText text = GetText(10);
		if (countDownTime is PayShowCountDownRemainTime<string> val)
		{
			text.SetText(val.Value, true);
		}
		else if (countDownTime is PayShowCountDownRemainTime<RemainTime> val2)
		{
			LguiUtil.Instance.SetLocalText(text, val2.Value.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.Value.TimeValue));
		}
	}

	private void RefreshShopItemState(PayShopGoods data)
	{
		bool isVisible = data.IsLimitGoods() && data.IsSoldOut();
		SetTagVisible(PayShopDefine.EPayShopTagType.SoldOut, isVisible, callback, inLeftTop: false);
		bool isVisible2 = !data.IfCanBuy();
		SetTagVisible(PayShopDefine.EPayShopTagType.Lock, isVisible2, callback2, inLeftTop: false);
		void callback()
		{
			if (TagItemMap.TryGetValue(PayShopDefine.EPayShopTagType.SoldOut, out PayShopTagItem value))
			{
				value?.SetText(data.GetDownTipsText());
			}
		}
		void callback2()
		{
			if (TagItemMap.TryGetValue(PayShopDefine.EPayShopTagType.Lock, out PayShopTagItem value))
			{
				value?.SetText(data.GetDownTipsText());
			}
		}
	}

	private void RefreshCommonItemTag(PayShopGoods data)
	{
		int tagId = data.GetDiscountLabel();
		if (CurrentTagType != tagId)
		{
			SetTagVisible((PayShopDefine.EPayShopTagType)CurrentTagType, isVisible: false, () =>
			{
			});
			CurrentTagType = tagId;
		}
		bool isVisible = tagId > 0 && data.InLabelShowTime();
		SetTagVisible((PayShopDefine.EPayShopTagType)CurrentTagType, isVisible, callback);
		void callback()
		{
			string shopDiscountLabel = PayShopConfig.Instance.GetShopDiscountLabel(tagId);
			if (TagItemMap.TryGetValue((PayShopDefine.EPayShopTagType)CurrentTagType, out PayShopTagItem value))
			{
				value?.SetTextByTextId(shopDiscountLabel);
				bool maskVisible = (data.IsLimitGoods() && data.IsSoldOut()) || !data.IfCanBuy();
				value?.SetMaskVisible(maskVisible);
			}
		}
	}

	private void RefreshRechargeItemTag(PayItemData data)
	{
		bool canSpecialBonus = data.CanSpecialBonus;
		SetTagVisible(PayShopDefine.EPayShopTagType.RechargeGiven, canSpecialBonus, callback);
		bool isVisible = data.BonusItemCount > 0 && !canSpecialBonus;
		SetTagVisible(PayShopDefine.EPayShopTagType.RechargeDouble, isVisible, callback2);
		void callback()
		{
			if (TagItemMap.TryGetValue(PayShopDefine.EPayShopTagType.RechargeGiven, out PayShopTagItem value))
			{
				value?.SetTextByTextId("Text_FirstBonus2_Text", data.SpecialBonusItemCount);
			}
		}
		void callback2()
		{
			if (TagItemMap.TryGetValue(PayShopDefine.EPayShopTagType.RechargeDouble, out PayShopTagItem value))
			{
				value?.SetTextByTextId("Text_DefaultBonus_Text", data.BonusItemCount);
			}
		}
	}

	private void RefreshGachaDescItem()
	{
		if (!PayShopModel.Instance.BusinessCompliance)
		{
			GetItem(15).SetUIActive(false);
			return;
		}
		double num = ((DataSt.GachaAverageCount != null) ? DataSt.GachaAverageCount() : 0.0);
		bool flag = num > 0.0;
		GetItem(15).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(16), "DisclaimerNumText", new _003C_003Ez__ReadOnlySingleElementList<object>(num.ToString()));
			LguiUtil.Instance.SetLocalTextNew(GetText(17), "DisclaimerText", new _003C_003Ez__ReadOnlySingleElementList<object>((DataSt.GachaPrice != null) ? DataSt.GachaPrice() : ""));
		}
	}

	private void SetTagVisible(PayShopDefine.EPayShopTagType tagType, bool isVisible, Action callback, bool inLeftTop = true)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		PayShopTagItem value = null;
		TagItemMap.TryGetValue(tagType, out value);
		if (isVisible && value == null)
		{
			UniTask val = BuildTag(tagType, callback, inLeftTop);
			TagConstructPromise = val.Preserve();
		}
		value?.SetUiActive(isVisible);
		PayShopExtraTagItem payShopExtraTagItem = value as PayShopExtraTagItem;
		if ((payShopExtraTagItem != null) & isVisible)
		{
			payShopExtraTagItem.Refresh(Data);
		}
		callback();
	}

	[AsyncStateMachine(typeof(_003CBuildTag_003Ed__36))]
	private UniTask BuildTag(PayShopDefine.EPayShopTagType tagType, Action callback, bool inLeftTop = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CBuildTag_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tagType = tagType;
		obj.callback = callback;
		obj.inLeftTop = inLeftTop;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBuildTag_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private string GetTagResourceId(PayShopDefine.EPayShopTagType tagType)
	{
		if (tagType == PayShopDefine.EPayShopTagType.TotalTopUp)
		{
			return TotalTopUpController.Instance?.GetCurrentTagResourcesId() ?? "";
		}
		return PayShopDefine.payShopTagTypeToResourceId[tagType];
	}

	private void RefreshOriginalPriceText()
	{
		UUIText text = GetText(6);
		IPriceData priceData = DataSt.PriceData;
		if (priceData == null || !priceData.OriginalPrice.HasValue || !priceData.InDiscountTime)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		text.SetText("<s>" + priceData.OriginalPrice + "</s>", true);
	}

	private void RefreshPrice()
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		string text = "FFEF6FFF";
		if (!DataSt.IsDirect && DataSt.PriceData.OwnNumber() < DataSt.PriceData.NowPrice)
		{
			text = "F55E66FF";
		}
		if (CachePriceData != null && CachePriceData == DataSt.PriceData && CurrentPriceColor == text)
		{
			return;
		}
		CurrentPriceColor = text;
		CachePriceData = DataSt?.PriceData;
		UUIText text2 = GetText(5);
		if (DataSt.IsDirect)
		{
			string text3 = DataSt.GetDirectPriceTextFunc?.Invoke();
			if (text3 != null)
			{
				string text4 = text3;
				text2.SetText(text4, true);
				((UUIItem)text2).SetColor(FColor.FromHex(text));
			}
		}
		else
		{
			IPriceData priceData = DataSt.PriceData;
			if (priceData.NowPrice == 0)
			{
				text2.ShowTextNew("ShopDiscountLabel_4");
			}
			else
			{
				text2.SetText(priceData.NowPrice.ToString(), true);
			}
			((UUIItem)text2).SetColor(FColor.FromHex(text));
		}
	}

	private void RefreshLeftTimesText()
	{
		UUIText text = GetText(4);
		string text2 = DataSt.GetShopTipsText?.Invoke();
		if (CountDownType != EPayCountTimeType.Resell && !StringUtils.IsEmpty(text2))
		{
			((UUIItem)text).SetUIActive(true);
			text.SetText(text2, true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	public void RefreshRedDot()
	{
		if (DataSt.RedDotExistFunc != null)
		{
			GetItem(8).SetUIActive(DataSt.RedDotExistFunc());
		}
		else
		{
			GetItem(8).SetUIActive(false);
		}
	}

	private void RefreshEffect(int quality, EItemQualityType qualityType)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (qualityType == EItemQualityType.PayShop)
		{
			list = SpecialGoldEffectArray;
			list2.AddRange(PurpleEffectArray);
			list2.AddRange(GoldEffectArray);
		}
		else if (quality == 4)
		{
			list = PurpleEffectArray;
			list2.AddRange(GoldEffectArray);
			list2.AddRange(SpecialGoldEffectArray);
		}
		else
		{
			list = GoldEffectArray;
			list2.AddRange(PurpleEffectArray);
			list2.AddRange(SpecialGoldEffectArray);
		}
		foreach (int item3 in list)
		{
			UUIItem? item = GetItem(item3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		foreach (int item4 in list2)
		{
			UUIItem? item2 = GetItem(item4);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.DiscountShopTimerRefresh, (Action)OnDiscountShopTimerRefresh);
		EventSystem.Instance.Remove(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnPayItemSuccess));
	}

	private void OnDiscountShopTimerRefresh()
	{
		if (Data != null && IsUiActiveInHierarchy())
		{
			RefreshCommonItem();
			RefreshRechargeItem();
			RefreshOriginalPriceText();
			RefreshPrice();
			RefreshGachaDescItem();
			RefreshLeftTimesText();
			RefreshRedDot();
			if (Data is PayShopGoods data && (IsCountDownChange(data) || IsDiscountChange(data)))
			{
				TryEmitRefreshTips();
			}
		}
	}

	private bool IsCountDownChange(PayShopGoods data)
	{
		double item = data.GetCountDownData().Item3;
		if (item == 0.0 && CurrentCountDownState)
		{
			CurrentCountDownState = false;
			return true;
		}
		if (item != 0.0 && !CurrentCountDownState)
		{
			CurrentCountDownState = true;
			return true;
		}
		return false;
	}

	private bool IsDiscountChange(PayShopGoods data)
	{
		bool flag = data.HasDiscount();
		if (flag && !CurrentDiscountItemState)
		{
			CurrentDiscountItemState = true;
			return true;
		}
		if (!flag && CurrentDiscountItemState)
		{
			CurrentDiscountItemState = false;
			return true;
		}
		int discountNew = data.GetDiscountNew();
		if (discountNew != 0 && discountNew != CurrentDiscountValue)
		{
			CurrentDiscountValue = discountNew;
			return true;
		}
		return false;
	}

	protected void TryEmitRefreshTips()
	{
		PayShopController.Instance.ClosePayShopGoodDetailPopView();
		if (!ConfirmBoxController.Instance.CheckIsConfirmBoxOpen() && !(Data is PayItemData))
		{
			EventSystem.Instance.Emit(EEventName.RefreshPayShop, (int)((PayShopGoods)Data).PayShopId, p2: true);
		}
	}

	private void OnPayItemSuccess(PayItemSuccess notify)
	{
		if (!(Data is PayShopGoods) && notify.PayItemId == ((PayItemData)Data).PayItemId)
		{
			((PayItemData)Data).CanSpecialBonus = false;
			Refresh(Data, isSelected: false, 0);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("订单号", notify.OrderId);
			buffer[1] = ("道具id", notify.ItemId);
			buffer[2] = ("道具数量", notify.ItemCount);
			instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:ShopItem 充值成功,道具到账", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void OnClickExplainBtn()
	{
		HelpController.Instance.OpenHelpById(9);
	}

	private void OnClickItem()
	{
		if (Data is PayItemData payItemData)
		{
			Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:ShopItem 点击充值", new ReadOnlySpan<(string, object)>(("Id", (object)payItemData.PayItemId)));
			PayItemController.Instance.SdkPay(payItemData.PayItemId);
			OnClickRechargeCallback?.Invoke(payItemData);
		}
		else if (Data is PayShopGoods payShopGoods)
		{
			Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:ShopItem 点击商品", new ReadOnlySpan<(string, object)>(("Id", (object)payShopGoods.GetGoodsData().Id)));
			PayShopController.Instance.OpenBuyViewByGoodsId(payShopGoods);
		}
	}
}
