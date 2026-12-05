using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseShopGoodsPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int SpriteShopIcon = 0;

		public const int TextShopTitle = 1;

		public const int SpriteShopIconBg = 2;

		public const int ItemPanel = 3;

		public const int ItemPanelToggle = 4;

		public const int ScrollView = 5;

		public const int BtnConfirm = 6;

		public const int ItemCaption = 7;

		public const int TextLimit = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseShopGoodsPanel _003C_003E4__this;

		private TrapDefenseShopGoodsListData _003CitemList_003E5__2;

		private TrapDefenseShopGoodsListData _003CbuffList_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseShopGoodsPanel trapDefenseShopGoodsPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CitemList_003E5__2 = new TrapDefenseShopGoodsListData
					{
						Type = ETrapDefenseShopGoodsType.Item,
						GoodsList = new List<ITrapDefenseShopGoods>(TrapDefenseModel.Instance.ShopData.ItemGoodsList)
					};
					_003CbuffList_003E5__3 = new TrapDefenseShopGoodsListData
					{
						Type = ETrapDefenseShopGoodsType.Buff,
						GoodsList = new List<ITrapDefenseShopGoods>(TrapDefenseModel.Instance.ShopData.BuffGoodsList)
					};
					List<TrapDefenseShopGoodsListData> list = new List<TrapDefenseShopGoodsListData>();
					if (_003CitemList_003E5__2.GoodsList.Count > 0)
					{
						list.Add(_003CitemList_003E5__2);
					}
					if (_003CbuffList_003E5__3.GoodsList.Count > 0)
					{
						list.Add(_003CbuffList_003E5__3);
					}
					UniTask val = trapDefenseShopGoodsPanel.ScrollView.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__4>(ref val2, ref this);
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
				ITrapDefenseShopGoods trapDefenseShopGoods;
				if (_003CitemList_003E5__2.GoodsList.Count > 0)
				{
					trapDefenseShopGoods = _003CitemList_003E5__2.GoodsList[0];
				}
				else
				{
					trapDefenseShopGoods = ((_003CbuffList_003E5__3.GoodsList.Count > 0) ? _003CbuffList_003E5__3.GoodsList[0] : null);
				}
				if (trapDefenseShopGoods != null && TrapDefenseModel.Instance.ViewModelShop.SelectedGoods == null)
				{
					TrapDefenseModel.Instance.ViewModelShop.SelectGoods(trapDefenseShopGoods);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemList_003E5__2 = null;
				_003CbuffList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemList_003E5__2 = null;
			_003CbuffList_003E5__3 = null;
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

	private GenericScrollViewNew<TrapDefenseShopGoodsContainerItem, TrapDefenseShopGoodsListData> ScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollViewNew<TrapDefenseShopGoodsContainerItem, TrapDefenseShopGoodsListData>(GetScrollViewWithScrollbar(5), () => new TrapDefenseShopGoodsContainerItem());
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__4))]
	public UniTask RefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
