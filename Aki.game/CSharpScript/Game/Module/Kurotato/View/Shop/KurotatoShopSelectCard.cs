using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.View.AttrSelect;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Shop;

public class KurotatoShopSelectCard : GridProxyAbstract<IKurotatoShopSelectCardData>
{
	private class EChildComp
	{
		public const int CardInfoItem = 0;

		public const int ButtonConfirm = 1;

		public const int TextureItemIcon = 2;

		public const int TextNum = 3;

		public const int PanelDone = 4;

		public const int TextDiscount = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoShopSelectCard _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoShopSelectCard kurotatoShopSelectCard = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoShopSelectCard.CardInfoItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoShopSelectCard.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private IKurotatoShopSelectCardData? Data;

	private readonly KurotatoCardInfoItem CardInfoItem = new KurotatoCardInfoItem();

	private Action<int>? ConfirmCb;

	private Action<int, EToggleState>? BuildTagClickCb;

	private Action<int, bool, IReadOnlyList<IKurotatoAttrPreviewDelta>>? AttrPreviewCb;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickConfirm));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetConfirmCb(Action<int> cb)
	{
		ConfirmCb = cb;
	}

	public void SetBuildTagClickCb(Action<int, EToggleState> cb)
	{
		BuildTagClickCb = cb;
	}

	public void SetAttrPreviewCb(Action<int, bool, IReadOnlyList<IKurotatoAttrPreviewDelta>> cb)
	{
		AttrPreviewCb = cb;
	}

	public void ClearAttrPreviewSelection()
	{
		CardInfoItem.ClearAttrPreviewSelection();
	}

	public override void Refresh(IKurotatoShopSelectCardData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshCardInfo();
	}

	public void RefreshCurrencyState()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			int currencyCount = KurotatoModel.Instance.BattleData.GetCurrencyCount();
			((UUISelectableComponent)GetButton(1)).SetSelfInteractive(currencyCount >= Data.Cost);
			UUIText text = GetText(3);
			bool flag = currencyCount < Data.Cost;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
	}

	public void SetComposeUpgradeVisible(bool visible)
	{
		CardInfoItem.SetComposeUpgradeVisible(visible);
	}

	public void RefreshBuildTagLevel()
	{
		CardInfoItem.RefreshBuildTagLevel();
	}

	public void RefreshHoldNum()
	{
		CardInfoItem.RefreshHoldNum();
	}

	private void RefreshCardInfo()
	{
		CardInfoItem.Refresh(new KurotatoCardItemData
		{
			Id = Data.Id,
			SelectionId = Data.SelectionId,
			HasBuy = Data.HasBuy,
			IsRecommend = Data.IsRecommend,
			CardType = Data.CardType,
			HasLock = Data.IsLock,
			ShowLock = true,
			Cost = Data.Cost
		});
		CardInfoItem.SetLockToggleCb(OnToggleClickLock);
		CardInfoItem.SetBuildTagClickCb(OnClickBuildTag);
		CardInfoItem.SetAttrPreviewCb(OnAttrPreview);
		GetText(3).SetText(Data.Cost.ToString(), true);
		GetItem(4).SetUIActive(Data.HasBuy);
		((ULGUIBehaviour)GetButton(1)).GetRootComponent().SetUIActive(!Data.HasBuy);
		GetText(5).SetText(Data.OriginalCost.ToString(), true);
		((UUIItem)GetText(5)).SetUIActive(Data.OriginalCost > Data.Cost);
		RefreshCurrencyState();
	}

	private void OnClickConfirm()
	{
		if (KurotatoModel.Instance.BattleData.GetCurrencyCount() >= Data.Cost)
		{
			ConfirmCb?.Invoke(Data.SelectionId);
		}
	}

	private void OnToggleClickLock(int selectionId, bool isLock)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoShopRewardLock(selectionId));
	}

	public void ClearBuildTagSelection()
	{
		CardInfoItem.ClearBuildTagSelection();
	}

	public void CloseBuildInfo()
	{
		CardInfoItem.CloseBuildInfo();
	}

	public int GetSelectionId()
	{
		return Data?.SelectionId ?? 0;
	}

	private void OnClickBuildTag(EToggleState state)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		BuildTagClickCb?.Invoke(Data.SelectionId, state);
	}

	private void OnAttrPreview(bool active, IReadOnlyList<IKurotatoAttrPreviewDelta> deltas)
	{
		AttrPreviewCb?.Invoke(Data.SelectionId, active, deltas);
	}

	public bool IsRecommend()
	{
		return Data?.IsRecommend ?? false;
	}

	public bool HasBuildTag()
	{
		return CardInfoItem.HasBuildTag();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "ShopCard":
		{
			UUIItem rootItem = GetRootItem();
			if (rootItem == null)
			{
				return null;
			}
			return new UUIItem[2] { rootItem, rootItem };
		}
		case "ShopRecommend":
		case "ShopCardLock":
		case "ShopBuildTag":
		case "ShopCardDes":
			return CardInfoItem.GetGuideUiItemAndUiItemForShowEx(configParams);
		default:
			return null;
		}
	}
}
