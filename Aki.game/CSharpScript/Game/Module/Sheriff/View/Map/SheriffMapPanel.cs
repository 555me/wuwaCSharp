using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Mark.Misc;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.Track;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.SubViews.Common;
using CSharpScript.Game.Module.WorldMap.SubViews.MapMarkToggle;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Map;

public class SheriffMapPanel : WorldMapExtraUiPanel
{
	private static class EComponent
	{
		public const int CaptionItem = 0;

		public const int PnlInfo = 1;

		public const int SubTab = 2;

		public const int SubTabItem = 3;

		public const int BtnShop = 4;

		public const int ShopText = 5;

		public const int RedDotShop = 6;

		public const int MainTab = 7;

		public const int MainTabItem = 8;

		public const int PnlContent = 9;

		public const int NiaSwitch = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCommonMapItemsView_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SheriffMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SheriffMapPanel sheriffMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					sheriffMapPanel.CommonMapItemsViewInstance = new CommonMapItemsView();
					UniTask val = sheriffMapPanel.CommonMapItemsViewInstance.CreateThenShow(sheriffMapPanel.GetRootItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCommonMapItemsView_003Ed__25>(ref val2, ref this);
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
				sheriffMapPanel.CommonMapItemsViewInstance.SetScaleSliderActive(active: true);
				sheriffMapPanel.CommonMapItemsViewInstance.SetSwitchButtonActive(active: true);
				sheriffMapPanel.CommonMapItemsViewInstance.SetBtnSwitchFunction(sheriffMapPanel.OnClickBtnSwitch);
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
	private struct _003CInitMainTabLayout_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SheriffMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected Obj, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SheriffMapPanel sheriffMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					sheriffMapPanel.MainTabLayout = new GenericLayout<SheriffMapMainTabItem, ISheriffMainTabItemData>(sheriffMapPanel.GetLayoutBase(7), sheriffMapPanel.CreateMainTabItem, (AUIBaseActor)((UActorComponent)sheriffMapPanel.GetItem(8)).GetOwner());
					UniTask val = sheriffMapPanel.RefreshMainTabLayout();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMainTabLayout_003Ed__29>(ref val2, ref this);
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
	private struct _003COnBeforeHideAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SheriffMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SheriffMapPanel sheriffMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				if (sheriffMapPanel.SequencePlayer != null)
				{
					UniTask val2 = sheriffMapPanel.SequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__58>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SheriffMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SheriffMapPanel sheriffMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					sheriffMapPanel.InitSubTabLayout();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						sheriffMapPanel.InitMainTabLayout(),
						sheriffMapPanel.InitCommonMapItemsView()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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
	private struct _003CRefreshMainTabLayout_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SheriffMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SheriffMapPanel sheriffMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<ISheriffMainTabItemData> data = new List<ISheriffMainTabItemData>
					{
						new SheriffMainTabItemData
						{
							TabType = ESheriffMainTabType.Event,
							TabIcon = UiResourceConfig.Instance.GetResourcePath("SP_IconSkyEye01"),
							TabTxt = "FunctionMap_Content_2",
							IsLock = !FunctionModel.Instance.IsOpen(EFunctionType.SheriffAnomaly),
							FunctionType = EFunctionType.SheriffAnomaly
						},
						new SheriffMainTabItemData
						{
							TabType = ESheriffMainTabType.Quest,
							TabIcon = UiResourceConfig.Instance.GetResourcePath("SP_IconSkyEye02"),
							TabTxt = "FunctionMap_Content_3",
							IsLock = !FunctionModel.Instance.IsOpen(EFunctionType.SheriffQuest),
							FunctionType = EFunctionType.SheriffQuest
						}
					};
					UniTask val = sheriffMapPanel.MainTabLayout.RefreshByDataAsync(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMainTabLayout_003Ed__30>(ref val2, ref this);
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
				sheriffMapPanel.MainTabLayout.SelectGridProxyByKey(sheriffMapPanel.GetDefaultMainTabType(), fireEvent: true);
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

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<SheriffMapMainTabItem, ISheriffMainTabItemData>? MainTabLayout;

	private GenericLayout<SheriffMapSubTabItem, ISheriffSubTabItemData>? SubTabLayout;

	private CommonMapItemsView? CommonMapItemsViewInstance;

	private ESheriffMainTabType CurrentMainTabType;

	private const int CUSTOM_CLICK_RANGE = 65;

	private readonly int CurrentZoneId = 1;

	private readonly List<ISheriffSubTabItemData> SubTabItemDataList = new List<ISheriffSubTabItemData>();

	private UiSequencePlayer? SequencePlayer;

	private bool IsInitialTabSelect = true;

	public new ISheriffMapPanelParam? OpenParam
	{
		get
		{
			return base.OpenParam as ISheriffMapPanelParam;
		}
		set
		{
			base.OpenParam = value;
		}
	}

	public SheriffMapPanel(EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent extraUiPanelComponent)
		: base(panelName, extraUiPanelComponent)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUILayoutBase));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUILayoutBase));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickBtnShop));
		BtnBindInfo = list2;
	}

	private void OnClickBtnShop()
	{
		SheriffModel.Instance.ClearShopRedDot();
		UiManager.Instance.OpenView(EUiViewName.SheriffShopView, null, (bool success, int viewId) =>
		{
			if (success)
			{
				UiManager.Instance.GetViewByName(EUiViewName.WorldMapView)?.AddChildViewById(viewId);
			}
		});
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitCaptionItem();
		RefreshShopRedDot();
		EventSystem.Instance.Add<int>(EEventName.OnGotoAnomaly, OnGotoAnomaly);
		EventSystem.Instance.Add(EEventName.OnSheriffShopRedDotRefresh, (Action)RefreshShopRedDot);
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoodsList);
		SequencePlayer = new UiSequencePlayer(GetRootItem());
		RefreshShopText();
		OpenParam?.OnPanelOpened?.Invoke();
	}

	private void OnRefreshGoodsList(int goodsId, PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		RefreshShopText();
	}

	private void RefreshShopText()
	{
		(int, int, int) shopGoodsPriceInfo = SheriffModel.Instance.GetShopGoodsPriceInfo();
		LguiUtil.Instance.TrySetLocalTextNew(GetText(5), "Sheriff_Shop_2", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { shopGoodsPriceInfo.Item1, shopGoodsPriceInfo.Item2 }));
	}

	private void RefreshShopRedDot()
	{
		GetItem(6).SetUIActive(SheriffModel.Instance.CheckShopRedDot());
	}

	protected override void OnAfterShow()
	{
		SequencePlayer?.PlaySequence("Start");
	}

	private void InitCaptionItem()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(CloseCallBack);
		CaptionItem.SetTitleLocalText("Activity_110600001_Title");
		CaptionItem.CreateHomeBtn(EUiViewName.WorldMapView);
		CaptionItem.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(618);
		});
	}

	private void CloseCallBack()
	{
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003CInitCommonMapItemsView_003Ed__25))]
	private UniTask InitCommonMapItemsView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCommonMapItemsView_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCommonMapItemsView_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBtnSwitch()
	{
		List<IMapMarkToggleItemData> list = new List<IMapMarkToggleItemData>();
		if (CurrentMainTabType == ESheriffMainTabType.Event)
		{
			list.Add(new MapMarkToggleItemData
			{
				NameId = "FunctionMap_Content_13",
				GetToggleResultCallback = GetHideCompletedMarkItemToggleState,
				SetToggleStateCallback = SetHideCompletedMarkItemToggleState
			});
		}
		ExtraUiPanelComponent.WorldMapUiComponent?.SecondaryUiComponent.ShowMapMarkTogglePanel(ParentUiItem, list);
	}

	private EToggleState GetHideCompletedMarkItemToggleState()
	{
		if (LocalStorage.GetPlayer(ELocalStoragePlayerKey.SheriffHideCompletedMarkItem, defaultValue: false))
		{
			return (EToggleState)1;
		}
		return (EToggleState)0;
	}

	private bool SetHideCompletedMarkItemToggleState(EToggleState state)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.SheriffHideCompletedMarkItem, (int)state == 1);
		ExtraUiPanelComponent.WorldMapUiComponent?.UpdateMarkItems();
		return true;
	}

	[AsyncStateMachine(typeof(_003CInitMainTabLayout_003Ed__29))]
	private UniTask InitMainTabLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMainTabLayout_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMainTabLayout_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshMainTabLayout_003Ed__30))]
	private UniTask RefreshMainTabLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMainTabLayout_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMainTabLayout_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ESheriffMainTabType GetDefaultMainTabType()
	{
		return ESheriffMainTabType.Event;
	}

	private SheriffMapMainTabItem CreateMainTabItem()
	{
		return new SheriffMapMainTabItem
		{
			SelectCallBack = OnSelectMainTab
		};
	}

	private void OnSelectMainTab(ISheriffMainTabItemData data)
	{
		CurrentMainTabType = data.TabType;
		RefreshSubTabLayout(data.TabType);
		ExtraUiPanelComponent.RefreshExtraMark();
		ExtraUiPanelComponent.RefreshScaleParam();
		ExtraUiPanelComponent.UpdateMarkItems();
		if (data.TabType == ESheriffMainTabType.Event)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "SheriffMapEventTabShow");
		}
		else if (data.TabType == ESheriffMainTabType.Quest)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "SheriffMapQuestTabShow");
		}
	}

	private void InitSubTabLayout()
	{
		SubTabLayout = new GenericLayout<SheriffMapSubTabItem, ISheriffSubTabItemData>(GetLayoutBase(2), CreateSubTabItem);
	}

	private void RefreshSubTabLayout(ESheriffMainTabType tabType)
	{
		SubTabItemDataList.Clear();
		switch (tabType)
		{
		case ESheriffMainTabType.Event:
		{
			(int, int) anomalyProgress = SheriffModel.Instance.GetAnomalyProgress();
			PushSubTabItem(ESheriffSubTabType.Criminal, "SP_IconMapMonster", "FunctionMap_Content_1", anomalyProgress.Item1, anomalyProgress.Item2);
			if (!IsInitialTabSelect)
			{
				NavigateToAnomalyMark();
			}
			break;
		}
		case ESheriffMainTabType.Quest:
		{
			SheriffQuestState questState = SheriffModel.Instance.GetQuestState(CurrentZoneId, ESheriffQuestType.POI);
			if (questState.TotalList.Count > 0)
			{
				int current = questState.TotalList.Count - questState.UnFinishList.Count;
				PushSubTabItem(ESheriffSubTabType.POI, "SP_IconMap_Task_10_UI", "FunctionMap_Content_5", current, questState.TotalList.Count);
			}
			SheriffQuestState questState2 = SheriffModel.Instance.GetQuestState(CurrentZoneId, ESheriffQuestType.Branch);
			if (questState2.TotalList.Count > 0)
			{
				int current2 = questState2.TotalList.Count - questState2.UnFinishList.Count;
				PushSubTabItem(ESheriffSubTabType.Branch, "SP_IconMap_Task_02_UI", "FunctionMap_Content_6", current2, questState2.TotalList.Count);
			}
			if (!IsInitialTabSelect)
			{
				NavigateToQuestMark(questState, questState2);
			}
			break;
		}
		}
		IsInitialTabSelect = false;
		SubTabLayout?.RefreshByData(SubTabItemDataList);
		SequencePlayer?.PlayOrReplaySequenceByName("Switch");
		UUINiagara? uiNiagara = GetUiNiagara(10);
		if (uiNiagara != null)
		{
			uiNiagara.ActivateSystem(true);
		}
	}

	private void PushSubTabItem(ESheriffSubTabType tabType, string iconId, string textId, int current, int total)
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(textId, (string)null);
		SubTabItemDataList.Add(new SheriffSubTabItemData
		{
			TabType = tabType,
			TabIcon = UiResourceConfig.Instance.GetResourcePath(iconId),
			TabTxt = StringUtils.Format(localTextNew, new string[2]
			{
				current.ToString(),
				total.ToString()
			}),
			IsFinished = (current >= total)
		});
	}

	private void NavigateToAnomalyMark()
	{
		int targetAnomalyMarkId = SheriffModel.Instance.GetTargetAnomalyMarkId();
		if (targetAnomalyMarkId != 0)
		{
			EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
			{
				MarkId = targetAnomalyMarkId,
				MarkType = EMarkType.SheriffAnomaly,
				Focal = false
			});
		}
	}

	private void NavigateToQuestMark(SheriffQuestState poiState, SheriffQuestState branchState)
	{
		int? num = FindTrackingQuestMarkId(poiState.UnFinishList) ?? FindTrackingQuestMarkId(branchState.UnFinishList);
		if (num.HasValue)
		{
			EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
			{
				MarkId = num.Value,
				MarkType = EMarkType.SheriffQuest,
				Focal = false
			});
			return;
		}
		List<int> list = null;
		if (poiState.UnFinishList.Count > 0)
		{
			list = poiState.UnFinishList;
		}
		else if (branchState.UnFinishList.Count > 0)
		{
			list = branchState.UnFinishList;
		}
		else if (poiState.TotalList.Count > 0)
		{
			list = poiState.TotalList;
		}
		else if (branchState.TotalList.Count > 0)
		{
			list = branchState.TotalList;
		}
		if (list != null)
		{
			int targetMapMarkIdByQuestIds = SheriffModel.Instance.GetTargetMapMarkIdByQuestIds(list);
			EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
			{
				MarkId = targetMapMarkIdByQuestIds,
				MarkType = EMarkType.SheriffQuest,
				Focal = false
			});
		}
	}

	private int? FindTrackingQuestMarkId(List<int> questIds)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		foreach (int questId in questIds)
		{
			if (QuestNewModel.Instance.IsTrackingQuest(questId))
			{
				SheriffQuest value = SheriffConfig.Instance.GetQuestConfigByQuestId(questId).Value;
				return value.MarkId;
			}
		}
		return null;
	}

	private SheriffMapSubTabItem CreateSubTabItem()
	{
		return new SheriffMapSubTabItem
		{
			ClickCallBack = OnClickSubTab
		};
	}

	private void OnClickSubTab(ISheriffSubTabItemData data)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		switch (data.TabType)
		{
		case ESheriffSubTabType.Criminal:
			ExtraUiPanelComponent.WorldMapUiComponent?.SecondaryUiComponent.OpenUi(ESecondaryPanel.SheriffCriminalPanel, ParentUiItem, CurrentZoneId);
			break;
		case ESheriffSubTabType.POI:
		{
			SheriffQuestState questState2 = SheriffModel.Instance.GetQuestState(CurrentZoneId, ESheriffQuestType.POI);
			int num2 = questState2.TotalList.Count - questState2.UnFinishList.Count;
			int count2 = questState2.TotalList.Count;
			if (num2 >= count2)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("FunctionMap_Content_15");
				break;
			}
			int targetMapMarkIdByQuestIds2 = SheriffModel.Instance.GetTargetMapMarkIdByQuestIds(questState2.UnFinishList);
			EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
			{
				MarkId = targetMapMarkIdByQuestIds2,
				MarkType = EMarkType.SheriffQuest,
				Focal = true
			});
			break;
		}
		case ESheriffSubTabType.Branch:
		{
			SheriffQuestState questState = SheriffModel.Instance.GetQuestState(CurrentZoneId, ESheriffQuestType.Branch);
			int num = questState.TotalList.Count - questState.UnFinishList.Count;
			int count = questState.TotalList.Count;
			if (num >= count)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("FunctionMap_Content_16");
				break;
			}
			int targetMapMarkIdByQuestIds = SheriffModel.Instance.GetTargetMapMarkIdByQuestIds(questState.UnFinishList);
			EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
			{
				MarkId = targetMapMarkIdByQuestIds,
				MarkType = EMarkType.SheriffQuest,
				Focal = true
			});
			break;
		}
		}
	}

	public override UUISliderComponent? GetScaleSlider()
	{
		return CommonMapItemsViewInstance?.GetScaleSlider();
	}

	public override float GetDefaultMapScale()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		SheriffZone value = SheriffConfig.Instance.GetZoneConfigById(CurrentZoneId).Value;
		int mapId = value.MapId;
		Nullable mapConfigById = SheriffConfig.Instance.GetMapConfigById(mapId);
		int num;
		SheriffMap valueOrDefault;
		if (CurrentMainTabType != ESheriffMainTabType.Event)
		{
			if (!mapConfigById.HasValue)
			{
				num = 0;
			}
			else
			{
				valueOrDefault = mapConfigById.GetValueOrDefault();
				num = valueOrDefault.QuestMapDefaultScale;
			}
		}
		else if (!mapConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = mapConfigById.GetValueOrDefault();
			num = valueOrDefault.BigMapDefaultScale;
		}
		return num;
	}

	public override float GetMaxMapScale()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		SheriffZone value = SheriffConfig.Instance.GetZoneConfigById(CurrentZoneId).Value;
		int mapId = value.MapId;
		Nullable mapConfigById = SheriffConfig.Instance.GetMapConfigById(mapId);
		int num;
		SheriffMap valueOrDefault;
		if (CurrentMainTabType != ESheriffMainTabType.Event)
		{
			if (!mapConfigById.HasValue)
			{
				num = 0;
			}
			else
			{
				valueOrDefault = mapConfigById.GetValueOrDefault();
				num = valueOrDefault.QuestMapMaxScale;
			}
		}
		else if (!mapConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = mapConfigById.GetValueOrDefault();
			num = valueOrDefault.BigMapMaxScale;
		}
		return num;
	}

	public override float GetMinMapScale()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		SheriffZone value = SheriffConfig.Instance.GetZoneConfigById(CurrentZoneId).Value;
		int mapId = value.MapId;
		Nullable mapConfigById = SheriffConfig.Instance.GetMapConfigById(mapId);
		int num;
		SheriffMap valueOrDefault;
		if (CurrentMainTabType != ESheriffMainTabType.Event)
		{
			if (!mapConfigById.HasValue)
			{
				num = 0;
			}
			else
			{
				valueOrDefault = mapConfigById.GetValueOrDefault();
				num = valueOrDefault.QuestMapMinScale;
			}
		}
		else if (!mapConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = mapConfigById.GetValueOrDefault();
			num = valueOrDefault.BigMapMinScale;
		}
		return num;
	}

	public override IEnumerable<string>? GetTileRange()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		SheriffZone value = SheriffConfig.Instance.GetZoneConfigById(CurrentZoneId).Value;
		int mapId = value.MapId;
		Nullable mapConfigById = SheriffConfig.Instance.GetMapConfigById(mapId);
		if (!mapConfigById.HasValue)
		{
			return null;
		}
		SheriffMap value2 = mapConfigById.Value;
		return value2.TileRangeIter();
	}

	public override int[]? GetUnlockFogs()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		SheriffZone value = SheriffConfig.Instance.GetZoneConfigById(CurrentZoneId).Value;
		int mapId = value.MapId;
		Nullable mapConfigById = SheriffConfig.Instance.GetMapConfigById(mapId);
		if (mapConfigById.HasValue)
		{
			SheriffMap value2 = mapConfigById.Value;
			if (value2.UnlockFogsLength != 0)
			{
				value2 = mapConfigById.Value;
				return value2.GetUnlockFogsArray();
			}
		}
		return null;
	}

	public override EMarkType[] GetExtraMarkTypes()
	{
		return new EMarkType[1] { (CurrentMainTabType == ESheriffMainTabType.Event) ? EMarkType.SheriffAnomaly : EMarkType.SheriffQuest };
	}

	public override int[]? GetExtraMarkIds()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		SheriffZone value = SheriffConfig.Instance.GetZoneConfigById(CurrentZoneId).Value;
		int mapId = value.MapId;
		Nullable mapConfigById = SheriffConfig.Instance.GetMapConfigById(mapId);
		if (mapConfigById.HasValue)
		{
			SheriffMap value2 = mapConfigById.Value;
			if (value2.UnlockFogsLength != 0)
			{
				value2 = mapConfigById.Value;
				return value2.GetExtraMarkIdsArray();
			}
		}
		return null;
	}

	public override (string ResourceId, string SequenceType)? GetStartSequenceInfo()
	{
		ISheriffMapPanelParam? openParam = OpenParam;
		if (openParam != null && openParam.IsError == true)
		{
			return null;
		}
		return ("UiItem_SkyEyeMapLoading", "Start");
	}

	public override string GetBackgroundMusicAudioEvent()
	{
		return "play_ui_music_tongji_3_5_layer1";
	}

	public override int? GetCustomClickRange()
	{
		if (CurrentMainTabType != ESheriffMainTabType.Event)
		{
			return null;
		}
		return 65;
	}

	public override ClickMarkItemRet OnClickMarkItem(MarkItem markItem)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (markItem.MarkType == EMarkType.SheriffAnomaly)
		{
			AudioSystem.Instance.PostEvent("play_ui_skyeye_button_npc_click");
			Nullable anomalyConfigByMarkId = SheriffConfig.Instance.GetAnomalyConfigByMarkId(markItem.MarkId);
			SheriffModel instance = SheriffModel.Instance;
			SheriffAnomaly value = anomalyConfigByMarkId.Value;
			SheriffAnomalyInfo anomalyInfo = instance.GetAnomalyInfo(value.Id);
			WorldMapUiEntity? worldMapUiComponent = ExtraUiPanelComponent.WorldMapUiComponent;
			if (worldMapUiComponent != null && worldMapUiComponent.SecondaryUiComponent.IsInternalSecondaryUiOpen())
			{
				ExtraUiPanelComponent.WorldMapUiComponent?.SecondaryUiComponent.CloseUi(() =>
				{
					HandleAnomalyClick(anomalyInfo);
				});
			}
			else
			{
				HandleAnomalyClick(anomalyInfo);
			}
			ClickMarkItemRetData.IsExtraUiLogic = true;
			ClickMarkItemRetData.IsNeedSelected = false;
			return ClickMarkItemRetData;
		}
		ClickMarkItemRetData.IsExtraUiLogic = false;
		ClickMarkItemRetData.IsNeedSelected = true;
		return ClickMarkItemRetData;
	}

	public override bool OnClickEmpty(Vector2D clickedPosition)
	{
		WorldMapUiEntity? worldMapUiComponent = ExtraUiPanelComponent.WorldMapUiComponent;
		if (worldMapUiComponent == null || !worldMapUiComponent.SecondaryUiComponent.IsSecondaryUiOpening)
		{
			return true;
		}
		return false;
	}

	private void HandleAnomalyClick(SheriffAnomalyInfo anomalyInfo)
	{
		SheriffController.Instance.OpenSheriffReportPop(anomalyInfo.CriminalId, bothPage: true);
	}

	private void OnGotoAnomaly(int anomalyId)
	{
		int markId = SheriffModel.Instance.GetAnomalyInfo(anomalyId).MarkId;
		MarkItem markItem = ExtraUiPanelComponent.WorldMapUiComponent.Map.GetMarkItem(EMarkType.SheriffAnomaly, markId);
		if (markItem == null)
		{
			Log.Instance.Error((ELogModule)344, (ELogAuthor)88, "获取不到异常事件标记", new ReadOnlySpan<(string, object)>(("MarkId", (object)markId)));
			return;
		}
		if (SheriffModel.Instance.CheckInBehaviorTreeRange(anomalyId))
		{
			TrackMapMarkParams curTrackMark = MapModel.Instance.GetCurTrackMark();
			if (curTrackMark != null)
			{
				MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
				{
					MarkType = curTrackMark.MarkType,
					MarkId = curTrackMark.MarkId,
					Track = false
				});
			}
			if (!SheriffModel.Instance.IsBehaviorTreeTracking(anomalyId))
			{
				TrackHelper.SetMarkItemTrack(markItem, () =>
				{
					ExtraUiPanelComponent.WorldMapUiComponent?.UpdateMarkItems();
				});
			}
			UiManager.Instance.ResetToBattleView((bool success) =>
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("FunctionMap_Content_23");
			});
			return;
		}
		MarkItem markItem2 = MarkUiUtils.FindNearbyValidGotoMark(ExtraUiPanelComponent.WorldMapUiComponent.Map, markItem);
		if (markItem2 != null)
		{
			TrackHelper.SetMarkItemTrack(markItem, () =>
			{
				ExtraUiPanelComponent.WorldMapUiComponent?.UpdateMarkItems();
			});
			if (markItem2 is TemporaryTeleportMarkItem temporaryTeleportMarkItem)
			{
				MapController.Instance.RequestTeleportToTargetByTemporaryTeleport(temporaryTeleportMarkItem.TeleportId);
				EventSystem.Instance.Once<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
			}
			if (markItem2 is ConfigMarkItem configMarkItem)
			{
				WorldMapController.Instance.TryTeleport(configMarkItem.MarkConfigId);
				EventSystem.Instance.Once<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
			}
			return;
		}
		UiManager.Instance.ResetToBattleView((bool success) =>
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("FunctionMap_Content_17");
			TrackHelper.SetMarkItemTrack(markItem, () =>
			{
				ExtraUiPanelComponent.WorldMapUiComponent?.UpdateMarkItems();
			});
		});
	}

	private void OnTeleportComplete(TeleportContext? teleportContext)
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("FunctionMap_Content_23");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__58))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnGotoAnomaly, OnGotoAnomaly);
		EventSystem.Instance.Remove(EEventName.OnSheriffShopRedDotRefresh, (Action)RefreshShopRedDot);
		EventSystem.Instance.Remove<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoodsList);
	}
}
