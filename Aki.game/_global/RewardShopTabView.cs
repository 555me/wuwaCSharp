using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RewardShopTabView : UiTabViewBase
{
	private class EComponentDefine
	{
		public const int Scroll = 0;

		public const int RewardItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnShowAsyncImplementImplement_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardShopTabView _003C_003E4__this;

		private List<PayShopGoods> _003CdataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardShopTabView rewardShopTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CdataList_003E5__2 = MoonChasingRewardModel.Instance.GetShopDataList();
					List<IPayShopUnionData> list = new List<IPayShopUnionData>();
					List<PayShopGoods>.Enumerator enumerator = _003CdataList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PayShopGoods current = enumerator.Current;
							list.Add(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = rewardShopTabView.LoopScrollView.RefreshByDataAsync(list, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__3>(ref val2, ref this);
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
				MoonChasingRewardModel.Instance.ReadShopItemCheckFlag(_003CdataList_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdataList_003E5__2 = null;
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

	protected LoopScrollView<RewardShopGridItem, IPayShopUnionData> LoopScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		LoopScrollView = new LoopScrollView<RewardShopGridItem, IPayShopUnionData>(GetLoopScrollViewComponent(0), (AUIBaseActor)((UActorComponent)GetItem(1)).GetOwner(), InitItem);
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__3))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		(GetTabBehavior<UiTabSequence>()?.GetLevelSequencePlayer())?.PlayLevelSequenceByName("Start");
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(OnRefreshGoods));
		EventSystem.Instance.Add(EEventName.ShopVersionCodeChange, (Action)OnShopVersionCodeChange);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(OnRefreshGoods));
		EventSystem.Instance.Remove(EEventName.ShopVersionCodeChange, (Action)OnShopVersionCodeChange);
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType shopId, int tabId)
	{
		LoopScrollView.RefreshAllGridProxies();
	}

	private void OnShopVersionCodeChange()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayShopRefresh);
		Action value = () =>
		{
			UiManager.Instance.CloseView(EUiViewName.RewardMainView);
		};
		confirmBoxDataNew.FunctionMap[1] = value;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:RewardShopTabView 商品VersionCode不同步,打开弹窗", default(ReadOnlySpan<(string, object)>));
	}

	private RewardShopGridItem InitItem()
	{
		return new RewardShopGridItem();
	}
}
