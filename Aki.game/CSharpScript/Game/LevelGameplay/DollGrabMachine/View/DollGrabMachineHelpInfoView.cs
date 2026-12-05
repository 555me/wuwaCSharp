using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabMachineHelpInfoView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabMachineHelpInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabMachineHelpInfoView CS_0024_003C_003E8__locals14 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILayoutBase? layoutBase = CS_0024_003C_003E8__locals14.GetLayoutBase(3);
					Func<TabItem> gridProxyCreateFunction = CS_0024_003C_003E8__locals14.CreateTabItem;
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(4)).GetOwner();
					CS_0024_003C_003E8__locals14.TabLayout = new GenericLayout<TabItem, int>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					CS_0024_003C_003E8__locals14.TabLayout.RefreshByData(new _003C_003Ez__ReadOnlyArray<int>(new int[2] { 0, 1 }), () =>
					{
						CS_0024_003C_003E8__locals14.TabLayout?.GetLayoutItemByIndex(0)?.SetToggleSelect(isSelected: true, fireEvent: true);
						CS_0024_003C_003E8__locals14.TabLayout?.GetLayoutItemByIndex(0)?.SetTabNameKey("KClaw_Tab_ItemDesc");
						CS_0024_003C_003E8__locals14.TabLayout?.GetLayoutItemByIndex(1)?.SetToggleSelect(isSelected: false, fireEvent: false);
						CS_0024_003C_003E8__locals14.TabLayout?.GetLayoutItemByIndex(1)?.SetTabNameKey("KClaw_Tab_GameplayDesc");
					});
					CS_0024_003C_003E8__locals14.SetMultiTemplateScrollView = new MultiTemplateScrollView(CS_0024_003C_003E8__locals14.GetMultiTemplateScrollViewComponent(2));
					CS_0024_003C_003E8__locals14.CaptionPanel = new DollGrabMachineHelpInfoCaptionPanel();
					UniTask val = UniTask.WhenAll(new UniTask[1] { CS_0024_003C_003E8__locals14.CaptionPanel.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(0)).GetOwner()) });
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

	private DollGrabMachineHelpInfoCaptionPanel? CaptionPanel;

	private GenericLayout<TabItem, int>? TabLayout;

	private MultiTemplateScrollView? SetMultiTemplateScrollView;

	private int SelectedTabIndex = -1;

	private List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	private LevelSequencePlayer? SequencePlayer;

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
		span[num2] = (2, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUILayoutBase));
		num2++;
		span[num2] = (4, typeof(UUIItem));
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

	protected override void OnBeforeShow()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}

	private TabItem CreateTabItem()
	{
		TabItem tabItem = new TabItem();
		tabItem.SetTabClickCallback(OnClickTab);
		return tabItem;
	}

	private void OnClickTab(int tabIndex)
	{
		if (SelectedTabIndex != tabIndex)
		{
			SelectedTabIndex = tabIndex;
			TabLayout?.SelectGridProxy(tabIndex);
			RefreshDescriptionScroll();
			SequencePlayer?.PlayLevelSequenceByName("Switch");
		}
	}

	private void RefreshDescriptionScroll()
	{
		InitScrollViewData();
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(ScrollDataList);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
		SetMultiTemplateScrollView?.RefreshByData(multiTemplateScrollViewRefreshContext);
	}

	private void InitScrollViewData()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		ScrollDataList = new List<IMultiTemplateGridData>();
		if (SelectedTabIndex == 0)
		{
			IReadOnlyList<DollGrabMachineHelpInfo> configList = ConfigDollGrabMachineHelpInfoAll.GetConfigList(true);
			if (configList == null)
			{
				return;
			}
			{
				foreach (DollGrabMachineHelpInfo item in configList)
				{
					DollGrabMachineHelpInfo current = item;
					IDollDescriptionItemData data = new DollDescriptionItemData
					{
						IconPath = current.IconPath,
						TextTitle = current.Name,
						TextContent = current.Description
					};
					DollDescriptionItemTemplateData dollDescriptionItemTemplateData = new DollDescriptionItemTemplateData();
					dollDescriptionItemTemplateData.Data = data;
					ScrollDataList.Add(dollDescriptionItemTemplateData);
				}
				return;
			}
		}
		IDollDescriptionItemData data2 = new DollDescriptionItemData
		{
			IconPath = "",
			TextTitle = "KClawIntro_Title",
			TextContent = "KClawIntro_Desc"
		};
		DollPlayDescriptionItemTemplateData dollPlayDescriptionItemTemplateData = new DollPlayDescriptionItemTemplateData();
		dollPlayDescriptionItemTemplateData.Data = data2;
		ScrollDataList.Add(dollPlayDescriptionItemTemplateData);
		IDollDescriptionItemData data3 = new DollDescriptionItemData
		{
			IconPath = "",
			TextTitle = "KClawRule_Title",
			TextContent = "KClawRule_Desc"
		};
		DollPlayDescriptionItemTemplateData dollPlayDescriptionItemTemplateData2 = new DollPlayDescriptionItemTemplateData();
		dollPlayDescriptionItemTemplateData2.Data = data3;
		ScrollDataList.Add(dollPlayDescriptionItemTemplateData2);
	}
}
