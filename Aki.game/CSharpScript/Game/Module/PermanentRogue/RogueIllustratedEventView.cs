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

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueIllustratedEventView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private void MoveNext()
		{
			try
			{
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
	private struct _003CRefreshTabListAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueIllustratedEventView _003C_003E4__this;

		private bool _003CisTabChanged_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueIllustratedEventView rogueIllustratedEventView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<RogueIllustratedTabData> illustratedTabData = rogueIllustratedEventView.GetIllustratedTabData();
					_003CisTabChanged_003E5__2 = rogueIllustratedEventView.TabDataList.Count != illustratedTabData.Count;
					if (!_003CisTabChanged_003E5__2)
					{
						for (int i = 0; i < rogueIllustratedEventView.TabDataList.Count; i++)
						{
							if (rogueIllustratedEventView.TabDataList[i].TabName != illustratedTabData[i].TabName)
							{
								_003CisTabChanged_003E5__2 = true;
								break;
							}
						}
					}
					rogueIllustratedEventView.TabDataList = illustratedTabData;
					List<CommonTabItemData> tabItemData = rogueIllustratedEventView.GetTabItemData(rogueIllustratedEventView.TabDataList);
					UniTask val = rogueIllustratedEventView.TabComponent.RefreshTabItemAsync(tabItemData, _003CisTabChanged_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabListAsync_003Ed__18>(ref val2, ref this);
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
				if (_003CisTabChanged_003E5__2)
				{
					int index = 0;
					if (rogueIllustratedEventView.CurSelectSeason != 0)
					{
						for (int j = 0; j < rogueIllustratedEventView.TabDataList.Count; j++)
						{
							RogueResTheme value = rogueIllustratedEventView.TabDataList[j].Config.Value;
							if (value.Id == rogueIllustratedEventView.CurSelectSeason)
							{
								index = j;
								break;
							}
						}
					}
					rogueIllustratedEventView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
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

	protected TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	protected TabViewComponent<RogueIllustratedTabData>? TabViewComponentInstance;

	private double? LastClickTime;

	protected List<RogueIllustratedTabData> TabDataList = new List<RogueIllustratedTabData>();

	protected bool IsNormalEvent = true;

	private int CurSelectSeason;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		IsNormalEvent = (bool)OpenParam;
		InitTabComponent();
	}

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshTabListAsync();
	}

	protected override void OnBeforeDestroy()
	{
		TabComponent = null;
	}

	protected void InitTabComponent()
	{
		TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(GetItem(0), new CommonTabComponentData<CommonTabItem>(ProxyCreate, ToggleCallBack, GetCommonData), OnCloseClicked);
		LastClickTime = null;
		TabComponent.SetCanChange(CanToggleChange);
		TabComponent.SetHelpButtonShowState(state: false);
		TabViewComponentInstance = new TabViewComponent<RogueIllustratedTabData>(GetItem(1));
	}

	private void OnCloseClicked()
	{
		CloseMe();
	}

	protected bool CanToggleChange(int index, bool? _)
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("panel_interval_time");
		if (!LastClickTime.HasValue || Time.Instance.Now - LastClickTime.Value >= (double?)intConfig)
		{
			return true;
		}
		return false;
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		LastClickTime = Time.Instance.Now;
		RogueIllustratedTabData rogueIllustratedTabData = TabDataList[index];
		EUiTabViewName tabViewName = GetTabViewName();
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		TabViewComponentInstance.ToggleCallBack(rogueIllustratedTabData, tabViewName, tabItemByIndex, IsNormalEvent);
		int curSelectSeason;
		if (!rogueIllustratedTabData.Config.HasValue)
		{
			curSelectSeason = 0;
		}
		else
		{
			RogueResTheme value = rogueIllustratedTabData.Config.Value;
			curSelectSeason = value.Id;
		}
		CurSelectSeason = curSelectSeason;
	}

	private CommonTabData GetCommonData(int index)
	{
		RogueIllustratedTabData rogueIllustratedTabData = TabDataList[index];
		return new CommonTabData(rogueIllustratedTabData.Icon, new CommonTabTitleData(rogueIllustratedTabData.TabName));
	}

	[AsyncStateMachine(typeof(_003CRefreshTabListAsync_003Ed__18))]
	private UniTask RefreshTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabListAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabListAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private EUiTabViewName GetTabViewName()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.RogueEventIllustratedView)[0];
		return (EUiTabViewName)val.ChildViewName;
	}

	private List<CommonTabItemData> GetTabItemData(List<RogueIllustratedTabData> tabData)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		int count = tabData.Count;
		List<CommonTabItemData> list = TabComponent.CreateTabItemDataByLength(count);
		for (int i = 0; i < count; i++)
		{
			RogueIllustratedTabData rogueIllustratedTabData = tabData[i];
			if (rogueIllustratedTabData != null)
			{
				list[i].RedDotName = (IsNormalEvent ? ERedDotName.RogueResIllustratedNormalTab : ERedDotName.RogueResIllustratedMapTab);
				CommonTabItemData commonTabItemData = list[i];
				ref Nullable config = ref rogueIllustratedTabData.Config;
				int value;
				if (!config.HasValue)
				{
					value = 0;
				}
				else
				{
					RogueResTheme valueOrDefault = config.GetValueOrDefault();
					value = valueOrDefault.Id;
				}
				commonTabItemData.RedDotUid = value;
			}
		}
		return list;
	}

	private List<RogueIllustratedTabData> GetIllustratedTabData()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		List<RogueIllustratedTabData> list = new List<RogueIllustratedTabData>();
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.RogueEventIllustratedView);
		if (viewTabList.Count == 0)
		{
			return list;
		}
		UiDynamicTab val = viewTabList[0];
		RogueIllustratedTabData rogueIllustratedTabData = new RogueIllustratedTabData();
		rogueIllustratedTabData.TabType = (IsNormalEvent ? ERogueHandbookType.NormalEvent : ERogueHandbookType.MapEvent);
		rogueIllustratedTabData.Icon = val.Icon;
		rogueIllustratedTabData.TabName = (IsNormalEvent ? "UiDynamicTab_114_TabName_Normal" : "UiDynamicTab_114_TabName_Map");
		rogueIllustratedTabData.Index = val.TabIndex;
		rogueIllustratedTabData.Config = null;
		list.Add(rogueIllustratedTabData);
		IReadOnlyList<RogueResTheme> configList = ConfigRogueResThemeAll.GetConfigList(true);
		if (configList == null)
		{
			return list;
		}
		for (int i = 0; i < configList.Count; i++)
		{
			RogueIllustratedTabData rogueIllustratedTabData2 = new RogueIllustratedTabData();
			rogueIllustratedTabData2.TabType = (IsNormalEvent ? ERogueHandbookType.NormalEvent : ERogueHandbookType.MapEvent);
			RogueResTheme val2 = configList[i];
			rogueIllustratedTabData2.Icon = val2.Icon;
			val2 = configList[i];
			rogueIllustratedTabData2.TabName = val2.Name;
			rogueIllustratedTabData2.Config = configList[i];
			rogueIllustratedTabData2.Index = i + 2;
			list.Add(rogueIllustratedTabData2);
		}
		return list;
	}
}
