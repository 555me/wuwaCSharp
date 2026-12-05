using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryTechnologyView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EHonamiStoryTechnologyComponent
	{
		FirstTreeNode,
		PnlTechnologyGrid,
		PnlTechnologyInfo,
		SvTreeInfo,
		ContentRootNode,
		CaptionItem,
		BoZaiTalkPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnTechNodeUpdate_003Eb__16_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryTechnologyView _003C_003E4__this;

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
			HonamiStoryTechnologyView honamiStoryTechnologyView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = honamiStoryTechnologyView.OnNodeUpdateAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnTechNodeUpdate_003Eb__16_0_003Ed>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryTechnologyView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected Obj, but got Unknown
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryTechnologyView honamiStoryTechnologyView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				HonamiStoryTechNodeData? currentSelectNode;
				int initSelectNodeId;
				switch (num)
				{
				default:
					honamiStoryTechnologyView.CaptionItem = new PopupCaptionItem();
					honamiStoryTechnologyView.FirstTreeNode = new HonamiStoryTechnologyNodeItem();
					honamiStoryTechnologyView.PnlTechnologyInfo = new HonamiStoryTechnologyInfoPanel();
					honamiStoryTechnologyView.BoZaiTalk = new HonamiStoryBozaiTalkPanel();
					honamiStoryTechnologyView.PnlNodeList = new GenericScrollViewNew<HonamiStoryTechnologyAreaItem, HonamiStoryTechAreaData>(honamiStoryTechnologyView.GetScrollViewWithScrollbar(3), honamiStoryTechnologyView.InitAreaItem, (AUIBaseActor)((UActorComponent)honamiStoryTechnologyView.GetItem(1)).GetOwner());
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						honamiStoryTechnologyView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryTechnologyView.GetItem(5)).GetOwner()),
						honamiStoryTechnologyView.FirstTreeNode.CreateThenShowByActorAsync(((UActorComponent)honamiStoryTechnologyView.GetItem(0)).GetOwner()),
						honamiStoryTechnologyView.PnlTechnologyInfo.CreateThenShowByActorAsync(((UActorComponent)honamiStoryTechnologyView.GetItem(2)).GetOwner()),
						honamiStoryTechnologyView.BoZaiTalk.CreateThenShowByActorAsync(((UActorComponent)honamiStoryTechnologyView.GetItem(6)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0159;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0159;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0227;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0227:
					val.GetResult();
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						honamiStoryTechnologyView.CaptionItem.SetCurrencyItemList(new int[1] { 80600001 }),
						honamiStoryTechnologyView.PnlNodeList.RefreshByDataAsync(HonamiStoryModel.Instance.GetTechAreaDataList)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					break;
					IL_0159:
					val.GetResult();
					honamiStoryTechnologyView.CaptionItem.SetCloseCallBack(honamiStoryTechnologyView.OnClickCloseBtn);
					honamiStoryTechnologyView.FirstTreeNode.OnClickToggleBack = honamiStoryTechnologyView.OnClickItem;
					HonamiStoryModel.Instance.CheckCurrentTalentTreeNode();
					currentSelectNode = HonamiStoryModel.Instance.CurrentSelectNode;
					if (currentSelectNode == null)
					{
						initSelectNodeId = -1;
					}
					else
					{
						HonamiStoryTalent getConfig = currentSelectNode.GetConfig;
						initSelectNodeId = getConfig.Id;
					}
					honamiStoryTechnologyView.InitSelectNodeId = initSelectNodeId;
					val2 = honamiStoryTechnologyView.FirstTreeNode.RefreshNodeAsyncByData(HonamiStoryModel.Instance.GetFirstTechnologyNode());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0227;
				}
				val.GetResult();
				HonamiStoryTechAreaData[] getTechAreaDataList = HonamiStoryModel.Instance.GetTechAreaDataList;
				honamiStoryTechnologyView.PnlNodeList.GetScrollItemByIndex(getTechAreaDataList.Length - 1).CloseLineRight();
				List<HonamiStoryTechnologyAreaItem> scrollItemList = honamiStoryTechnologyView.PnlNodeList.GetScrollItemList();
				for (int i = 0; i < scrollItemList.Count; i++)
				{
					honamiStoryTechnologyView.PnlNodeList.GetItemByIndex(i).SetUIParent(honamiStoryTechnologyView.GetItem(4), false);
				}
				Nullable randomDialogData = HonamiStoryModel.Instance.GetRandomDialogData(4);
				honamiStoryTechnologyView.BoZaiTalk.SetTalkInfoTextAndPlayAudio(randomDialogData);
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
	private struct _003COnNodeUpdateAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryTechnologyView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryTechnologyView honamiStoryTechnologyView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					if (honamiStoryTechnologyView.FirstTreeNode != null)
					{
						list.Add(honamiStoryTechnologyView.FirstTreeNode.RefreshNodeAsync());
					}
					List<HonamiStoryTechnologyAreaItem>.Enumerator enumerator = honamiStoryTechnologyView.PnlNodeList.GetScrollItemList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryTechnologyAreaItem current = enumerator.Current;
							if (current.GetNodeItemMap == null)
							{
								continue;
							}
							Dictionary<int, HonamiStoryTechnologyNodeItem>.ValueCollection.Enumerator enumerator2 = current.GetNodeItemMap.Values.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									HonamiStoryTechnologyNodeItem current2 = enumerator2.Current;
									list.Add(current2.RefreshNodeAsync());
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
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
					honamiStoryTechnologyView.PnlTechnologyInfo.Refresh(HonamiStoryModel.Instance.CurrentSelectNode);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnNodeUpdateAsync_003Ed__17>(ref val2, ref this);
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

	private const int COST_ITEM_ID = 80600001;

	private PopupCaptionItem? CaptionItem;

	private HonamiStoryTechnologyNodeItem? FirstTreeNode;

	private GenericScrollViewNew<HonamiStoryTechnologyAreaItem, HonamiStoryTechAreaData> PnlNodeList;

	private HonamiStoryTechnologyInfoPanel? PnlTechnologyInfo;

	private UUIExtendToggle? CurrentSelectToggle;

	private HonamiStoryBozaiTalkPanel? BoZaiTalk;

	private bool IsInitSelect;

	private int InitSelectNodeId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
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

	private void OnAfterRefreshOneNode(HonamiStoryTechnologyNodeItem? nodeItem)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (nodeItem == null)
		{
			return;
		}
		if (nodeItem.OnClickToggleBack == null)
		{
			nodeItem.OnClickToggleBack = OnClickItem;
		}
		if (IsInitSelect)
		{
			return;
		}
		int initSelectNodeId = InitSelectNodeId;
		HonamiStoryTalent nodeDataConfig = FirstTreeNode.GetNodeDataConfig();
		if (initSelectNodeId == nodeDataConfig.Id)
		{
			FirstTreeNode.SelectNode();
			UiNavigationNewController.Instance.SetNavigationFocusForView(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)FirstTreeNode.ToggleItem).RootUIComp), checkDirty: true, waitListenerActive: true);
			IsInitSelect = true;
			return;
		}
		int initSelectNodeId2 = InitSelectNodeId;
		nodeDataConfig = nodeItem.GetNodeDataConfig();
		if (initSelectNodeId2 == nodeDataConfig.Id)
		{
			nodeItem.SelectNode();
			UiNavigationNewController.Instance.SetNavigationFocusForView(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)nodeItem.ToggleItem).RootUIComp), checkDirty: true, waitListenerActive: true);
			GenericScrollViewNew<HonamiStoryTechnologyAreaItem, HonamiStoryTechAreaData> pnlNodeList = PnlNodeList;
			nodeDataConfig = nodeItem.GetNodeDataConfig();
			UUIItem itemByIndex = pnlNodeList.GetItemByIndex(nodeDataConfig.Area - 1);
			if (itemByIndex != null)
			{
				PnlNodeList.LateScrollTo(itemByIndex);
			}
			IsInitSelect = true;
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnHonamiStoryTechNodeLevelUpdate, (Action)OnTechNodeUpdate);
		EventSystem.Instance.Add(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotEnd));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryTechNodeLevelUpdate, (Action)OnTechNodeUpdate);
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotEnd));
	}

	private void OnTechNodeUpdate()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		new UiAsyncTask("TechNodeUpdate", [AsyncStateMachine(typeof(_003C_003COnTechNodeUpdate_003Eb__16_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnTechNodeUpdate_003Eb__16_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnTechNodeUpdate_003Eb__16_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}).Run();
		if (BoZaiTalk != null)
		{
			Nullable randomDialogData = HonamiStoryModel.Instance.GetRandomDialogData(5);
			BoZaiTalk.SetTalkInfoTextAndPlayAudio(randomDialogData);
		}
	}

	[AsyncStateMachine(typeof(_003COnNodeUpdateAsync_003Ed__17))]
	private UniTask OnNodeUpdateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnNodeUpdateAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnNodeUpdateAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private HonamiStoryTechnologyAreaItem InitAreaItem()
	{
		return new HonamiStoryTechnologyAreaItem
		{
			OnAfterRefreshOneNode = OnAfterRefreshOneNode
		};
	}

	private void OnClickItem(HonamiStoryTechnologyNodeItem node, HonamiStoryTechNodeData data, UUIExtendToggle toggle)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectToggle != null && CurrentSelectToggle != toggle)
		{
			CurrentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		HonamiStoryModel.Instance.CurrentSelectNode = data;
		HonamiStoryModel.Instance.CurrentSelectNodeItem = node;
		PnlTechnologyInfo.Refresh(data);
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnPlotEnd(PlotResultInfo plotResult)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryModel instance = HonamiStoryModel.Instance;
		if (instance.CurrentSelectNode != null)
		{
			HonamiStoryTalent getConfig = instance.CurrentSelectNode.GetConfig;
			if (getConfig.Type == 1)
			{
				UiManager.Instance.ResetToBattleView();
			}
		}
	}
}
