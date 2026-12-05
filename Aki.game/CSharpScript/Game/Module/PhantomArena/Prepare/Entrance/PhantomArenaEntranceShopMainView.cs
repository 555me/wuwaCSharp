using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaEntranceShopMainView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EChildComponentType
	{
		public const int CaptionItem = 0;

		public const int InfoContent = 1;

		public const int TxtTime = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaEntranceShopMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaEntranceShopMainView phantomArenaEntranceShopMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaEntranceShopMainView.RefreshTabListAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__12>(ref val2, ref this);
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
	private struct _003CRefreshTabListAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaEntranceShopMainView _003C_003E4__this;

		private bool _003CisTabChanged_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaEntranceShopMainView phantomArenaEntranceShopMainView = _003C_003E4__this;
			try
			{
				UiDynamicTab val;
				Awaiter val3;
				if (num != 0)
				{
					List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.PhantomArenaEntranceShopMainView);
					List<UiDynamicTab> list = new List<UiDynamicTab>();
					List<UiDynamicTab>.Enumerator enumerator = viewTabList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							UiDynamicTab current = enumerator.Current;
							if (current.ChildViewName != EUiTabViewName.PhantomArenaEntranceShopTabView || PhantomArenaModel.Instance.IsInLimitTime(phantomArenaEntranceShopMainView.ActivityId).Item1)
							{
								list.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003CisTabChanged_003E5__2 = string.Join(",", phantomArenaEntranceShopMainView.TabDataList) != string.Join(",", list);
					phantomArenaEntranceShopMainView.TabDataList = list;
					int count = phantomArenaEntranceShopMainView.TabDataList.Count;
					List<CommonTabItemData> list2 = phantomArenaEntranceShopMainView.TabComponent.CreateTabItemDataByLength(count);
					List<CommonTabItemData>.Enumerator enumerator2 = list2.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							CommonTabItemData current2 = enumerator2.Current;
							val = phantomArenaEntranceShopMainView.TabDataList[current2.Index];
							current2.RedDotName = phantomArenaEntranceShopMainView.GetRedDotNameByTabId((EUiTabViewName)val.ChildViewName);
							current2.RedDotUid = phantomArenaEntranceShopMainView.ActivityId;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = phantomArenaEntranceShopMainView.TabComponent.RefreshTabItemAsync(list2, _003CisTabChanged_003E5__2);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabListAsync_003Ed__17>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				if (_003CisTabChanged_003E5__2)
				{
					int index = 0;
					for (int i = 0; i < phantomArenaEntranceShopMainView.TabDataList.Count; i++)
					{
						val = phantomArenaEntranceShopMainView.TabDataList[i];
						EUiTabViewName value = (EUiTabViewName)val.ChildViewName;
						EUiTabViewName? curSelectTabView = phantomArenaEntranceShopMainView.CurSelectTabView;
						if (value == curSelectTabView)
						{
							index = i;
							break;
						}
					}
					phantomArenaEntranceShopMainView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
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

	protected int ActivityId;

	protected TabComponentWithCaptionItem<PhantomArenaEntranceShopTabItem>? TabComponent;

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	private double? LastClickTime;

	protected List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private EUiTabViewName? CurSelectTabView;

	private int CurrencyId;

	private string RemainTimeText = "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		BattleShopViewOpenParam battleShopViewOpenParam = OpenParam as BattleShopViewOpenParam;
		CurSelectTabView = battleShopViewOpenParam.TabViewName;
		ActivityId = battleShopViewOpenParam.ActivityId;
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		InitTabComponent();
		CurrencyId = PhantomArenaModel.Instance.GetCurrencyId(ActivityId);
		if (CurrencyId > 0)
		{
			TabComponent?.SetCurrencyItemList(new List<int> { CurrencyId });
		}
		RemainTimeText = TextConfig.Instance.GetMultiTextByKey("ActivityRemainingTime") ?? "";
		RefreshTime();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__12))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		RefreshTime();
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
	}

	private void OnCloseClicked()
	{
		CloseMe();
	}

	protected void InitTabComponent()
	{
		CommonTabComponentData<PhantomArenaEntranceShopTabItem> data = new CommonTabComponentData<PhantomArenaEntranceShopTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<PhantomArenaEntranceShopTabItem>(GetItem(0), data, OnCloseClicked);
		TabComponent.SetHelpButtonShowState(state: true);
		TabComponent.SetHelpButtonCallBack(OnClickedHelp);
		LastClickTime = null;
		TabComponent.SetCanChange(CanToggleChange);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(1));
	}

	[AsyncStateMachine(typeof(_003CRefreshTabListAsync_003Ed__17))]
	private UniTask RefreshTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabListAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabListAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private PhantomArenaEntranceShopTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new PhantomArenaEntranceShopTabData(val.Icon, new CommonTabTitleData("PhantomBattle_1098"), val.TabName, (EUiTabViewName)val.ChildViewName);
	}

	protected bool CanToggleChange(int index, bool? _)
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("panel_interval_time");
		if (!LastClickTime.HasValue || Time.Instance.Now - LastClickTime >= (double?)intConfig)
		{
			return true;
		}
		return false;
	}

	private PhantomArenaEntranceShopTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new PhantomArenaEntranceShopTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		LastClickTime = Time.Instance.Now;
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)data.ChildViewName;
		PhantomArenaEntranceShopTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		TabViewComponent.ToggleCallBack(data, eUiTabViewName, tabItemByIndex, ActivityId);
		CurSelectTabView = eUiTabViewName;
	}

	private void OnClickedHelp()
	{
		HelpController.Instance.OpenHelpById(335);
	}

	private ERedDotName? GetRedDotNameByTabId(EUiTabViewName tab)
	{
		if (tab == EUiTabViewName.PhantomArenaEntranceTaskTabView)
		{
			return ERedDotName.RedDotPhantomArenaTaskReward;
		}
		if (tab == EUiTabViewName.PhantomArenaEntranceShopTabView)
		{
			return ERedDotName.RedDotPhantomArenaShopUpdate;
		}
		return null;
	}

	private void RefreshTime()
	{
		(bool, string) tuple = PhantomArenaModel.Instance.IsInLimitTime(ActivityId, RemainTimeText);
		bool item = tuple.Item1;
		string item2 = tuple.Item2;
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(item);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(item2, true);
		}
	}
}
