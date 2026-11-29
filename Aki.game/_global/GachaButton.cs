using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GachaButton : UiPanelBase
{
	private enum EGachaButton
	{
		GachaBtn,
		ConsumeTexture,
		ConsumeText,
		GachaText,
		DiscountItem,
		DiscountText,
		DiscountSprite,
		PanelNum02,
		TextNum02,
		PanelTag
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaButton _003C_003E4__this;

		private UUIItem _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaButton gachaButton = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cpanel_003E5__2 = gachaButton.GetItem(9);
					gachaButton.TagItemA = new GachaDiscountTagItem();
					gachaButton.TagItemB = new GachaDiscountTagItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						gachaButton.TagItemA.CreateThenShowByResourceIdAsync("UiItem_LuckdrawTagA", _003Cpanel_003E5__2),
						gachaButton.TagItemB.CreateThenShowByResourceIdAsync("UiItem_LuckdrawTagB", _003Cpanel_003E5__2)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				gachaButton.TagItemA.SetUiActive(visibility: false);
				gachaButton.TagItemB.SetUiActive(visibility: false);
				_003Cpanel_003E5__2.SetUIActive(false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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

	private const long CLICKCD = 1000L;

	private GachaPoolData? GachaPoolData;

	public readonly int Times;

	private int ConsumeCount;

	private double LastOpenTime;

	private GachaDiscountTagItem? TagItemA;

	private GachaDiscountTagItem? TagItemB;

	public GachaButton(int times)
	{
		Times = times;
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(GachaBtn));
		BtnBindInfo = list2;
	}

	private void GachaBtn()
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		ProtoGachaInfo gachaInfo = GachaPoolData.GachaInfo;
		if (gachaInfo == null)
		{
			return;
		}
		if (gachaInfo.UsePoolId == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("GachaNoOption");
		}
		else
		{
			if (LastOpenTime != 0.0 && Time.Instance.Now - LastOpenTime <= 1000.0)
			{
				return;
			}
			LastOpenTime = Time.Instance.Now;
			(bool, EConfirmBoxConfigId?) tuple = GachaModel.Instance.CheckCountIsEnough(gachaInfo, Times);
			if (!tuple.Item1)
			{
				EConfirmBoxConfigId? item = tuple.Item2;
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(item.Value);
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				return;
			}
			int commonItemCount = InventoryModel.Instance.GetCommonItemCount(gachaInfo.ItemId);
			if (gachaInfo.Id == 5 && commonItemCount <= 0)
			{
				ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.GachaJumpToMail);
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
				return;
			}
			int num = ConsumeCount - commonItemCount;
			if (num <= 0)
			{
				GachaController.Instance.GachaRequest(gachaInfo.Id, Times, GachaPoolData.PoolInfo.Id);
				return;
			}
			ExchangeSimulation exchangeSimulation = ItemExchangeModel.Instance.CalculateConsume(gachaInfo.ItemId, num, 0, ignore: true);
			if (exchangeSimulation == null)
			{
				return;
			}
			CommonExchangeData exchangeData = new CommonExchangeData();
			exchangeData.InitByItemId(gachaInfo.ItemId);
			if (CommonConfig.Instance.GetBetaBlockRecharge() == true)
			{
				ConfirmBoxDataNew confirmBoxDataNew3 = new ConfirmBoxDataNew(EConfirmBoxConfigId.BetaDisableGacha);
				confirmBoxDataNew3.SetTextArgs(exchangeData.GetDestName());
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew3);
				return;
			}
			ConfirmBoxDataNew confirmBoxDataNew4 = new ConfirmBoxDataNew(EConfirmBoxConfigId.GachaCurrency);
			confirmBoxDataNew4.SetTextArgs(num.ToString(), exchangeData.GetDestName(), exchangeSimulation.ConsumeCount.ToString(), exchangeData.GetSrcName());
			confirmBoxDataNew4.FunctionMap.Add(2, () =>
			{
				ExChangeSecondCurrency(exchangeData, exchangeSimulation.ExChangeTime, exchangeSimulation.ConsumeCount);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew4);
		}
	}

	private void ExChangeSecondCurrency(CommonExchangeData exchangeData, int exChangeTime, int needSecondCount)
	{
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(exchangeData.GetSrcItemId());
		if (commonItemCount >= needSecondCount)
		{
			ItemExchangeController.Instance.ItemExchangeRequest(exchangeData.GetDestItemId(), exChangeTime, needPop: false, (int itemId, int itemCount) =>
			{
				//IL_0058: Unknown result type (might be due to invalid IL or missing references)
				if (InventoryModel.Instance.GetCommonItemCount(exchangeData.GetDestItemId()) >= exChangeTime)
				{
					GachaController.Instance.GachaRequest(GachaPoolData.GachaInfo.Id, Times, GachaPoolData.PoolInfo.Id);
				}
			});
			return;
		}
		ExchangeSimulation exchangeSimulation = ItemExchangeModel.Instance.CalculateConsume(exchangeData.GetSrcItemId(), needSecondCount - commonItemCount, 0, ignore: true);
		if (exchangeSimulation != null)
		{
			CommonExchangeData nextExchangeData = new CommonExchangeData();
			nextExchangeData.InitByItemId(exchangeData.GetSrcItemId());
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SecondCurrency);
			confirmBoxDataNew.SetTextArgs(nextExchangeData.GetDestName(), nextExchangeData.GetSrcName(), nextExchangeData.GetDestName());
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				ExChangeFirstCurrency(nextExchangeData, exchangeSimulation.ExChangeTime, exchangeSimulation.ConsumeCount);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void ExChangeFirstCurrency(CommonExchangeData exchangeData, int exChangeTime, int needSecondCount)
	{
		if (InventoryModel.Instance.GetCommonItemCount(exchangeData.GetSrcItemId()) >= needSecondCount)
		{
			ItemExchangeController.Instance.ItemExchangeRequest(exchangeData.GetDestItemId(), exChangeTime);
		}
		else
		{
			ConfirmBoxController.Instance.ShowFirstCurrencyConfirm();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(GachaPoolData data, EffectiveGachaButtonInfo buttonInfo)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		GachaPoolData = data;
		ConsumeCount = buttonInfo.Consume;
		ProtoGachaInfo gachaInfo = data.GachaInfo;
		if (InventoryConfig.Instance.GetItemConfigData(gachaInfo.ItemId) != null)
		{
			SetItemIcon(GetTexture(1), gachaInfo.ItemId);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "Text_GachaExChangeCountDescribe_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(ConsumeCount));
			LguiUtil.Instance.SetLocalText(GetText(3), "GachaText", new _003C_003Ez__ReadOnlySingleElementList<object>(Times.ToString()));
			if (buttonInfo.IsDiscount && buttonInfo.OriginConsume.HasValue)
			{
				GetItem(7).SetUIActive(true);
				GetText(8).SetText(buttonInfo.OriginConsume.Value.ToString(), true);
			}
			else
			{
				GetItem(7).SetUIActive(false);
			}
			int id = data.PoolInfo.Id;
			GachaDefine.EGachaViewType? gachaViewType = GachaConfig.Instance.GetGachaViewType(id);
			if (gachaViewType == GachaDefine.EGachaViewType.NewPlayer)
			{
				Nullable gachaViewTypeConfig = GachaConfig.Instance.GetGachaViewTypeConfig((int)gachaViewType.Value);
				GetItem(4).SetUIActive(true);
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(5);
				GachaViewTypeInfo value = gachaViewTypeConfig.Value;
				instance.SetLocalTextNew(text, value.TagText);
				value = gachaViewTypeConfig.Value;
				FColor color = FColor.FromHex(value.TagColor);
				((UUIItem)GetSprite(6)).SetColor(color);
			}
			else
			{
				GetItem(4).SetUIActive(false);
			}
			RefreshTag(buttonInfo);
			if (gachaViewType == GachaDefine.EGachaViewType.NewPlayer)
			{
				GetItem(9).SetUIActive(true);
			}
		}
	}

	private void RefreshTag(EffectiveGachaButtonInfo buttonInfo)
	{
		UUIItem item = GetItem(9);
		GachaTagInfo customTag = buttonInfo.GetCustomTag();
		if (customTag != null)
		{
			item.SetUIActive(true);
			TagItemA.SetUiActive(visibility: false);
			TagItemB.SetUiActive(visibility: true);
			TagItemB.SetContent(customTag.Text);
			return;
		}
		TagItemB.SetUiActive(visibility: false);
		GachaTagInfo discountTag = buttonInfo.GetDiscountTag();
		if (discountTag != null)
		{
			item.SetUIActive(true);
			TagItemA.SetUiActive(visibility: true);
			if (discountTag.Kind == EGachaTagKind.Free)
			{
				TagItemA.SetLocalText("SaleTag_1");
				return;
			}
			TagItemA.SetLocalText("SaleTag_2", discountTag.DiscountPct.Value);
		}
		else
		{
			TagItemA.SetUiActive(visibility: false);
			item.SetUIActive(false);
		}
	}
}
