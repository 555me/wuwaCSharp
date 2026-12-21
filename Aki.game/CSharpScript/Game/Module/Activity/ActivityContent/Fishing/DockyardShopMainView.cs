using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardShopMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int TabComponent = 1;

		public const int ShopTabItem = 2;

		public const int BuyTabItem = 3;

		public const int PlotItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitPlotPanel_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardShopMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardShopMainView dockyardShopMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int dockId = FishingModel.Instance.DockId;
					FishingPort fishingPortConfig = FishingConfig.Instance.GetFishingPortConfig(dockId);
					dockyardShopMainView.PlotPanel = new DockyardShopPlotPanel();
					dockyardShopMainView.PlotPanel.EntityId = fishingPortConfig.NpcEntityConfigId;
					UniTask val = dockyardShopMainView.PlotPanel.CreateByActorAsync(((UActorComponent)dockyardShopMainView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPlotPanel_003Ed__17>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTabComponent_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardShopMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardShopMainView dockyardShopMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dockyardShopMainView.TabViewComponent = new TabViewComponent<UiDynamicTab>(dockyardShopMainView.GetItem(1));
					dockyardShopMainView.TabDataList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.DockyardShopMainView);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dockyardShopMainView.InitTabItem(dockyardShopMainView.GetItem(2)),
						dockyardShopMainView.InitTabItem(dockyardShopMainView.GetItem(3))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTabComponent_003Ed__16>(ref val2, ref this);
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
				dockyardShopMainView.RefreshBuyTabItemRedDot();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTabItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardShopMainView _003C_003E4__this;

		public UUIItem uiItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardShopMainView dockyardShopMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					DockyardShopTabItem dockyardShopTabItem = new DockyardShopTabItem();
					dockyardShopTabItem.GridIndex = dockyardShopMainView.TabItemList.Count;
					dockyardShopTabItem.SetSelectedCallBack(dockyardShopMainView.ToggleCallback);
					dockyardShopTabItem.SetCanExecuteChange(dockyardShopMainView.CanExecuteChange);
					dockyardShopMainView.TabItemList.Add(dockyardShopTabItem);
					UniTask val = dockyardShopTabItem.CreateThenShowByActorAsync(((UActorComponent)uiItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTabItem_003Ed__15>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardShopMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardShopMainView dockyardShopMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dockyardShopMainView.InitCaption();
					dockyardShopMainView.InitUiBlur();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dockyardShopMainView.InitTabComponent(),
						dockyardShopMainView.InitPlotPanel()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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
				dockyardShopMainView.SellViewModel.RegisterMainView(dockyardShopMainView);
				if (dockyardShopMainView.OpenParam is EDockyardShopTabType index)
				{
					dockyardShopMainView.TabItemList[(int)index].SetToggleState((EToggleState)1, bFire: true);
				}
				else if (!dockyardShopMainView.SellViewModel.HasFishingCanSell)
				{
					dockyardShopMainView.TabItemList[1].SetToggleState((EToggleState)1, bFire: true);
				}
				else
				{
					dockyardShopMainView.TabItemList[0].SetToggleState((EToggleState)1, bFire: true);
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshCurrency_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EUiTabViewName viewName;

		public DockyardShopMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardShopMainView dockyardShopMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				if (num != 1)
				{
					UniTask val2;
					if (viewName == EUiTabViewName.DockyardBuyTabView)
					{
						dockyardShopMainView.CaptionItem.SetCloseCallBack(dockyardShopMainView.CloseClick);
						int shopId = DockyardModel.Instance.ShopId;
						List<int> payShopInfoMoney = PayShopModel.Instance.GetPayShopInfoMoney((PayShopDefine.EPayShopTabType)shopId);
						val2 = dockyardShopMainView.CaptionItem.SetCurrencyItemList(payShopInfoMoney.ToArray());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrency_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_00c4;
					}
					dockyardShopMainView.CaptionItem.SetCloseCallBack(dockyardShopMainView.SellViewModel.CloseClick);
					val2 = dockyardShopMainView.CaptionItem.SetCurrencyItemList(new int[1] { 27 });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrency_003Ed__13>(ref val, ref this);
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
				List<CommonCurrencyItem>.Enumerator enumerator = dockyardShopMainView.CaptionItem.GetCurrencyItemList().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.SetTextureClickCheckFunction(dockyardShopMainView.SellViewModel.CheckCurrencyItemClick);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				goto end_IL_000e;
				IL_00c4:
				val.GetResult();
				enumerator = dockyardShopMainView.CaptionItem.GetCurrencyItemList().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.SetTextureClickCheckFunction(dockyardShopMainView.SellViewModel.CheckCurrencyItemClick);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				end_IL_000e:;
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

	protected PopupCaptionItem CaptionItem;

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	protected List<DockyardShopTabItem> TabItemList = new List<DockyardShopTabItem>();

	protected List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	protected int CurrentTabIndex = -1;

	protected DockyardShopTabViewModel SellViewModel = new DockyardShopTabViewModel();

	protected DockyardShopPlotPanel PlotPanel;

	protected TsUiBlur? UiBlur;

	protected IUiViewInfoForTimeDilation? CacheData;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void InitCaption()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrency_003Ed__13))]
	private UniTask RefreshCurrency(EUiTabViewName viewName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrency_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrency_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshBuyTabItemRedDot()
	{
		int shopId = DockyardModel.Instance.ShopId;
		bool redDotActive = PayShopModel.Instance.CheckShopItemCheckFlag((PayShopDefine.EPayShopTabType)shopId);
		List<DockyardShopTabItem> tabItemList = TabItemList;
		tabItemList[tabItemList.Count - 1].SetRedDotActive(redDotActive);
	}

	[AsyncStateMachine(typeof(_003CInitTabItem_003Ed__15))]
	private UniTask InitTabItem(UUIItem uiItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTabItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTabItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTabComponent_003Ed__16))]
	private UniTask InitTabComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTabComponent_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTabComponent_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPlotPanel_003Ed__17))]
	private UniTask InitPlotPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPlotPanel_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPlotPanel_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitUiBlur()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		UiBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
		ApplyUiBlur(enabled: false);
	}

	private void ApplyUiBlur(bool enabled)
	{
		if (UiBlur != null && UiBlur.EnableUiBlur != enabled)
		{
			UiBlur.EnableUiBlur = enabled;
			RefreshUiBlurBehaviour();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CacheData = UiTimeDilation.Instance.GetTimeDilationDataCopy();
		ShowPlotPanel("OpenShopView");
	}

	protected void PauseTimeDilation()
	{
		UiViewInfoForTimeDilation gameTimeDilation = new UiViewInfoForTimeDilation
		{
			TimeDilation = 1f,
			ViewId = GetViewId(),
			DebugName = ViewInfo.Name,
			Reason = "DockyardShopMainView.PauseTimeDilation"
		};
		UiTimeDilation.Instance.SetGameTimeDilation(gameTimeDilation);
	}

	protected void ResumeTimeDilation()
	{
		if (CacheData != null)
		{
			UiViewInfoForTimeDilation gameTimeDilation = new UiViewInfoForTimeDilation
			{
				TimeDilation = CacheData.TimeDilation,
				ViewId = CacheData.ViewId,
				DebugName = CacheData.DebugName,
				Reason = "DockyardShopMainView.ResumeTimeDilation"
			};
			UiTimeDilation.Instance.SetGameTimeDilation(gameTimeDilation);
		}
	}

	protected override void OnBeforeShow()
	{
		HideCharacter();
		TabViewComponent?.SetCurrentTabViewState(bShow: true);
		NotifyUiBlur(SellViewModel.IsInTrawlState);
		PauseTimeDilation();
	}

	protected override void OnBeforeHide()
	{
		ResumeTimeDilation();
		TabViewComponent?.SetCurrentTabViewState(bShow: false);
		ShowCharacter();
	}

	protected override void OnAfterHide()
	{
		ApplyUiBlur(enabled: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PayShopGoodsBuy, (Action)HandleBuyItem);
		EventSystem.Instance.Add<EUiTabViewName?, UiTabViewBase>(EEventName.OpenTabView, OpenTabView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PayShopGoodsBuy, (Action)HandleBuyItem);
		EventSystem.Instance.Remove(EEventName.OpenTabView, (Delegate)new Action<EUiTabViewName?, UiTabViewBase>(OpenTabView));
	}

	private void HandleBuyItem()
	{
		ShowPlotPanel("BuyItem");
	}

	private void OpenTabView(EUiTabViewName? viewName, UiTabViewBase tabView)
	{
		if (tabView == TabViewComponent?.GetCurrentTabView())
		{
			NotifyUiBlur(SellViewModel.IsInTrawlState);
			if (viewName == EUiTabViewName.DockyardBuyTabView)
			{
				RefreshBuyTabItemRedDot();
			}
		}
	}

	private void ToggleCallback(int tabIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		int currentTabIndex = CurrentTabIndex;
		CurrentTabIndex = tabIndex;
		if (currentTabIndex != -1)
		{
			TabItemList[currentTabIndex].SetToggleState((EToggleState)0, bFire: true);
		}
		UiDynamicTab data = TabDataList[tabIndex];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)data.ChildViewName;
		RefreshCurrency(eUiTabViewName);
		if (eUiTabViewName == EUiTabViewName.DockyardSellTabView)
		{
			TabViewComponent.ToggleCallBack(data, eUiTabViewName, TabItemList[tabIndex], SellViewModel);
		}
		else
		{
			TabViewComponent.ToggleCallBack(data, eUiTabViewName, TabItemList[tabIndex]);
		}
		NotifyUiBlur(SellViewModel.IsInTrawlState);
	}

	private void CloseClick()
	{
		CloseMe();
	}

	private bool CanExecuteChange(int tabIndex, bool isForce)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentTabIndex != -1)
		{
			UiDynamicTab val = TabDataList[CurrentTabIndex];
			if ((EUiTabViewName)val.ChildViewName == EUiTabViewName.DockyardSellTabView && SellViewModel.BackpackPanelModel.IsInSelectState)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SelectingQuit");
				return false;
			}
		}
		return CurrentTabIndex != tabIndex;
	}

	protected void HideCharacter()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			CreatureController.Instance.SetActorVisible((Entity)(object)getCurrentEntity.Entity, visible: false, collision: true, movable: true, "DockyardShopMainView");
		}
	}

	protected void ShowCharacter()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			CreatureController.Instance.SetActorVisible((Entity)(object)getCurrentEntity.Entity, visible: true, collision: true, movable: true, "DockyardShopMainView");
		}
	}

	public void ShowPlotPanel(string performId)
	{
		PlotPanel.ShowPanel(performId);
	}

	public void HidePlotPanel()
	{
		PlotPanel.HidePanel();
	}

	public void NotifyUiBlur(bool isActive)
	{
		if (IsShowOrShowing)
		{
			UiTabViewBase uiTabViewBase = TabViewComponent?.GetCurrentTabView();
			ApplyUiBlur(isActive && uiTabViewBase is DockyardSellTabView && uiTabViewBase.IsShowOrShowing);
		}
	}
}
