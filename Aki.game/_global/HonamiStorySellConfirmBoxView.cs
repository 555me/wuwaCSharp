using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStorySellConfirmBoxView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EHonamiSellConfirmComponents
	{
		TextTitle,
		ConfirmButton,
		LoopScrollView,
		ScrollItem,
		ConfirmText,
		CancelButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStorySellConfirmBoxView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStorySellConfirmBoxView honamiStorySellConfirmBoxView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStorySellConfirmBoxView.CancelButton = new ButtonItem();
					honamiStorySellConfirmBoxView.ConfirmButton = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						honamiStorySellConfirmBoxView.CancelButton.CreateThenShowByActorAsync(((UActorComponent)honamiStorySellConfirmBoxView.GetItem(5)).GetOwner()),
						honamiStorySellConfirmBoxView.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)honamiStorySellConfirmBoxView.GetItem(1)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				honamiStorySellConfirmBoxView.CancelButton.SetFunction(honamiStorySellConfirmBoxView.OnClickCancelButton);
				honamiStorySellConfirmBoxView.CancelButton.SetShowText("HonamiStory_SellingOptionsCancel");
				honamiStorySellConfirmBoxView.ConfirmButton.SetFunction(honamiStorySellConfirmBoxView.OnClickConfirmButton);
				honamiStorySellConfirmBoxView.ConfirmButton.SetShowText("HonamiStory_ClickSell");
				AActor owner = ((UActorComponent)honamiStorySellConfirmBoxView.GetItem(3)).GetOwner();
				AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
				honamiStorySellConfirmBoxView.LoopScrollView = new LoopScrollView<HonamiStorySellConfirmBoxItem, IHonamiStoryItemSellItemInfo>(honamiStorySellConfirmBoxView.GetLoopScrollViewComponent(2), gridActor, honamiStorySellConfirmBoxView.OnGridProxyCreate);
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

	private List<IHonamiStoryItemSellInfo> SellItemList = new List<IHonamiStoryItemSellInfo>();

	private Action SellCallback = () =>
	{
	};

	private ButtonItem? ConfirmButton;

	private ButtonItem? CancelButton;

	private LoopScrollView<HonamiStorySellConfirmBoxItem, IHonamiStoryItemSellItemInfo>? LoopScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		IHonamiStorySellConfirmBoxOpenParam honamiStorySellConfirmBoxOpenParam = (IHonamiStorySellConfirmBoxOpenParam)OpenParam;
		SellItemList = honamiStorySellConfirmBoxOpenParam.SellItemList;
		SellCallback = honamiStorySellConfirmBoxOpenParam.SellCallback;
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		List<IHonamiStoryItemSellItemInfo> list = new List<IHonamiStoryItemSellItemInfo>();
		int num = 0;
		Dictionary<HonamiStoryItemDataBase, int> dictionary = new Dictionary<HonamiStoryItemDataBase, int>();
		foreach (IHonamiStoryItemSellInfo sellItem in SellItemList)
		{
			HonamiStoryItemDataBase itemData = sellItem.ItemData;
			if (dictionary.TryGetValue(itemData, out var value))
			{
				dictionary[itemData] = value + 1;
			}
			else
			{
				dictionary[itemData] = 1;
			}
		}
		foreach (KeyValuePair<HonamiStoryItemDataBase, int> item in dictionary)
		{
			HonamiStoryItemDataBase key = item.Key;
			int value2 = item.Value;
			list.Add(new HonamiStoryItemSellItemInfo
			{
				ItemData = key,
				Number = value2
			});
			num += key.GetSellPrice() * value2;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "HonamiStory_SumPriceConfirmText", new _003C_003Ez__ReadOnlySingleElementList<object>(num.ToString()));
		LoopScrollView.RefreshByData(list);
	}

	private void OnClickConfirmButton(int _)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(HonamiStoryController.Instance.RequestHonamiStorySellItem(SellItemList), (Action<bool>)((bool flag) =>
		{
			SellCallback();
			CloseMe();
		}));
	}

	private void OnClickCancelButton(int _)
	{
		CloseMe();
	}

	private HonamiStorySellConfirmBoxItem OnGridProxyCreate()
	{
		return new HonamiStorySellConfirmBoxItem();
	}
}
