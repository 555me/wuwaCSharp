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

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class RealmBetweenTravelTaskView(UiViewInfo uiViewInfo) : UiViewBase(uiViewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsureMenuItems_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RealmBetweenTravelTaskView _003C_003E4__this;

		public List<RealmBetweenAreaData> areaDataList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RealmBetweenTravelTaskView realmBetweenTravelTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = realmBetweenTravelTaskView.GetItem(3);
					TWeakObjectPtr<UUIItem> contentUIItem = realmBetweenTravelTaskView.GetScrollView(2).ContentUIItem;
					if (realmBetweenTravelTaskView.MenuTabItems.Count == 0)
					{
						item.SetUIActive(false);
					}
					List<UniTask> list = new List<UniTask>();
					for (int i = realmBetweenTravelTaskView.MenuTabItems.Count; i < areaDataList.Count; i++)
					{
						UUIItem actor = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)TWeakObjectPtr<UUIItem>.op_Implicit(contentUIItem));
						RealmBetweenTabItem realmBetweenTabItem = new RealmBetweenTabItem(realmBetweenTravelTaskView.ActivityBaseData);
						realmBetweenTabItem.BindSelectedCallBack(realmBetweenTravelTaskView.TabSelectedCallBack);
						realmBetweenTabItem.BindIsSelectedOn(realmBetweenTravelTaskView.IsSelectedOn);
						realmBetweenTravelTaskView.MenuTabItems.Add(realmBetweenTabItem);
						list.Add(realmBetweenTabItem.Init(actor));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureMenuItems_003Ed__14>(ref val2, ref this);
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
				for (int j = 0; j < realmBetweenTravelTaskView.MenuTabItems.Count; j++)
				{
					bool uIActive = j < areaDataList.Count;
					realmBetweenTravelTaskView.MenuTabItems[j].GetRootItem().SetUIActive(uIActive);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RealmBetweenTravelTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RealmBetweenTravelTaskView CS_0024_003C_003E8__locals22 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals22.ActivityBaseData = CS_0024_003C_003E8__locals22.OpenParam as ActivityRealmBetweenData;
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals22.CaptionComponent = new PopupCaptionItem();
					CS_0024_003C_003E8__locals22.CaptionComponent.SetHelpCallBack(CS_0024_003C_003E8__locals22.OnClickHelpBtn);
					list.Add(CS_0024_003C_003E8__locals22.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals22.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals22.CaptionComponent.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals22.CloseMe();
					});
					CS_0024_003C_003E8__locals22.PanelReward = new RewardPanel(CS_0024_003C_003E8__locals22.ActivityBaseData);
					list.Add(CS_0024_003C_003E8__locals22.PanelReward.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals22.GetItem(1)).GetOwner()));
					CS_0024_003C_003E8__locals22.AddChild(CS_0024_003C_003E8__locals22.PanelReward);
					CS_0024_003C_003E8__locals22.AreaMissionItemScroll = new MultiTemplateScrollView(CS_0024_003C_003E8__locals22.GetMultiTemplateScrollViewComponent(4));
					((UUIScrollViewComponent)CS_0024_003C_003E8__locals22.AreaMissionItemScroll.ScrollView).OnScrollValueChange.Bind((Action<FVector2D>)CS_0024_003C_003E8__locals22.OnContentUpdate);
					CS_0024_003C_003E8__locals22.SequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals22.RootItem);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				UniTaskExtensions.Forget(CS_0024_003C_003E8__locals22.Refresh());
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
	private struct _003CPlayCloseSequence_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RealmBetweenTravelTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RealmBetweenTravelTaskView realmBetweenTravelTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = realmBetweenTravelTaskView.SequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>(), blockClick: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequence_003Ed__31>(ref val2, ref this);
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
	private struct _003CPlayStartSequence_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RealmBetweenTravelTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RealmBetweenTravelTaskView realmBetweenTravelTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTaskExtensions.Forget(realmBetweenTravelTaskView.Refresh());
					UniTask val = realmBetweenTravelTaskView.SequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>(), blockClick: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartSequence_003Ed__30>(ref val2, ref this);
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
	private struct _003CRefresh_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RealmBetweenTravelTaskView _003C_003E4__this;

		private List<RealmBetweenAreaData> _003CareaDataList_003E5__2;

		private int? _003CnewMenuTabIndex_003E5__3;

		private int _003CselectTabIndex_003E5__4;

		private List<IMultiTemplateGridData> _003CmissionGridDataList_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RealmBetweenTravelTaskView realmBetweenTravelTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					realmBetweenTravelTaskView.IsRefreshEnd = true;
					_003CareaDataList_003E5__2 = realmBetweenTravelTaskView.GetAreaDataList();
					_003CnewMenuTabIndex_003E5__3 = realmBetweenTravelTaskView.GetNewMenuTab();
					_003CselectTabIndex_003E5__4 = _003CnewMenuTabIndex_003E5__3.GetValueOrDefault();
					_003CmissionGridDataList_003E5__5 = realmBetweenTravelTaskView.GetMissionGridDataList(_003CareaDataList_003E5__2);
					UniTask val = realmBetweenTravelTaskView.EnsureMenuItems(_003CareaDataList_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__18>(ref val2, ref this);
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
				for (int i = 0; i < _003CareaDataList_003E5__2.Count; i++)
				{
					realmBetweenTravelTaskView.MenuTabItems[i].Update(_003CareaDataList_003E5__2[i], i);
				}
				MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(_003CmissionGridDataList_003E5__5);
				if (_003CnewMenuTabIndex_003E5__3.HasValue)
				{
					multiTemplateScrollViewRefreshContext.ScrollToGridIndex = realmBetweenTravelTaskView.GetMissionTitleIndexByMenuIndex(_003CareaDataList_003E5__2, _003CnewMenuTabIndex_003E5__3.Value);
				}
				realmBetweenTravelTaskView.AreaMissionItemScroll.RefreshByData(multiTemplateScrollViewRefreshContext);
				realmBetweenTravelTaskView.RebuildAreaMissionTitleOffsets(_003CmissionGridDataList_003E5__5);
				realmBetweenTravelTaskView.EnsureMissionScrollFitsLastArea(_003CmissionGridDataList_003E5__5);
				realmBetweenTravelTaskView.SetMenuTabSelected(_003CselectTabIndex_003E5__4, bOn: true, bFireEvent: true);
				realmBetweenTravelTaskView.EnsureMenuTabVisible(_003CselectTabIndex_003E5__4);
				if (_003CnewMenuTabIndex_003E5__3.HasValue)
				{
					int scrollToGridIndex = multiTemplateScrollViewRefreshContext.ScrollToGridIndex;
					(realmBetweenTravelTaskView.AreaMissionItemScroll?.GetProxyByGridIndex(scrollToGridIndex) as AreaTitleItem)?.PlayUnlockAnim();
				}
				realmBetweenTravelTaskView.IsRefreshEnd = false;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CareaDataList_003E5__2 = null;
				_003CmissionGridDataList_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CareaDataList_003E5__2 = null;
			_003CmissionGridDataList_003E5__5 = null;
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
	private struct _003CRefreshCurrentAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RealmBetweenTravelTaskView _003C_003E4__this;

		private List<RealmBetweenAreaData> _003CareaDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RealmBetweenTravelTaskView realmBetweenTravelTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					realmBetweenTravelTaskView.IsRefreshEnd = true;
					realmBetweenTravelTaskView.PanelReward?.Refresh();
					_003CareaDataList_003E5__2 = realmBetweenTravelTaskView.GetAreaDataList();
					UniTask val = realmBetweenTravelTaskView.EnsureMenuItems(_003CareaDataList_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrentAsync_003Ed__17>(ref val2, ref this);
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
				for (int i = 0; i < _003CareaDataList_003E5__2.Count; i++)
				{
					realmBetweenTravelTaskView.MenuTabItems[i].Update(_003CareaDataList_003E5__2[i], i);
				}
				List<IMultiTemplateGridData> missionGridDataList = realmBetweenTravelTaskView.GetMissionGridDataList(_003CareaDataList_003E5__2);
				int? newMenuTab = realmBetweenTravelTaskView.GetNewMenuTab();
				MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(missionGridDataList);
				if (newMenuTab.HasValue)
				{
					multiTemplateScrollViewRefreshContext.ScrollToGridIndex = realmBetweenTravelTaskView.GetMissionTitleIndexByMenuIndex(_003CareaDataList_003E5__2, newMenuTab.Value);
				}
				realmBetweenTravelTaskView.AreaMissionItemScroll.RefreshByData(multiTemplateScrollViewRefreshContext);
				realmBetweenTravelTaskView.RebuildAreaMissionTitleOffsets(missionGridDataList);
				realmBetweenTravelTaskView.EnsureMissionScrollFitsLastArea(missionGridDataList);
				if (newMenuTab.HasValue)
				{
					if (newMenuTab != realmBetweenTravelTaskView.TabSelectIndex)
					{
						realmBetweenTravelTaskView.SetMenuTabSelected(realmBetweenTravelTaskView.TabSelectIndex, bOn: false, bFireEvent: false);
					}
					realmBetweenTravelTaskView.SetMenuTabSelected(newMenuTab.Value, bOn: true, bFireEvent: false);
					realmBetweenTravelTaskView.EnsureMenuTabVisible(newMenuTab.Value);
					(realmBetweenTravelTaskView.AreaMissionItemScroll?.GetProxyByGridIndex(multiTemplateScrollViewRefreshContext.ScrollToGridIndex) as AreaTitleItem)?.PlayUnlockAnim();
				}
				realmBetweenTravelTaskView.IsRefreshEnd = false;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CareaDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CareaDataList_003E5__2 = null;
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

	private PopupCaptionItem? CaptionComponent;

	private ActivityRealmBetweenData ActivityBaseData;

	private RewardPanel? PanelReward;

	private bool IsRefreshEnd;

	private int TabSelectIndex = -1;

	private readonly List<RealmBetweenTabItem> MenuTabItems = new List<RealmBetweenTabItem>();

	private MultiTemplateScrollView? AreaMissionItemScroll;

	private readonly List<float> AreaMissionTitleOffsets = new List<float>();

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIMultiTemplateScrollViewComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RealmBetweenTaskRefresh, (Action)OnRealmBetweenTaskRefresh);
		EventSystem.Instance.Add(EEventName.RealmBetweenTaskNavigationNext, (Action)OnRealmBetweenTaskNavigationNext);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RealmBetweenTaskRefresh, (Action)OnRealmBetweenTaskRefresh);
		EventSystem.Instance.Remove(EEventName.RealmBetweenTaskNavigationNext, (Action)OnRealmBetweenTaskNavigationNext);
	}

	[AsyncStateMachine(typeof(_003CEnsureMenuItems_003Ed__14))]
	private UniTask EnsureMenuItems(List<RealmBetweenAreaData> areaDataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureMenuItems_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.areaDataList = areaDataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureMenuItems_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRealmBetweenTaskNavigationNext()
	{
		List<RealmBetweenAreaData> areaDataList = GetAreaDataList();
		int missionTitleIndexByMenuIndex = GetMissionTitleIndexByMenuIndex(areaDataList, TabSelectIndex);
		UUIItem val = (AreaMissionItemScroll.GetProxyByGridIndex(missionTitleIndexByMenuIndex + 1) as AreaTaskItem)?.GetFirstUiItem();
		if (val != null)
		{
			UiNavigationNewController.Instance.SetNavigationFocusForView(val);
		}
	}

	private void OnRealmBetweenTaskRefresh()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshCurrentAsync());
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrentAsync_003Ed__17))]
	private UniTask RefreshCurrentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrentAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrentAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__18))]
	private UniTask Refresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<IMultiTemplateGridData> GetMissionGridDataList(List<RealmBetweenAreaData> areaDataList)
	{
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		foreach (RealmBetweenAreaData areaData in areaDataList)
		{
			list.Add(new AreaTitleGridData(areaData, ActivityBaseData));
			if (areaData.IsUnlock)
			{
				foreach (ActivityTaskData areaTaskData in ActivityBaseData.GetAreaTaskDataList(areaData.AreaId))
				{
					list.Add(new AreaTaskGridData(areaTaskData, areaData, ActivityBaseData));
				}
			}
			else
			{
				list.Add(new AreaLockGuideGridData(areaData, ActivityBaseData));
			}
		}
		return list;
	}

	private int GetMissionTitleIndexByMenuIndex(List<RealmBetweenAreaData> areaDataList, int menuIndex)
	{
		int num = menuIndex;
		List<IMultiTemplateGridData> missionGridDataList = GetMissionGridDataList(areaDataList);
		for (int i = 0; i < missionGridDataList.Count; i++)
		{
			if (missionGridDataList[i].GetTemplateIndex() == 0)
			{
				num--;
				if (num < 0)
				{
					return i;
				}
			}
		}
		return 0;
	}

	private void RebuildAreaMissionTitleOffsets(List<IMultiTemplateGridData> flatDataList)
	{
		AreaMissionTitleOffsets.Clear();
		UUIMultiTemplateScrollViewComponent scrollView = AreaMissionItemScroll.ScrollView;
		float num = 0f;
		for (int i = 0; i < flatDataList.Count; i++)
		{
			if (flatDataList[i].GetTemplateIndex() == 0)
			{
				AreaMissionTitleOffsets.Add(num);
			}
			num += scrollView.GetLineHeightWhenVertical(i);
		}
	}

	private void EnsureMissionScrollFitsLastArea(List<IMultiTemplateGridData> flatDataList)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		UUIMultiTemplateScrollViewComponent scrollView = AreaMissionItemScroll.ScrollView;
		float height = ((ULGUIBehaviour)scrollView).RootUIComp.Get().GetHeight();
		float num = 0f;
		for (int i = 0; i < flatDataList.Count; i++)
		{
			float lineHeightWhenVertical = scrollView.GetLineHeightWhenVertical(i);
			num = ((i > 0 && flatDataList[i].GetTemplateIndex() == 0) ? lineHeightWhenVertical : (num + lineHeightWhenVertical));
		}
		if (num < height)
		{
			FMargin contentPadding = scrollView.GetContentPadding();
			contentPadding.Bottom = height - num;
			scrollView.SetContentPadding(contentPadding);
		}
	}

	private List<RealmBetweenAreaData> GetAreaDataList()
	{
		List<RealmBetweenAreaData> list = new List<RealmBetweenAreaData>();
		foreach (RealmBetweenAreaData allAreaDatum in ActivityBaseData.GetAllAreaData())
		{
			if (allAreaDatum.TravelTaskIdSet.Count > 0)
			{
				list.Add(allAreaDatum);
			}
		}
		list.Sort((RealmBetweenAreaData a, RealmBetweenAreaData b) => a.AreaId - b.AreaId);
		return list;
	}

	private void SetMenuTabSelected(int index, bool bOn, bool bFireEvent)
	{
		TabSelectIndex = index;
		if (index >= 0 && index < MenuTabItems.Count)
		{
			MenuTabItems[index].SetSelected(bOn, bFireEvent);
		}
	}

	private int? GetNewMenuTab()
	{
		List<RealmBetweenAreaData> areaDataList = GetAreaDataList();
		int? result = null;
		for (int i = 0; i < areaDataList.Count; i++)
		{
			int areaId = areaDataList[i].AreaId;
			bool areaNewUnlockState = ActivityBaseData.GetAreaNewUnlockState(areaId);
			if (!result.HasValue & areaNewUnlockState)
			{
				result = i;
			}
		}
		return result;
	}

	private void OnContentUpdate(FVector2D _)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (IsRefreshEnd || MenuTabItems.Count == 0 || AreaMissionTitleOffsets.Count == 0)
		{
			return;
		}
		float anchorOffsetY = ((UUIScrollViewComponent)AreaMissionItemScroll.ScrollView).ContentUIItem.Get().GetAnchorOffsetY();
		int num = FindAreaIndexByScroll(anchorOffsetY);
		if (num != TabSelectIndex)
		{
			SetMenuTabSelected(TabSelectIndex, bOn: false, bFireEvent: false);
			SetMenuTabSelected(num, bOn: true, bFireEvent: false);
			if (num >= 0 && num < MenuTabItems.Count)
			{
				MenuTabItems[num].MarkNewUnlockSeen();
			}
			EnsureMenuTabVisible(num);
		}
	}

	private int FindAreaIndexByScroll(float scrollY)
	{
		int num = 0;
		int num2 = AreaMissionTitleOffsets.Count - 1;
		while (num < num2)
		{
			int num3 = (num + num2 + 1) / 2;
			if (AreaMissionTitleOffsets[num3] <= scrollY)
			{
				num = num3;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		return num;
	}

	private void EnsureMenuTabVisible(int menuTabIndex)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewComponent scrollView = GetScrollView(2);
		UUIItem val = ((menuTabIndex >= 0 && menuTabIndex < MenuTabItems.Count) ? MenuTabItems[menuTabIndex].GetRootItem() : null);
		if (val == null)
		{
			return;
		}
		float height = ((ULGUIBehaviour)scrollView).RootUIComp.Get().Height;
		float height2 = scrollView.ContentUIItem.Get().GetHeight();
		float num = Math.Max(0f, height2 - height);
		if (!(num <= 0f))
		{
			float num2 = 0f - val.GetAnchorOffsetY();
			float num3 = num2 + val.GetHeight();
			float anchorOffsetY = scrollView.ContentUIItem.Get().GetAnchorOffsetY();
			float num4 = anchorOffsetY + height;
			if (!(num2 >= anchorOffsetY) || !(num3 <= num4))
			{
				float num5 = ((num2 < anchorOffsetY) ? num2 : (num3 - height));
				scrollView.SetScrollProgress(Math.Max(0f, Math.Min(1f, num5 / num)));
			}
		}
	}

	private void TabSelectedCallBack(RealmBetweenAreaData tabData, int index)
	{
		if (index != TabSelectIndex)
		{
			SetMenuTabSelected(TabSelectIndex, bOn: false, bFireEvent: false);
		}
		List<RealmBetweenAreaData> areaDataList = GetAreaDataList();
		int missionTitleIndexByMenuIndex = GetMissionTitleIndexByMenuIndex(areaDataList, index);
		TabSelectIndex = index;
		((UUIScrollViewComponent)AreaMissionItemScroll.ScrollView).StopMovement();
		AreaMissionItemScroll.ScrollView.ScrollToGridIndex(missionTitleIndexByMenuIndex, true);
	}

	[AsyncStateMachine(typeof(_003CPlayStartSequence_003Ed__30))]
	public UniTask PlayStartSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartSequence_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartSequence_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequence_003Ed__31))]
	public UniTask PlayCloseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequence_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequence_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsSelectedOn(RealmBetweenAreaData tabData, int index)
	{
		return TabSelectIndex == index;
	}

	private void OnClickHelpBtn()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		HelpController instance = HelpController.Instance;
		Activity value = ActivityBaseData.LocalConfig.Value;
		instance.OpenHelpById(value.HelpId);
	}
}
