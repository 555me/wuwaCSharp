using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AdventureGuideView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum ENodeDefine
	{
		BackBtn,
		TabComponent,
		TabRootItem,
		HelpBtn,
		PanelTime,
		TextTime,
		IntroductionBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTabComponent_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdventureGuideView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdventureGuideView adventureGuideView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(adventureGuideView.ProxyCreate, adventureGuideView.ToggleCallBack, adventureGuideView.GetCommonData);
					adventureGuideView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(adventureGuideView.GetItem(1), data, adventureGuideView.CloseClick);
					adventureGuideView.LastClickTime = null;
					adventureGuideView.TabComponent.SetCanChange(adventureGuideView.CanToggleChange);
					adventureGuideView.TabViewComponent = new TabViewComponent<UiDynamicTab>(adventureGuideView.GetItem(2));
					UniTask val = adventureGuideView.RebuildTabItem();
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdventureGuideView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_032d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdventureGuideView adventureGuideView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIButtonComponent? button = adventureGuideView.GetButton(3);
					adventureGuideView.HelpBtn = (UUIExtendButtonComponent?)(object)((button is UUIExtendButtonComponent) ? button : null);
					AdventureGuideViewOpenData adventureGuideViewOpenData = adventureGuideView.OpenParam as AdventureGuideViewOpenData;
					if (adventureGuideViewOpenData == null || !adventureGuideViewOpenData.SkipAdventureManualRequest)
					{
						list.Add(AdventureGuideController.Instance.RequestForAdventureManual());
					}
					list.Add(adventureGuideView.InitTabComponent());
					adventureGuideView.TabViewOpenData = adventureGuideViewOpenData ?? new AdventureGuideViewOpenData();
					EUiTabViewName? openTabViewName = adventureGuideView.TabViewOpenData.OpenTabViewName;
					if (openTabViewName.HasValue)
					{
						adventureGuideView.CurSelectTabIndex = adventureGuideView.GetIndexByTabViewName(openTabViewName.Value);
					}
					else
					{
						bool flag = DailyActivityModel.Instance.CheckIsRewardWaitTake();
						bool flag2 = DailyActivityModel.Instance.CheckIsFinish();
						bool flag3 = WeeklyChallengeModel.Instance.CheckIsRewardWaitTake();
						bool flag4 = WeeklyChallengeModel.Instance.CheckIsFinish();
						bool flag5 = AdventureGuideController.Instance.CheckCanGetTaskAward();
						bool allTaskFinish = AdventureGuideModel.Instance.GetAllTaskFinish();
						if (flag)
						{
							adventureGuideView.CurSelectTabIndex = adventureGuideView.GetIndexByTabViewName(EUiTabViewName.DailyActivityTabView);
						}
						else if (flag3)
						{
							adventureGuideView.CurSelectTabIndex = adventureGuideView.GetIndexByTabViewName(EUiTabViewName.DailyActivityTabView);
							adventureGuideView.TabViewOpenData.OpenParam = 2;
						}
						else if (flag5)
						{
							adventureGuideView.CurSelectTabIndex = adventureGuideView.GetIndexByTabViewName(EUiTabViewName.AdventureTargetView);
						}
						else if (!flag2)
						{
							adventureGuideView.CurSelectTabIndex = adventureGuideView.GetIndexByTabViewName(EUiTabViewName.DailyActivityTabView);
						}
						else if (!flag4)
						{
							adventureGuideView.CurSelectTabIndex = adventureGuideView.GetIndexByTabViewName(EUiTabViewName.DailyActivityTabView);
							adventureGuideView.TabViewOpenData.OpenParam = 2;
						}
						else if (!allTaskFinish)
						{
							adventureGuideView.CurSelectTabIndex = adventureGuideView.GetIndexByTabViewName(EUiTabViewName.AdventureTargetView);
						}
						else
						{
							adventureGuideView.CurSelectTabIndex = adventureGuideView.GetIndexByTabViewName(EUiTabViewName.NewSoundAreaView);
						}
					}
					int[] array = null;
					array = ((!FunctionModel.Instance.IsOpen(10066)) ? new int[1] { 5 } : new int[2] { 6, 5 });
					list.Add(adventureGuideView.TabComponent.SetCurrencyItemList(array));
					List<CommonCurrencyItem> currencyItemList = adventureGuideView.TabComponent.GetCurrencyItemList();
					if (currencyItemList != null)
					{
						List<CommonCurrencyItem>.Enumerator enumerator = currencyItemList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								CommonCurrencyItem current = enumerator.Current;
								current.SetButtonFunction((int _) =>
								{
									PowerController.Instance.OpenPowerView();
								});
								current.SetUiActive(visibility: false);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					AdventureGuideModel.Instance.CurrentGuideTabName = (EUiTabViewName)adventureGuideView.TabDataList[adventureGuideView.CurSelectTabIndex].ChildViewName;
					List<SoundAreaDetectionRecord> item = AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(EDungeonType.NightMare).Item2;
					item.AddRange(AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(EDungeonType.VisionSettlement).Item2);
					List<SoundAreaDetectionRecord>.Enumerator enumerator2 = item.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							SoundAreaDetectionRecord current2 = enumerator2.Current;
							if (current2.SilentAreaDetectionRecord == null)
							{
								continue;
							}
							SilentAreaDetection conf = current2.SilentAreaDetectionRecord.Conf;
							int mapId = conf.MapId;
							conf = current2.SilentAreaDetectionRecord.Conf;
							if (conf.LevelPlayList() == null)
							{
								continue;
							}
							conf = current2.SilentAreaDetectionRecord.Conf;
							if (conf.LevelPlayList().Length != 0)
							{
								conf = current2.SilentAreaDetectionRecord.Conf;
								int levelPlayId = conf.LevelPlayList()[0];
								if (AdventureGuideModel.Instance.IsNightMareHaveConfig(mapId, levelPlayId))
								{
									list.Add(AdventureGuideController.Instance.RequestLevelPlayVarAsync(mapId, levelPlayId));
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
	private struct _003CRebuildTabItem_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdventureGuideView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdventureGuideView adventureGuideView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					adventureGuideView.TabDataList = AdventureGuideModel.Instance.GetAdventureGuideTabList();
					int num2 = adventureGuideView.TabDataList.Length;
					List<CommonTabItemData> list = adventureGuideView.TabComponent.CreateTabItemDataByLength(num2);
					for (int i = 0; i < num2; i++)
					{
						UiDynamicTab val = adventureGuideView.TabDataList[i];
						string childViewName = val.ChildViewName;
						if (childViewName == EUiTabViewName.AdventureTargetView)
						{
							list[i].RedDotName = ERedDotName.AdventureManual;
						}
						else if (childViewName == EUiTabViewName.DailyActivityTabView)
						{
							list[i].RedDotName = ERedDotName.AdventureDailyActivityTab;
						}
						else if (childViewName == EUiTabViewName.NewSoundAreaView)
						{
							list[i].RedDotName = ERedDotName.AdventureNewSoundAreaTab;
						}
						else if (childViewName == EUiTabViewName.DisposableChallengeView)
						{
							list[i].RedDotName = ERedDotName.AdventureChallengeTab;
						}
						else if (childViewName == EUiTabViewName.PeriodicityChallengeView)
						{
							list[i].RedDotName = ERedDotName.AdventurePeriodicityTab;
						}
					}
					UniTask val2 = adventureGuideView.TabComponent.RefreshTabItemAsync(list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRebuildTabItem_003Ed__21>(ref val3, ref this);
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

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	protected TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private UUIExtendButtonComponent? HelpBtn;

	private int CurSelectTabIndex;

	protected UiDynamicTab[] TabDataList = new UiDynamicTab[0];

	private AdventureGuideViewOpenData? TabViewOpenData;

	private double? LastClickTime;

	private bool TimePanelShowFlag;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBackBtnClick));
		num++;
		span2[num] = (6, new Action(OnIntroductionBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.AdventureHelpBtn, AdventureHelpBtn);
		EventSystem.Instance.Add<string, string>(EEventName.DailyActivityCountDownUpdate, SetCountDownText);
		EventSystem.Instance.Add<EUiTabViewName, int?>(EEventName.ChangeChildView, SwitchTabView);
		EventSystem.Instance.Add<AdventureGuideViewOpenData>(EEventName.SwitchAdventureGuideViewTab, SwitchAdventureGuideViewTab);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.AdventureHelpBtn, (Delegate)new Action<int>(AdventureHelpBtn));
		EventSystem.Instance.Remove(EEventName.DailyActivityCountDownUpdate, (Delegate)new Action<string, string>(SetCountDownText));
		EventSystem.Instance.Remove(EEventName.ChangeChildView, (Delegate)new Action<EUiTabViewName, int?>(SwitchTabView));
		EventSystem.Instance.Remove(EEventName.SwitchAdventureGuideViewTab, (Delegate)new Action<AdventureGuideViewOpenData>(SwitchAdventureGuideViewTab));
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

	protected override void OnBeforeShow()
	{
		TabComponent?.SelectToggleByIndex(CurSelectTabIndex, bIgnored: true);
	}

	private int GetIndexByTabViewName(EUiTabViewName viewName)
	{
		int num = TabDataList.Length;
		for (int i = 0; i < num; i++)
		{
			if (TabDataList[i].ChildViewName == viewName)
			{
				return i;
			}
		}
		return 0;
	}

	[AsyncStateMachine(typeof(_003CInitTabComponent_003Ed__16))]
	protected UniTask InitTabComponent()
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

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		LastClickTime = Time.Instance.Now;
		UiDynamicTab data = TabDataList[index];
		string childViewName = data.ChildViewName;
		AdventureGuideModel.Instance.CurrentGuideTabName = (EUiTabViewName)childViewName;
		ShowCountDownPanel(bVisible: false);
		List<CommonCurrencyItem> list = TabComponent?.GetCurrencyItemList();
		if (list != null)
		{
			foreach (CommonCurrencyItem item in list)
			{
				item.SetUiActive(childViewName == EUiTabViewName.NewSoundAreaView || childViewName == EUiTabViewName.DisposableChallengeView);
			}
		}
		CommonTabItem tabItem = TabComponent?.GetTabItemByIndex(index);
		TabViewComponent?.ToggleCallBack(data, (EUiTabViewName)childViewName, tabItem, TabViewOpenData);
		CurSelectTabIndex = index;
		RefreshIntroductionBtn();
	}

	private void RefreshIntroductionBtn()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[CurSelectTabIndex];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)val.ChildViewName;
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(FunctionModel.Instance.IsOpen(10097) && eUiTabViewName == EUiTabViewName.NewSoundAreaView);
		}
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	[AsyncStateMachine(typeof(_003CRebuildTabItem_003Ed__21))]
	protected UniTask RebuildTabItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuildTabItem_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuildTabItem_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected bool CanToggleChange(int index, bool? state)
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

	private void SwitchAdventureGuideViewTab(AdventureGuideViewOpenData data)
	{
		TabViewOpenData = data;
		CurSelectTabIndex = GetIndexByTabViewName(data.OpenTabViewName ?? EUiTabViewName.DailyActivityTabView);
		TabComponent?.SelectToggleByIndex(CurSelectTabIndex, bIgnored: true);
		AdventureGuideModel.Instance.CurrentGuideTabName = data.OpenTabViewName;
	}

	private void SwitchTabView(EUiTabViewName tabViewName, int? param)
	{
		AdventureGuideViewOpenData tabViewOpenData = new AdventureGuideViewOpenData
		{
			OpenTabViewName = tabViewName,
			OpenParam = param
		};
		TabViewOpenData = tabViewOpenData;
		CurSelectTabIndex = GetIndexByTabViewName(tabViewName);
		TabComponent?.SelectToggleByIndex(CurSelectTabIndex, bIgnored: true);
		AdventureGuideModel.Instance.CurrentGuideTabName = tabViewName;
	}

	private void ShowCountDownPanel(bool bVisible)
	{
		if (bVisible)
		{
			SetCountDownText("", "");
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
		TimePanelShowFlag = bVisible;
	}

	public void SetTabViewOpenData(AdventureGuideViewOpenData data)
	{
		TabViewOpenData = data;
		if (data.OpenTabViewName.HasValue)
		{
			CurSelectTabIndex = GetIndexByTabViewName(data.OpenTabViewName.Value);
		}
	}

	private void SetCountDownText(string textParam, string textId)
	{
		if (StringUtils.IsEmpty(textParam) && StringUtils.IsEmpty(textId))
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText("", true);
			}
		}
		else
		{
			if (!TimePanelShowFlag)
			{
				ShowCountDownPanel(bVisible: true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(5), textId, new _003C_003Ez__ReadOnlySingleElementList<object>(textParam));
		}
	}

	private void OnBackBtnClick()
	{
		UiManager.Instance.CloseView(EUiViewName.AdventureGuideView);
	}

	private void OnIntroductionBtnClick()
	{
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		if (devTargetRoleId == 0 || RoleDevelopUtil.IsAnyProspectRole(devTargetRoleId))
		{
			ChannelController.Instance.OpenGameIntroduction();
		}
		else
		{
			ChannelController.Instance.OpenGameIntroductionByRoleId(devTargetRoleId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		AdventureGuideModel.Instance.CurrentGuideTabName = null;
		TabViewOpenData = null;
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		if (TabViewComponent != null)
		{
			TabViewComponent.DestroyTabViewComponent();
			TabViewComponent = null;
		}
	}

	protected void CloseClick()
	{
		CloseMe();
	}

	private void AdventureHelpBtn(int helpId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(helpId != 0);
		}
		if (HelpBtn != null)
		{
			HelpBtn.HelpGroupId = helpId;
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		int num = int.Parse(configParams[0]);
		int index = -1;
		for (int i = 0; i < TabDataList.Length; i++)
		{
			if (TabDataList[i].Id == num)
			{
				index = i;
				break;
			}
		}
		UUIItem val = TabComponent?.GetTabItemByIndex(index)?.GetRootItem();
		if (val != null)
		{
			return new UUIItem[2] { val, val };
		}
		Log.Instance.Error((ELogModule)52, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
		return null;
	}
}
