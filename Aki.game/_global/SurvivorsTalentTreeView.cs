using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsTalentTreeView : UiViewBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnTalentNodeUpdate_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass13_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.OnNodeUpdateAsync(obj.selectNodeId);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnTalentNodeUpdate_003Eb__0_003Ed>(ref val2, ref this);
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

		public SurvivorsTalentTreeView _003C_003E4__this;

		public int selectNodeId;

		[AsyncStateMachine(typeof(_003C_003COnTalentNodeUpdate_003Eb__0_003Ed))]
		internal UniTask _003COnTalentNodeUpdate_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnTalentNodeUpdate_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnTalentNodeUpdate_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnClickNode_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass17_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass17_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.SkillInfoPanel.RefreshAsync(obj.node);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnClickNode_003Eb__0_003Ed>(ref val2, ref this);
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

		public SurvivorsTalentTreeView _003C_003E4__this;

		public SurvivorsTalentNode node;

		[AsyncStateMachine(typeof(_003C_003COnClickNode_003Eb__0_003Ed))]
		internal UniTask _003COnClickNode_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnClickNode_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnClickNode_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTalentTreeView _003C_003E4__this;

		private SurvivorsActivityData _003CactData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected Obj, but got Unknown
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTalentTreeView survivorsTalentTreeView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003CactData_003E5__2 = SurvivorsRogueModel.Instance.ActivityData;
					if (_003CactData_003E5__2 != null)
					{
						_003CactData_003E5__2.CheckCurrentTalentTreeNode();
						survivorsTalentTreeView.SeqPlayer = new LevelSequencePlayer(survivorsTalentTreeView.RootItem);
						survivorsTalentTreeView.CaptionItem = new PopupCaptionItem();
						survivorsTalentTreeView.SkillInfoPanel = new SurvivorsTalentTreeSkillInfoPanel();
						survivorsTalentTreeView.FirstNodeItem = new SurvivorsTalentTreeSkillNodeItem();
						survivorsTalentTreeView.AreaScroll = new GenericScrollViewNew<SurvivorsTalentTreeAreaItem, SurvivorsTalentAreaData>(survivorsTalentTreeView.GetScrollViewWithScrollbar(0), survivorsTalentTreeView.InitAreaItem, (AUIBaseActor)((UActorComponent)survivorsTalentTreeView.GetItem(2)).GetOwner());
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
						{
							survivorsTalentTreeView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)survivorsTalentTreeView.GetItem(4)).GetOwner()),
							survivorsTalentTreeView.SkillInfoPanel.CreateThenShowByActorAsync(((UActorComponent)survivorsTalentTreeView.GetItem(3)).GetOwner()),
							survivorsTalentTreeView.FirstNodeItem.CreateThenShowByActorAsync(((UActorComponent)survivorsTalentTreeView.GetItem(1)).GetOwner())
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_0164;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0164;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d2;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0164:
					val.GetResult();
					val2 = survivorsTalentTreeView.FirstNodeItem.RefreshNodeAsyncByData(_003CactData_003E5__2.GetFirstTalentNode());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_01d2;
					IL_01d2:
					val.GetResult();
					survivorsTalentTreeView.FirstNodeItem.OnClickToggleBack = survivorsTalentTreeView.OnClickNode;
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						survivorsTalentTreeView.CaptionItem.SetCurrencyItemList(new int[1] { 80400003 }),
						survivorsTalentTreeView.AreaScroll.RefreshByDataAsync(_003CactData_003E5__2.AreaDataList)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				survivorsTalentTreeView.CaptionItem.SetHelpCallBack(survivorsTalentTreeView.OnClickHelpBtn);
				survivorsTalentTreeView.CaptionItem.SetCloseCallBack(survivorsTalentTreeView.OnClickCloseBtn);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactData_003E5__2 = null;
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
	private struct _003COnNodeUpdateAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTalentTreeView _003C_003E4__this;

		public int selectNodeId;

		private SurvivorsTalentTreeSkillNodeItem _003CselectNodeItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTalentTreeView survivorsTalentTreeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					_003CselectNodeItem_003E5__2 = null;
					if (survivorsTalentTreeView.FirstNodeItem != null)
					{
						list.Add(survivorsTalentTreeView.FirstNodeItem.RefreshNodeAsync());
						if (selectNodeId == survivorsTalentTreeView.FirstNodeItem.Node.NodeId)
						{
							_003CselectNodeItem_003E5__2 = survivorsTalentTreeView.FirstNodeItem;
						}
					}
					List<SurvivorsTalentTreeAreaItem>.Enumerator enumerator = survivorsTalentTreeView.AreaScroll.GetScrollItemList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							Dictionary<SurvivorsTalentNode, SurvivorsTalentTreeSkillNodeItem>.ValueCollection.Enumerator enumerator2 = enumerator.Current.NodeItemMap.Values.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									SurvivorsTalentTreeSkillNodeItem current = enumerator2.Current;
									list.Add(current.RefreshNodeAsync());
									if (selectNodeId == current.Node.NodeId)
									{
										_003CselectNodeItem_003E5__2 = current;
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
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnNodeUpdateAsync_003Ed__14>(ref val2, ref this);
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
				if (_003CselectNodeItem_003E5__2 != null)
				{
					_003CselectNodeItem_003E5__2.SelectNode();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CselectNodeItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CselectNodeItem_003E5__2 = null;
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

	private const int TALENT_TREE_COST_ITEM_ID = 80400003;

	private SurvivorsTalentTreeSkillNodeItem? CurSelectNodeItem;

	private SurvivorsTalentTreeSkillNodeItem? FirstNodeItem;

	private GenericScrollViewNew<SurvivorsTalentTreeAreaItem, SurvivorsTalentAreaData> AreaScroll;

	private PopupCaptionItem? CaptionItem;

	private SurvivorsTalentTreeSkillInfoPanel? SkillInfoPanel;

	private UUIExtendToggle? CurrentSelectToggle;

	private LevelSequencePlayer SeqPlayer;

	public SurvivorsTalentTreeView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SurvivorsRogueTalentNodeUpdate, OnTalentNodeUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SurvivorsRogueTalentNodeUpdate, (Delegate)new Action<int>(OnTalentNodeUpdate));
	}

	private void OnTalentNodeUpdate(int selectNodeId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.selectNodeId = selectNodeId;
		new UiAsyncTask("TalentNodeUpdate", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass13_0._003C_003COnTalentNodeUpdate_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass13_0._003C_003COnTalentNodeUpdate_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass13_0._003C_003COnTalentNodeUpdate_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}).Run();
	}

	[AsyncStateMachine(typeof(_003COnNodeUpdateAsync_003Ed__14))]
	private UniTask OnNodeUpdateAsync(int selectNodeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnNodeUpdateAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.selectNodeId = selectNodeId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnNodeUpdateAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SurvivorsActivityController.Instance.CheckIsActivityClose();
	}

	private void OnAfterRefreshOneNode(SurvivorsTalentTreeSkillNodeItem? nodeItem)
	{
		SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
		if (activityData == null || nodeItem == null || nodeItem.Node == null)
		{
			return;
		}
		nodeItem.OnClickToggleBack = OnClickNode;
		if (activityData.CurrentSelectNode.NodeId == FirstNodeItem.Node.NodeId && CurSelectNodeItem == null)
		{
			CurSelectNodeItem = FirstNodeItem;
			CurSelectNodeItem.SelectNode();
		}
		else if (activityData.CurrentSelectNode.NodeId == nodeItem.Node.NodeId)
		{
			UUIItem itemByIndex = AreaScroll.GetItemByIndex(nodeItem.Node.AreaId - 1);
			if (itemByIndex != null)
			{
				AreaScroll.LateScrollTo(itemByIndex);
			}
			CurSelectNodeItem = nodeItem;
			CurSelectNodeItem.SelectNode();
		}
	}

	private void OnClickNode(SurvivorsTalentNode node, UUIExtendToggle toggle)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass17_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.node = node;
		if (CurrentSelectToggle != null)
		{
			CurrentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentSelectToggle.SetToggleState((EToggleState)1, false, false, false);
		UiNavigationNewController.Instance.SetNavigationFocusForView(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)CurrentSelectToggle).RootUIComp));
		SeqPlayer.StopSequenceByKey("Switch");
		SeqPlayer.PlayLevelSequenceByName("Switch");
		new UiAsyncTask("RefreshSkillInfo", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass17_0._003C_003COnClickNode_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass17_0._003C_003COnClickNode_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass17_0._003C_003COnClickNode_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}).Run();
	}

	private SurvivorsTalentTreeAreaItem InitAreaItem()
	{
		return new SurvivorsTalentTreeAreaItem
		{
			OnAfterRefreshOneNode = OnAfterRefreshOneNode
		};
	}

	private void OnClickHelpBtn()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsActivityConfig value = SurvivorsRogueModel.Instance.GetRogueActivityConfig().Value;
		int helpId = value.HelpId;
		HelpController.Instance.OpenHelpById(helpId);
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
