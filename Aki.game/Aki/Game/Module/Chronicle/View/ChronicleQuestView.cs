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

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleQuestView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		Background,
		BackgroundMask,
		CaptionList,
		ChangeZone,
		Content
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateContentPanelAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleQuestView _003C_003E4__this;

		public string resourceId;

		public UiPanelBase panel;

		private Awaiter<AActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleQuestView chronicleQuestView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<AActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0107;
					}
					val2 = chronicleQuestView.LoadPrefabAsync(UiResourceConfig.Instance.GetResourcePath(resourceId), chronicleQuestView.GetItem(4)).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CCreateContentPanelAsync_003Ed__26>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val2.GetResult();
				if (result != null && !chronicleQuestView.IsDestroyOrDestroying && !chronicleQuestView.IsPendingDestroy)
				{
					UniTask val3 = panel.CreateByActorAsync(result);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateContentPanelAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_0107;
				}
				goto end_IL_000e;
				IL_0107:
				val.GetResult();
				chronicleQuestView.RefreshContent();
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_033e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleQuestView chronicleQuestView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0355;
					}
					chronicleQuestView.ZoneDataList = ChronicleModel.Instance.GetZoneDataList();
					int? zoneId = ((chronicleQuestView.OpenParam is ChronicleQuestViewParams chronicleQuestViewParams) ? new int?(chronicleQuestViewParams.ZoneId) : (chronicleQuestView.OpenParam as int?));
					chronicleQuestView.SelectedContentId = (chronicleQuestView.OpenParam as ChronicleQuestViewParams)?.ContentId ?? 0;
					chronicleQuestView.CurrentZone = NoLinq.FirstOrDefault<ChronicleZoneData>((IEnumerable<ChronicleZoneData>)chronicleQuestView.ZoneDataList, (Func<ChronicleZoneData, bool>)((ChronicleZoneData zone) => zone.ZoneId == zoneId));
					if (chronicleQuestView.CurrentZone == null)
					{
						chronicleQuestView.CurrentZone = NoLinq.FirstOrDefault<ChronicleZoneData>((IEnumerable<ChronicleZoneData>)chronicleQuestView.ZoneDataList, (Func<ChronicleZoneData, bool>)((ChronicleZoneData zone) => zone.BranchContents.Count > 0)) ?? NoLinq.FirstOrDefault<ChronicleZoneData>((IEnumerable<ChronicleZoneData>)chronicleQuestView.ZoneDataList);
					}
					UUIItem item = chronicleQuestView.GetItem(2);
					CommonTabComponentData<ChronicleQuestTabItem> data = new CommonTabComponentData<ChronicleQuestTabItem>((UUIItem? _, int? _) => new ChronicleQuestTabItem(), chronicleQuestView.OnSelectTab, chronicleQuestView.GetTabCommonData);
					chronicleQuestView.CaptionList = new TabComponentWithCaptionItem<ChronicleQuestTabItem>(item, data, chronicleQuestView.OnClickClose, bAsync: true)
					{
						NeedCaptionSwitchWithToggle = false
					};
					chronicleQuestView.ChangeZoneItem = new ChronicleQuestChangeZoneItem
					{
						OnClick = chronicleQuestView.OnClickChangeZone
					};
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						chronicleQuestView.CaptionList.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						chronicleQuestView.ChangeZoneItem.CreateThenShowByActorAsync(((UActorComponent)chronicleQuestView.GetItem(3)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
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
				Nullable contentById = ChronicleConfig.Instance.GetContentById(1);
				TabComponentWithCaptionItem<ChronicleQuestTabItem>? captionList = chronicleQuestView.CaptionList;
				object obj;
				WanderingTrailsContent valueOrDefault;
				if (!contentById.HasValue)
				{
					obj = null;
				}
				else
				{
					valueOrDefault = contentById.GetValueOrDefault();
					obj = valueOrDefault.Name;
				}
				if (obj == null)
				{
					obj = string.Empty;
				}
				captionList.SetTitleByTextIdAndArgNew((string)obj);
				object obj2;
				if (!contentById.HasValue)
				{
					obj2 = null;
				}
				else
				{
					valueOrDefault = contentById.GetValueOrDefault();
					obj2 = valueOrDefault.Icon;
				}
				if (obj2 == null)
				{
					obj2 = string.Empty;
				}
				string text = (string)obj2;
				chronicleQuestView.CaptionList.SetTitleIconVisible(!string.IsNullOrEmpty(text));
				if (!string.IsNullOrEmpty(text))
				{
					chronicleQuestView.CaptionList.SetTitleIcon(text);
				}
				chronicleQuestView.CaptionList.SetHelpButtonShowState(state: false);
				int length = ((chronicleQuestView.ZoneDataList.Count > 0) ? NoLinq.Max<ChronicleZoneData>((IEnumerable<ChronicleZoneData>)chronicleQuestView.ZoneDataList, (Func<ChronicleZoneData, int>)((ChronicleZoneData zone) => zone.BranchContents.Count)) : 0);
				val2 = chronicleQuestView.CaptionList.TabComponent.GetLayout().LoadGrid(length, bShow: false);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_0355;
				IL_0355:
				val.GetResult();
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

	private TabComponentWithCaptionItem<ChronicleQuestTabItem>? CaptionList;

	private ChronicleQuestChangeZoneItem? ChangeZoneItem;

	private ChronicleQuestExplore? ExplorePanel;

	private ChronicleQuestSide? SidePanel;

	private IReadOnlyList<ChronicleZoneData> ZoneDataList = Array.Empty<ChronicleZoneData>();

	private IReadOnlyList<ChronicleQuestTabData> TabDataList = Array.Empty<ChronicleQuestTabData>();

	private ChronicleZoneData? CurrentZone;

	private int SelectedContentId;

	private TimerHandle? QuestRefreshTimer;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshZone();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ChronicleDataUpdated, (Action)OnServerDataUpdated);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ChronicleDataUpdated, (Action)OnServerDataUpdated);
	}

	private void OnServerDataUpdated()
	{
		RefreshContent();
	}

	protected override void OnBeforeShow()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		if (IsContentPanelReady(SidePanel))
		{
			SidePanel.ResetExpanded();
		}
		RefreshContent();
		TimerHandle? questRefreshTimer = QuestRefreshTimer;
		if (questRefreshTimer != null)
		{
			questRefreshTimer.Remove();
		}
		QuestRefreshTimer = TimerSystem.RealTimeInstance.Forever((TTimerAction)((float _) =>
		{
			RefreshQuestStates();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnBeforeHide()
	{
		TimerHandle? questRefreshTimer = QuestRefreshTimer;
		if (questRefreshTimer != null)
		{
			questRefreshTimer.Remove();
		}
		QuestRefreshTimer = null;
		if (IsContentPanelReady(ExplorePanel))
		{
			ExplorePanel.SetActive(visibility: false);
		}
		if (IsContentPanelReady(SidePanel))
		{
			SidePanel.SetActive(visibility: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		TimerHandle? questRefreshTimer = QuestRefreshTimer;
		if (questRefreshTimer != null)
		{
			questRefreshTimer.Remove();
		}
		QuestRefreshTimer = null;
		CaptionList?.Destroy();
		ChangeZoneItem?.Destroy();
		ExplorePanel?.Destroy();
		SidePanel?.Destroy();
	}

	private void RefreshQuestStates()
	{
		if (IsShowOrShowing && !IsPendingDestroy && ChronicleModel.Instance.HasServerData)
		{
			if (IsContentPanelReady(ExplorePanel) && ExplorePanel.IsShowOrShowing)
			{
				ExplorePanel.RefreshStates();
			}
			if (IsContentPanelReady(SidePanel) && SidePanel.IsShowOrShowing)
			{
				SidePanel.RefreshStates();
			}
		}
	}

	private CommonTabData GetTabCommonData(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsContent contentConfig = TabDataList[index].ContentConfig;
		return new CommonTabData(contentConfig.Icon, null, new CommonTabTitleData(contentConfig.Name));
	}

	private void RefreshZone()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		ChangeZoneItem.SetActive(CurrentZone != null);
		if (CurrentZone != null)
		{
			WanderingTrailsZone zoneConfig = CurrentZone.ZoneConfig;
			SetTextureByPath(zoneConfig.BgImage, GetTexture(0));
			ChangeZoneItem.Refresh(CurrentZone);
		}
		TabDataList = NoLinq.WhereToList<ChronicleQuestTabData>((IEnumerable<ChronicleQuestTabData>)(CurrentZone?.BranchContents ?? Array.Empty<ChronicleQuestTabData>()), (Func<ChronicleQuestTabData, bool>)((ChronicleQuestTabData tab) => NoLinq.Any<WanderingTrailsBGroup>((IEnumerable<WanderingTrailsBGroup>)tab.BranchGroups, (Func<WanderingTrailsBGroup, bool>)ChronicleModel.Instance.IsBranchGroupVisible)));
		TabComponent<ChronicleQuestTabItem>? tabComponent = CaptionList.TabComponent;
		tabComponent.ResetSelectIndex();
		List<CommonTabItemData> data = CaptionList.CreateTabItemDataByLength(TabDataList.Count);
		tabComponent.GetLayout().RefreshByDataDirectlySync(data);
		CaptionList.SetTabRootActive(TabDataList.Count > 0);
		if (TabDataList.Count == 0)
		{
			SelectedContentId = 0;
			RefreshContent();
			return;
		}
		int index = 0;
		for (int num = 0; num < TabDataList.Count; num++)
		{
			WanderingTrailsContent contentConfig = TabDataList[num].ContentConfig;
			if (contentConfig.Id == SelectedContentId)
			{
				index = num;
				break;
			}
		}
		CaptionList.SelectToggleByIndex(index, bIgnored: true);
	}

	private void OnSelectTab(int index)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsContent contentConfig = TabDataList[index].ContentConfig;
		SelectedContentId = contentConfig.Id;
		RefreshContent();
	}

	private void RefreshContent()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (IsShowOrShowing && !IsPendingDestroy)
		{
			ChronicleQuestTabData chronicleQuestTabData = (ChronicleModel.Instance.HasServerData ? NoLinq.FirstOrDefault<ChronicleQuestTabData>((IEnumerable<ChronicleQuestTabData>)TabDataList, (Func<ChronicleQuestTabData, bool>)((ChronicleQuestTabData data) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				WanderingTrailsContent contentConfig = data.ContentConfig;
				return contentConfig.Id == SelectedContentId;
			})) : null);
			EChronicleQuestType selectedContentId = (EChronicleQuestType)SelectedContentId;
			bool flag = chronicleQuestTabData != null;
			if (flag)
			{
				bool flag2 = (uint)(selectedContentId - 101) <= 1u;
				flag = flag2;
			}
			bool flag3 = flag;
			bool flag4 = chronicleQuestTabData != null && selectedContentId == EChronicleQuestType.Side;
			if (flag3 && ExplorePanel == null)
			{
				ExplorePanel = new ChronicleQuestExplore();
				UniTaskExtensions.Forget(CreateContentPanelAsync(ExplorePanel, "UiItem_RecordQuestExplore"));
			}
			if (flag4 && SidePanel == null)
			{
				SidePanel = new ChronicleQuestSide();
				UniTaskExtensions.Forget(CreateContentPanelAsync(SidePanel, "UiItem_RecordQuestSide"));
			}
			if (IsContentPanelReady(ExplorePanel))
			{
				ExplorePanel.Refresh(flag3 ? chronicleQuestTabData : null);
				ExplorePanel.SetActive(flag3);
			}
			if (IsContentPanelReady(SidePanel))
			{
				SidePanel.Refresh(flag4 ? chronicleQuestTabData : null);
				SidePanel.SetActive(flag4);
			}
		}
	}

	private static bool IsContentPanelReady(UiPanelBase? panel)
	{
		if (panel != null)
		{
			if (!panel.IsStart && !panel.IsShowOrShowing)
			{
				return panel.IsHideOrHiding;
			}
			return true;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CCreateContentPanelAsync_003Ed__26))]
	private UniTask CreateContentPanelAsync(UiPanelBase panel, string resourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateContentPanelAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.panel = panel;
		obj.resourceId = resourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateContentPanelAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickChangeZone()
	{
		if (CurrentZone != null)
		{
			UiManager.Instance.OpenView(EUiViewName.ChronicleChangeZoneView, new ChronicleChangeZoneViewParams
			{
				ZoneIdList = NoLinq.WhereSelectToList<ChronicleZoneData, int>((IEnumerable<ChronicleZoneData>)ZoneDataList, (Func<ChronicleZoneData, bool>)((ChronicleZoneData zone) => zone.IsContentVisible(EChronicleContentType.Branch)), (Func<ChronicleZoneData, int>)((ChronicleZoneData zone) => zone.ZoneId)),
				CurrentZoneId = CurrentZone.ZoneId,
				OnChangeZoneClick = OnSelectZone,
				BlurSourceView = this
			});
		}
	}

	private void OnSelectZone(ChronicleZoneData zoneData)
	{
		if (!IsDestroyOrDestroying && CurrentZone?.ZoneId != zoneData.ZoneId)
		{
			CurrentZone = zoneData;
			RefreshZone();
		}
	}

	public void SelectBranchGroup(int zoneId, int contentId)
	{
		CurrentZone = NoLinq.FirstOrDefault<ChronicleZoneData>((IEnumerable<ChronicleZoneData>)ZoneDataList, (Func<ChronicleZoneData, bool>)((ChronicleZoneData zone) => zone.ZoneId == zoneId));
		SelectedContentId = contentId;
		RefreshZone();
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
