using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreePictureNodeItem : QuestTreeNodeItemBase<QuestTreeNodeData>
{
	private class EComponentDefine
	{
		public const int ToggleQuest = 0;

		public const int TextureQuest = 1;

		public const int ItemLock = 2;

		public const int ItemFinish = 3;

		public const int ItemAvailable = 4;

		public const int ItemTrack = 5;

		public const int ItemInProgress = 6;

		public const int SpriteType = 7;

		public const int TextName = 8;

		public const int ItemNew = 9;

		public const int ItemLeftLineDown = 10;

		public const int ItemLeftLineUp = 11;

		public const int ItemMainLine = 12;

		public const int ItemChildNodeAreaUp = 13;

		public const int SprintTopLineTypeA = 14;

		public const int SprintTopLineTypeB = 15;

		public const int ItemChildNodeParentUp = 16;

		public const int ItemChildNodeAreaDown = 17;

		public const int LayoutChildNodeParentDown = 18;

		public const int ItemChildNodeGroupTemplate = 19;

		public const int ItemNextNodeAreaDownForSeries = 20;

		public const int ItemNextNodeParentDownForSeries = 21;

		public const int ItemNextNodeAreaDownForPicture = 22;

		public const int ItemNextNodeParentDownForPicture = 23;

		public const int ItemNextNodeAreaDownForText = 24;

		public const int ItemNextNodeParentDownForText = 25;

		public const int ItemNextNodeAreaParallelForPicture = 26;

		public const int ItemNextNodeParentParallelForPicture = 27;

		public const int ItemNextNodeAreaParallelForOther = 28;

		public const int ItemNextNodeParentParallelForOther = 29;

		public const int ItemRightLineShort = 30;

		public const int ItemRightLineUp = 31;

		public const int ItemSizeControlTop = 32;

		public const int ItemSizeControlBottom = 33;

		public const int SizeLine = 34;

		public const int RecallingItem = 35;

		public const int InRecallProgressItem = 36;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAttachNextNodeDown_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeNodeData nextNode;

		public QuestTreePictureNodeItem _003C_003E4__this;

		private Awaiter<IQuestTreeNodeItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreePictureNodeItem questTreePictureNodeItem = _003C_003E4__this;
			try
			{
				Awaiter<IQuestTreeNodeItem> val2;
				if (num != 0)
				{
					UUIItem val = null;
					QuestTreeNode config = nextNode.Config;
					val = config.NodeType switch
					{
						1 => questTreePictureNodeItem.GetItem(23), 
						2 => questTreePictureNodeItem.GetItem(25), 
						3 => questTreePictureNodeItem.GetItem(21), 
						_ => questTreePictureNodeItem.GetItem(23), 
					};
					val2 = questTreePictureNodeItem.Loader.LoadNodeItem(nextNode, val).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IQuestTreeNodeItem>, _003CAttachNextNodeDown_003Ed__31>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IQuestTreeNodeItem result = val2.GetResult();
				questTreePictureNodeItem.Child = result;
				questTreePictureNodeItem.HasChildForCurrentData = questTreePictureNodeItem.Child != null;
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
	private struct _003CAttachNextNodeParallel_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeNodeData nextNode;

		public QuestTreePictureNodeItem _003C_003E4__this;

		private Awaiter<IQuestTreeNodeItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreePictureNodeItem questTreePictureNodeItem = _003C_003E4__this;
			try
			{
				Awaiter<IQuestTreeNodeItem> val;
				if (num != 0)
				{
					QuestTreeNode config = nextNode.Config;
					UUIItem parent = ((config.NodeType == 1) ? questTreePictureNodeItem.GetItem(27) : questTreePictureNodeItem.GetItem(29));
					val = questTreePictureNodeItem.Loader.LoadNodeItem(nextNode, parent).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IQuestTreeNodeItem>, _003CAttachNextNodeParallel_003Ed__30>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IQuestTreeNodeItem result = val.GetResult();
				questTreePictureNodeItem.Child = result;
				questTreePictureNodeItem.HasChildForCurrentData = questTreePictureNodeItem.Child != null;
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
	private struct _003CCreateSelf_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreePictureNodeItem _003C_003E4__this;

		public UUIItem parent;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreePictureNodeItem questTreePictureNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = questTreePictureNodeItem.CreateThenShowByResourceIdAsync("UiItem_TaskTreeBranch", parent);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSelf_003Ed__19>(ref val2, ref this);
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
	private struct _003CRefreshAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreePictureNodeItem _003C_003E4__this;

		public QuestTreeNodeData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreePictureNodeItem questTreePictureNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = questTreePictureNodeItem.UpdateDataAsync(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__23>(ref val2, ref this);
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
	private struct _003CRefreshChildNode_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreePictureNodeItem _003C_003E4__this;

		public QuestTreeNodeData data;

		private bool _003CisFirstNodeOfPredecessorUnion_003E5__2;

		private bool _003CisLastNodeOfPredecessorUnion_003E5__3;

		private bool _003CisInPredecessorUnion_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_040e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0413: Unknown result type (might be due to invalid IL or missing references)
			//IL_041b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_033e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_0444: Unknown result type (might be due to invalid IL or missing references)
			//IL_0449: Unknown result type (might be due to invalid IL or missing references)
			//IL_046c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0471: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreePictureNodeItem questTreePictureNodeItem = _003C_003E4__this;
			try
			{
				QuestTreeNode config;
				UniTask val2;
				Awaiter val;
				List<List<QuestTreeNodeData>> directChildrenGroupsInDownArea;
				UUIItem? item3;
				UUIItem? item4;
				UUIItem? item5;
				UUIItem? item6;
				UUIItem? item7;
				switch (num)
				{
				default:
					questTreePictureNodeItem.HasChildForCurrentData = false;
					questTreePictureNodeItem.HideAllChildArea();
					if (data.State == EQuestTreeNodeState.Finished)
					{
						_003CisFirstNodeOfPredecessorUnion_003E5__2 = data.IsFirstNodeOfPredecessorUnion();
						_003CisLastNodeOfPredecessorUnion_003E5__3 = data.IsLastNodeOfPredecessorUnion();
						_003CisInPredecessorUnion_003E5__4 = data.IsInPredecessorUnion();
						config = data.Config;
						if (config.QuestType == 1)
						{
							questTreePictureNodeItem.GetItem(12).SetUIActive(!data.IsLastMainNodeOfChapter());
							List<List<QuestTreeNodeData>> directChildrenGroupsInUpArea = data.GetDirectChildrenGroupsInUpArea();
							if (directChildrenGroupsInUpArea.Count > 0)
							{
								QuestTreeNodeData questTreeNodeData = directChildrenGroupsInUpArea[0][0];
								UUIItem? item = questTreePictureNodeItem.GetItem(14);
								config = questTreeNodeData.Config;
								item.SetUIActive(config.NodeType == 1);
								UUIItem? item2 = questTreePictureNodeItem.GetItem(15);
								config = questTreeNodeData.Config;
								item2.SetUIActive(config.NodeType != 1);
								questTreePictureNodeItem.GetItem(13).SetUIActive(true);
								((ULGUIBehaviour)questTreePictureNodeItem.GetVerticalLayout(16)).GetRootComponent().SetUIActive(true);
								val2 = questTreePictureNodeItem.LayoutChildrenGroupUp.RefreshByDataAsync(directChildrenGroupsInUpArea);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshChildNode_003Ed__29>(ref val, ref this);
									return;
								}
								goto IL_01a0;
							}
							goto IL_01a7;
						}
						if (_003CisInPredecessorUnion_003E5__4 & _003CisFirstNodeOfPredecessorUnion_003E5__2)
						{
							if (data.NextQuestNode != null && data.NextQuestNode.State != EQuestTreeNodeState.None)
							{
								val2 = questTreePictureNodeItem.AttachNextNodeDown(data.NextQuestNode);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshChildNode_003Ed__29>(ref val, ref this);
									return;
								}
								goto IL_02f7;
							}
						}
						else
						{
							if ((data.NextQuestNode?.PreQuestNodes.Count ?? 0) != 1)
							{
								break;
							}
							if (data.NextQuestNode != null && data.NextQuestNode.State != EQuestTreeNodeState.None)
							{
								val2 = questTreePictureNodeItem.AttachNextNodeParallel(data.NextQuestNode);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshChildNode_003Ed__29>(ref val, ref this);
									return;
								}
								goto IL_042a;
							}
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a0;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024f;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02f7;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_042a;
					}
					IL_01a7:
					directChildrenGroupsInDownArea = data.GetDirectChildrenGroupsInDownArea();
					if (directChildrenGroupsInDownArea.Count <= 0)
					{
						break;
					}
					questTreePictureNodeItem.GetItem(17).SetUIActive(true);
					((ULGUIBehaviour)questTreePictureNodeItem.GetVerticalLayout(18)).GetRootComponent().SetUIActive(true);
					val2 = questTreePictureNodeItem.LayoutChildrenGroup.RefreshByDataAsync(directChildrenGroupsInDownArea);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshChildNode_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_024f;
					IL_02f7:
					val.GetResult();
					item3 = questTreePictureNodeItem.GetItem(22);
					config = data.NextQuestNode.Config;
					item3.SetUIActive(config.NodeType == 1);
					item4 = questTreePictureNodeItem.GetItem(20);
					config = data.NextQuestNode.Config;
					item4.SetUIActive(config.NodeType != 3);
					item5 = questTreePictureNodeItem.GetItem(24);
					config = data.NextQuestNode.Config;
					item5.SetUIActive(config.NodeType == 2);
					break;
					IL_024f:
					val.GetResult();
					break;
					IL_042a:
					val.GetResult();
					item6 = questTreePictureNodeItem.GetItem(26);
					config = data.NextQuestNode.Config;
					item6.SetUIActive(config.NodeType == 1);
					item7 = questTreePictureNodeItem.GetItem(28);
					config = data.NextQuestNode.Config;
					item7.SetUIActive(config.NodeType != 1);
					break;
					IL_01a0:
					val.GetResult();
					goto IL_01a7;
				}
				questTreePictureNodeItem.GetItem(31).SetUIActive(_003CisLastNodeOfPredecessorUnion_003E5__3);
				questTreePictureNodeItem.GetItem(30).SetUIActive(_003CisInPredecessorUnion_003E5__4 && !_003CisFirstNodeOfPredecessorUnion_003E5__2 && !_003CisLastNodeOfPredecessorUnion_003E5__3);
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
	private struct _003CUpdateDataAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreePictureNodeItem _003C_003E4__this;

		public QuestTreeNodeData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreePictureNodeItem questTreePictureNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					questTreePictureNodeItem.PendingDataUpdates++;
					questTreePictureNodeItem.HasRefreshedData = false;
					questTreePictureNodeItem.Data = data;
					questTreePictureNodeItem.RefreshInfo(data);
					questTreePictureNodeItem.RefreshRecallInfo(data);
					UniTask val = questTreePictureNodeItem.RefreshChildNode(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataAsync_003Ed__21>(ref val2, ref this);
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
				if (data.PreQuestNodes.Count == 0)
				{
					goto IL_00ec;
				}
				QuestTreeNodeData questTreeNodeData = data.PreQuestNodes[0];
				QuestTreeNode config;
				if (questTreeNodeData != null)
				{
					config = questTreeNodeData.Config;
					if (config.QuestType == 1)
					{
						goto IL_00ec;
					}
				}
				int num2 = 0;
				goto IL_0109;
				IL_00ec:
				config = data.Config;
				num2 = ((config.QuestType != 1) ? 1 : 0);
				goto IL_0109;
				IL_0109:
				bool flag = (byte)num2 != 0;
				UUIItem? item = questTreePictureNodeItem.GetItem(10);
				config = data.Config;
				item.SetUIActive(config.SortOrder < 0);
				UUIItem? item2 = questTreePictureNodeItem.GetItem(11);
				int uIActive;
				if (flag)
				{
					config = data.Config;
					uIActive = ((config.SortOrder > 0) ? 1 : 0);
				}
				else
				{
					uIActive = 0;
				}
				item2.SetUIActive((byte)uIActive != 0);
				UUIItem rootComponent = ((ULGUIBehaviour)questTreePictureNodeItem.GetUiSizeControlByOther(33)).GetRootComponent();
				config = data.Config;
				rootComponent.SetUIActive(config.QuestType == 1);
				UUIItem rootComponent2 = ((ULGUIBehaviour)questTreePictureNodeItem.GetUiSizeControlByOther(32)).GetRootComponent();
				config = data.Config;
				rootComponent2.SetUIActive(config.QuestType == 1);
				questTreePictureNodeItem.HasRefreshedData = true;
				questTreePictureNodeItem.PendingDataUpdates--;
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

	private const float EPS = 1f;

	private QuestTreeNodeData Data;

	private GenericLayout<QuestTreeNodeItemBase<List<QuestTreeNodeData>>, List<QuestTreeNodeData>> LayoutChildrenGroup;

	private GenericLayout<QuestTreeNodeItemBase<List<QuestTreeNodeData>>, List<QuestTreeNodeData>> LayoutChildrenGroupUp;

	private LevelSequencePlayer SeqPlayer;

	private IQuestTreeNodeItem? Child;

	private bool HasChildForCurrentData;

	public float OriginalTopHeight;

	public float OriginalBottomHeight;

	private float OriginalAdditionalHeight;

	private int TickId = -1;

	public override EQuestTreeNodeType Type => EQuestTreeNodeType.Picture;

	public override bool IsNodeTreeReady
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			if (base.IsNodeTreeReady)
			{
				QuestTreeNode config = Data.Config;
				if (config.QuestType != 1)
				{
					if (HasChildForCurrentData)
					{
						return Child.IsNodeTreeReady;
					}
					return true;
				}
				if (!GetItem(13).IsUIActiveSelf() || QuestTreeNodeItemBase<QuestTreeNodeData>.AreLayoutNodesReady(LayoutChildrenGroupUp))
				{
					if (GetItem(17).IsUIActiveSelf())
					{
						return QuestTreeNodeItemBase<QuestTreeNodeData>.AreLayoutNodesReady(LayoutChildrenGroup);
					}
					return true;
				}
				return false;
			}
			return false;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 37;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUISizeControlByOther));
		num2++;
		span[num2] = (32, typeof(UUISizeControlByOther));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUISizeControlByOther));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
		UUIVerticalLayout verticalLayout = GetVerticalLayout(18);
		UUIVerticalLayout verticalLayout2 = GetVerticalLayout(16);
		if (verticalLayout != null && verticalLayout2 != null)
		{
			LayoutChildrenGroup = new GenericLayout<QuestTreeNodeItemBase<List<QuestTreeNodeData>>, List<QuestTreeNodeData>>((UUILayoutBase)(object)verticalLayout, () => Loader.CreateLogicalNodeItem<List<QuestTreeNodeData>>(EQuestTreeNodeType.Container), null, isRefreshAsync: true);
			LayoutChildrenGroupUp = new GenericLayout<QuestTreeNodeItemBase<List<QuestTreeNodeData>>, List<QuestTreeNodeData>>((UUILayoutBase)(object)verticalLayout2, () => Loader.CreateLogicalNodeItem<List<QuestTreeNodeData>>(EQuestTreeNodeType.Container), null, isRefreshAsync: true);
			OriginalTopHeight = GetUiSizeControlByOther(32).GetAdditionalHeight();
			OriginalBottomHeight = GetUiSizeControlByOther(33).GetAdditionalHeight();
			GetItem(9).SetUIActive(false);
			OriginalAdditionalHeight = GetUiSizeControlByOther(34).GetAdditionalHeight();
			TickId = TickSystem.Instance.Add((Action<float>)OnTick, "QuestTreePictureNodeItem", (ETickingGroup)0, true, 0, true)?.Id ?? (-1);
			QuestTreeModel.Instance.ViewModelChapter.AddOnSelectedDataChange(OnSelectedDataChange);
			QuestTreeModel.Instance.ViewModelChapter.AddOnLocatingNode(OnLocateToNode);
			QuestTreeModel.Instance.ViewModelChapter.AddOnUpdateNode(OnUpdateNode);
			EventSystem.Instance.Add(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnDataUpdate));
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
		EventSystem.Instance.Remove(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnDataUpdate));
		QuestTreeModel.Instance.ViewModelChapter.RemoveOnUpdateNode(OnUpdateNode);
		QuestTreeModel.Instance.ViewModelChapter.RemoveOnLocatingNode(OnLocateToNode);
		QuestTreeModel.Instance.ViewModelChapter.RemoveOnSelectedDataChange(OnSelectedDataChange);
		QuestTreeModel.Instance.ViewModelChapter.RemoveHeightBalanceValue(Data.Id);
	}

	[AsyncStateMachine(typeof(_003CCreateSelf_003Ed__19))]
	public override UniTask CreateSelf(UUIItem parent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSelf_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSelf_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void UpdateData(QuestTreeNodeData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UpdateDataAsync(data);
	}

	[AsyncStateMachine(typeof(_003CUpdateDataAsync_003Ed__21))]
	public UniTask UpdateDataAsync(QuestTreeNodeData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateDataAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateDataAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(QuestTreeNodeData data, bool isSelected, int gridIndex)
	{
		UpdateData(data);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__23))]
	public override UniTask RefreshAsync(QuestTreeNodeData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override float GetAdditionalHeight()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		QuestTreeNodeData? nextQuestNode = Data.NextQuestNode;
		if (nextQuestNode != null)
		{
			QuestTreeNode config = nextQuestNode.Config;
			if (config.NodeType == 3 && Child != null)
			{
				return (Child as QuestTreeNodeItemBase<QuestTreeNodeData>).GetAdditionalHeight() + ((ULGUIBehaviour)GetExtendToggle(0)).GetRootComponent().GetHeight();
			}
		}
		return 0f;
	}

	protected override void LocateSelf(bool tween = true)
	{
		UUIItem rootComponent = ((ULGUIBehaviour)GetExtendToggle(0)).GetRootComponent();
		QuestTreeModel.Instance.ViewModelChapter.LocatingHelper?.LocateToNode(rootComponent, tween);
		SeqPlayer.PlayLevelSequenceByName("Jumpy");
	}

	public override UUIItem? GetGuideFocusUiItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	private void RefreshInfo(QuestTreeNodeData data)
	{
		SetTextureByPath(data.ImageSmall, GetTexture(1));
		EQuestTreeNodeState displayState = data.DisplayState;
		GetItem(2).SetUIActive(!data.IsTracking && displayState == EQuestTreeNodeState.Locked);
		GetItem(3).SetUIActive(false);
		GetItem(4).SetUIActive(!data.IsTracking && displayState == EQuestTreeNodeState.Available);
		GetItem(5).SetUIActive(data.IsTracking);
		GetItem(6).SetUIActive(displayState == EQuestTreeNodeState.InProgress);
		SetSpriteByPath(data.TypeIconPath, GetSprite(7), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), data.Name);
		float height = ((ULGUIBehaviour)GetExtendToggle(0)).GetRootComponent().GetHeight();
		QuestTreeModel.Instance.ViewModelChapter.RecordToggleHeight(height);
	}

	private void RefreshRecallInfo(QuestTreeNodeData data)
	{
		if (data.RecallId == 0 || data.State != EQuestTreeNodeState.Finished)
		{
			GetItem(36).SetUIActive(false);
			return;
		}
		bool uIActive = RecallQuestModel.Instance.IsRecallCanContinue(data.RecallId);
		GetItem(36).SetUIActive(uIActive);
	}

	[AsyncStateMachine(typeof(_003CRefreshChildNode_003Ed__29))]
	private UniTask RefreshChildNode(QuestTreeNodeData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshChildNode_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshChildNode_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAttachNextNodeParallel_003Ed__30))]
	private UniTask AttachNextNodeParallel(QuestTreeNodeData nextNode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAttachNextNodeParallel_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.nextNode = nextNode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAttachNextNodeParallel_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAttachNextNodeDown_003Ed__31))]
	private UniTask AttachNextNodeDown(QuestTreeNodeData nextNode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAttachNextNodeDown_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.nextNode = nextNode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAttachNextNodeDown_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FixSize()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		QuestTreeNode config = Data.Config;
		if (config.QuestType != 1 || !RootItem.IsUIActiveSelf())
		{
			return;
		}
		UUISizeControlByOther uiSizeControlByOther = GetUiSizeControlByOther(33);
		UUISizeControlByOther uiSizeControlByOther2 = GetUiSizeControlByOther(32);
		float num = ((ULGUIBehaviour)uiSizeControlByOther2).GetRootComponent().GetHeight() - uiSizeControlByOther2.GetAdditionalHeight();
		float num2 = ((ULGUIBehaviour)uiSizeControlByOther).GetRootComponent().GetHeight() - uiSizeControlByOther.GetAdditionalHeight();
		float num3 = num2 - num;
		QuestTreeModel.Instance.ViewModelChapter.RecordHeightBalanceValue(Data.Id, num, num2);
		if (!(Math.Abs(num3) <= 1f))
		{
			if (num3 > 0f)
			{
				uiSizeControlByOther2.SetAdditionalHeight(OriginalTopHeight + num + num3);
			}
			else
			{
				uiSizeControlByOther.SetAdditionalHeight(OriginalBottomHeight + num2 - num3);
			}
		}
	}

	private void HideAllChildArea()
	{
		GetItem(10).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		GetItem(12).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		((ULGUIBehaviour)GetVerticalLayout(16)).GetRootComponent().SetUIActive(false);
		GetItem(17).SetUIActive(false);
		((ULGUIBehaviour)GetVerticalLayout(18)).GetRootComponent().SetUIActive(false);
		GetItem(19).SetUIActive(false);
		GetItem(14).SetUIActive(false);
		GetItem(15).SetUIActive(false);
		GetItem(31).SetUIActive(false);
		GetItem(30).SetUIActive(false);
		GetItem(20).SetUIActive(false);
		GetItem(21).SetUIActive(false);
		GetItem(22).SetUIActive(false);
		GetItem(23).SetUIActive(false);
		GetItem(24).SetUIActive(false);
		GetItem(25).SetUIActive(false);
		GetItem(26).SetUIActive(false);
		GetItem(27).SetUIActive(false);
		GetItem(28).SetUIActive(false);
		GetItem(29).SetUIActive(false);
	}

	private void OnTick(float deltaTime)
	{
		FixSize();
		UUISizeControlByOther uiSizeControlByOther = GetUiSizeControlByOther(34);
		QuestTreeNodeItemBase<List<QuestTreeNodeData>> layoutItemByIndex = LayoutChildrenGroup.GetLayoutItemByIndex(LayoutChildrenGroup.GetDatas().Count - 1);
		if (layoutItemByIndex != null)
		{
			uiSizeControlByOther.SetAdditionalHeight(OriginalAdditionalHeight - layoutItemByIndex.GetAdditionalHeight());
		}
	}

	private void OnClick(EToggleState _)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		QuestTreeModel.Instance.ViewModelChapter.SelectData(Data);
		QuestTreeController.Instance.ReportClickNode(Data);
		if (Data.IsDummy)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("QuestTree_ToBeContinued");
			GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
		}
		else
		{
			QuestTreeController.Instance.OpenNodeDetailView(Data);
		}
	}

	private void OnSelectedDataChange(QuestTreeNodeData? data)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (data != Data)
		{
			GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
			return;
		}
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		LocateSelf();
	}

	private void OnDataUpdate(QuestTreeNodeData data)
	{
		if (data == Data)
		{
			RefreshInfo(data);
		}
	}

	private void OnLocateToNode(QuestTreeNodeData? data, bool tween)
	{
		if (data == Data)
		{
			LocateSelf(tween);
			UiNavigationNewController.Instance.SetNavigationFocusForView(RootItem, checkDirty: true);
		}
	}

	private void OnUpdateNode()
	{
		if (Data != null)
		{
			RefreshInfo(Data);
		}
	}
}
