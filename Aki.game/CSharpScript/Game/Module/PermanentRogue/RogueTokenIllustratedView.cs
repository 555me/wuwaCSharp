using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueTokenIllustratedView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshTabListAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueTokenIllustratedView _003C_003E4__this;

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
			RogueTokenIllustratedView rogueTokenIllustratedView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<RogueIllustratedTabData> illustratedTabData = rogueTokenIllustratedView.GetIllustratedTabData();
					_003CisTabChanged_003E5__2 = rogueTokenIllustratedView.TabDataList.Count != illustratedTabData.Count;
					if (!_003CisTabChanged_003E5__2)
					{
						for (int i = 0; i < rogueTokenIllustratedView.TabDataList.Count; i++)
						{
							if (rogueTokenIllustratedView.TabDataList[i].TabName != illustratedTabData[i].TabName)
							{
								_003CisTabChanged_003E5__2 = true;
								break;
							}
						}
					}
					rogueTokenIllustratedView.TabDataList = illustratedTabData;
					List<CommonTabItemData> tabItemData = rogueTokenIllustratedView.GetTabItemData(rogueTokenIllustratedView.TabDataList);
					UniTask val = rogueTokenIllustratedView.TabComponent.RefreshTabItemAsync(tabItemData, _003CisTabChanged_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabListAsync_003Ed__13>(ref val2, ref this);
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
					if (rogueTokenIllustratedView.CurSelectSeason != 0)
					{
						for (int j = 0; j < rogueTokenIllustratedView.TabDataList.Count; j++)
						{
							RogueResTheme value = rogueTokenIllustratedView.TabDataList[j].Config.Value;
							if (value.Id == rogueTokenIllustratedView.CurSelectSeason)
							{
								index = j;
								break;
							}
						}
					}
					rogueTokenIllustratedView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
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

	private int CurSelectSeason;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIExtendToggle))
		};
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		InitTabComponent();
		InitExtendToggle();
	}

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshTabListAsync();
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
		CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(GetItem(0), data, OnCloseClicked);
		LastClickTime = null;
		TabComponent.SetHelpButtonShowState(state: false);
		TabComponent.SetCanChange(CanToggleChange);
		TabViewComponentInstance = new TabViewComponent<RogueIllustratedTabData>(GetItem(1));
	}

	protected void InitExtendToggle()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		EToggleState val = (EToggleState)(RogueBattleModel.Instance.DescMode != EDescModel.DETAIL);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnExtendToggleStateChange);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTabListAsync_003Ed__13))]
	private UniTask RefreshTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabListAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabListAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<CommonTabItemData> GetTabItemData(List<RogueIllustratedTabData> tabData)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		int count = tabData.Count;
		List<CommonTabItemData> list = TabComponent.CreateTabItemDataByLength(count);
		for (int i = 0; i < count; i++)
		{
			RogueIllustratedTabData rogueIllustratedTabData = tabData[i];
			if (rogueIllustratedTabData != null)
			{
				list[i].RedDotName = ERedDotName.RogueResIllustratedTokenTab;
				CommonTabItemData commonTabItemData = list[i];
				int value;
				if (!rogueIllustratedTabData.Config.HasValue)
				{
					value = 0;
				}
				else
				{
					RogueResTheme value2 = rogueIllustratedTabData.Config.Value;
					value = value2.Id;
				}
				commonTabItemData.RedDotUid = value;
			}
		}
		return list;
	}

	private CommonTabData GetCommonData(int index)
	{
		RogueIllustratedTabData rogueIllustratedTabData = TabDataList[index];
		return new CommonTabData(rogueIllustratedTabData.Icon, new CommonTabTitleData(rogueIllustratedTabData.TabName));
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
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		LastClickTime = Time.Instance.Now;
		RogueIllustratedTabData rogueIllustratedTabData = TabDataList[index];
		EUiTabViewName tabViewName = GetTabViewName();
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		EToggleState toggleState = GetExtendToggle(3).GetToggleState();
		TabViewComponentInstance.ToggleCallBack(rogueIllustratedTabData, tabViewName, tabItemByIndex, toggleState);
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

	private void OnExtendToggleStateChange(EToggleState newState)
	{
		RogueBattleModel.Instance.ChangeDescMode();
	}

	private EUiTabViewName GetTabViewName()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.RogueTokenIllustratedView);
		if (viewTabList.Count == 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)78, "Missing Rogue Illustrated View Config, Use Default", default(ReadOnlySpan<(string, object)>));
			return EUiTabViewName.RogueIllustratedTokenTabView;
		}
		UiDynamicTab val = viewTabList[0];
		return (EUiTabViewName)val.ChildViewName;
	}

	private List<RogueIllustratedTabData> GetIllustratedTabData()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		List<RogueIllustratedTabData> list = new List<RogueIllustratedTabData>();
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.RogueTokenIllustratedView);
		if (viewTabList.Count == 0)
		{
			return list;
		}
		UiDynamicTab val = viewTabList[0];
		RogueIllustratedTabData rogueIllustratedTabData = new RogueIllustratedTabData();
		rogueIllustratedTabData.TabType = ERogueHandbookType.Token;
		rogueIllustratedTabData.Icon = val.Icon;
		rogueIllustratedTabData.TabName = val.TabName;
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
			rogueIllustratedTabData2.TabType = ERogueHandbookType.Token;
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
