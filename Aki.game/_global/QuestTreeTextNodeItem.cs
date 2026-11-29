using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeTextNodeItem : QuestTreeNodeItemBase<QuestTreeNodeData>
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int ItemFinish = 1;

		public const int ItemAvailable = 2;

		public const int ItemTracking = 3;

		public const int ItemLock = 4;

		public const int ItemInProgress = 5;

		public const int SpriteTypeIcon = 6;

		public const int TextName = 7;

		public const int ItemNew = 8;

		public const int ItemLeftLineRoot = 9;

		public const int ItemLeftLineDown = 10;

		public const int ItemLeftLineUpLong = 11;

		public const int ItemLeftLineUpShort = 12;

		public const int ItemNextNodeAreaDownForSeries = 13;

		public const int ItemNextNodeParentDownForSeries = 14;

		public const int ItemNextNodeAreaDownForPicture = 15;

		public const int ItemNextNodeParentDownForPicture = 16;

		public const int ItemNextNodeAreaDownForText = 17;

		public const int ItemNextNodeParentDownForText = 18;

		public const int ItemNextNodeAreaParallelForPicture = 19;

		public const int ItemNextNodeParentParallelForPicture = 20;

		public const int ItemNextNodeAreaParallelForNonPicture = 21;

		public const int ItemNextNodeParentParallelForNonPicture = 22;

		public const int ItemRightLineInGroup = 23;

		public const int ItemRightLineUpLast = 24;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAttachNextNodeDown_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IQuestTreeNodeItem> _003C_003Et__builder;

		public QuestTreeNodeData nextNode;

		public QuestTreeTextNodeItem _003C_003E4__this;

		private Awaiter<IQuestTreeNodeItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeTextNodeItem questTreeTextNodeItem = _003C_003E4__this;
			IQuestTreeNodeItem result;
			try
			{
				Awaiter<IQuestTreeNodeItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010b;
				}
				if (nextNode.State != EQuestTreeNodeState.None)
				{
					UUIItem val2 = null;
					UUIItem val3 = null;
					QuestTreeNode config = nextNode.Config;
					if (config.NodeType == 1)
					{
						val3 = questTreeTextNodeItem.GetItem(15);
						val2 = questTreeTextNodeItem.GetItem(16);
					}
					else
					{
						config = nextNode.Config;
						if (config.NodeType == 2)
						{
							val3 = questTreeTextNodeItem.GetItem(17);
							val2 = questTreeTextNodeItem.GetItem(18);
						}
						else
						{
							val3 = questTreeTextNodeItem.GetItem(13);
							val2 = questTreeTextNodeItem.GetItem(14);
						}
					}
					val3.SetUIActive(true);
					val2.SetUIActive(true);
					val = questTreeTextNodeItem.Loader.LoadNodeItem(nextNode, val2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IQuestTreeNodeItem>, _003CAttachNextNodeDown_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_010b;
				}
				result = null;
				goto end_IL_000e;
				IL_010b:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CAttachNextNodeParallel_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IQuestTreeNodeItem> _003C_003Et__builder;

		public QuestTreeNodeData nextNode;

		public QuestTreeTextNodeItem _003C_003E4__this;

		private Awaiter<IQuestTreeNodeItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeTextNodeItem questTreeTextNodeItem = _003C_003E4__this;
			IQuestTreeNodeItem result;
			try
			{
				Awaiter<IQuestTreeNodeItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ec;
				}
				if (nextNode.State != EQuestTreeNodeState.None)
				{
					QuestTreeNode config = nextNode.Config;
					UUIItem val2 = ((config.NodeType == 1) ? questTreeTextNodeItem.GetItem(20) : questTreeTextNodeItem.GetItem(22));
					config = nextNode.Config;
					((config.NodeType == 1) ? questTreeTextNodeItem.GetItem(19) : questTreeTextNodeItem.GetItem(21)).SetUIActive(true);
					val2.SetUIActive(true);
					val = questTreeTextNodeItem.Loader.LoadNodeItem(nextNode, val2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IQuestTreeNodeItem>, _003CAttachNextNodeParallel_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00ec;
				}
				result = null;
				goto end_IL_000e;
				IL_00ec:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CCreateSelf_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeTextNodeItem _003C_003E4__this;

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
			QuestTreeTextNodeItem questTreeTextNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = questTreeTextNodeItem.CreateThenShowByResourceIdAsync("UiItem_TaskTreeBranchB", parent);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSelf_003Ed__12>(ref val2, ref this);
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
	private struct _003CRefreshChildren_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeTextNodeItem _003C_003E4__this;

		public QuestTreeNodeData data;

		private Awaiter<IQuestTreeNodeItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeTextNodeItem questTreeTextNodeItem = _003C_003E4__this;
			try
			{
				Awaiter<IQuestTreeNodeItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bd;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0159;
				}
				questTreeTextNodeItem.HasChildForCurrentData = false;
				if (data.State == EQuestTreeNodeState.Finished)
				{
					bool flag = data.IsInPredecessorUnion();
					if (flag && data.IsFirstNodeOfPredecessorUnion())
					{
						val = questTreeTextNodeItem.AttachNextNodeDown(data.NextQuestNode).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IQuestTreeNodeItem>, _003CRefreshChildren_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_00bd;
					}
					if (!flag && data.NextQuestNode != null)
					{
						val = questTreeTextNodeItem.AttachNextNodeParallel(data.NextQuestNode).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IQuestTreeNodeItem>, _003CRefreshChildren_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_0159;
					}
				}
				goto end_IL_000e;
				IL_0159:
				IQuestTreeNodeItem result = val.GetResult();
				questTreeTextNodeItem.Child = result;
				questTreeTextNodeItem.HasChildForCurrentData = questTreeTextNodeItem.Child != null;
				goto end_IL_000e;
				IL_00bd:
				result = val.GetResult();
				questTreeTextNodeItem.Child = result;
				questTreeTextNodeItem.HasChildForCurrentData = questTreeTextNodeItem.Child != null;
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
	private struct _003CUpdateDataAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeTextNodeItem _003C_003E4__this;

		public QuestTreeNodeData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeTextNodeItem questTreeTextNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					questTreeTextNodeItem.PendingDataUpdates++;
					questTreeTextNodeItem.HasRefreshedData = false;
					questTreeTextNodeItem.Data = data;
					questTreeTextNodeItem.RefreshInfo(data);
					questTreeTextNodeItem.RefreshLines(data);
					UniTask val = questTreeTextNodeItem.RefreshChildren(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataAsync_003Ed__14>(ref val2, ref this);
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
				questTreeTextNodeItem.HasRefreshedData = true;
				questTreeTextNodeItem.PendingDataUpdates--;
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

	private QuestTreeNodeData Data;

	private IQuestTreeNodeItem? Child;

	private bool HasChildForCurrentData;

	private LevelSequencePlayer SeqPlayer;

	public override EQuestTreeNodeType Type => EQuestTreeNodeType.Text;

	public override bool IsNodeTreeReady
	{
		get
		{
			if (base.IsNodeTreeReady)
			{
				if (HasChildForCurrentData)
				{
					return Child.IsNodeTreeReady;
				}
				return true;
			}
			return false;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 25;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
		GetItem(8).SetUIActive(false);
		QuestTreeModel.Instance.ViewModelChapter.AddOnSelectedDataChange(OnSelectedDataChange);
		QuestTreeModel.Instance.ViewModelChapter.AddOnLocatingNode(OnLocateToNode);
		QuestTreeModel.Instance.ViewModelChapter.AddOnUpdateNode(OnUpdateNode);
		EventSystem.Instance.Add(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnDataUpdate));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnDataUpdate));
		QuestTreeModel.Instance.ViewModelChapter.RemoveOnUpdateNode(OnUpdateNode);
		QuestTreeModel.Instance.ViewModelChapter.RemoveOnLocatingNode(OnLocateToNode);
		QuestTreeModel.Instance.ViewModelChapter.RemoveOnSelectedDataChange(OnSelectedDataChange);
	}

	[AsyncStateMachine(typeof(_003CCreateSelf_003Ed__12))]
	public override UniTask CreateSelf(UUIItem parent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSelf_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSelf_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void UpdateData(QuestTreeNodeData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UpdateDataAsync(data);
	}

	[AsyncStateMachine(typeof(_003CUpdateDataAsync_003Ed__14))]
	private UniTask UpdateDataAsync(QuestTreeNodeData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateDataAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateDataAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(QuestTreeNodeData data, bool isSelected, int gridIndex)
	{
		UpdateData(data);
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
		if (Data.IsTracking || Data.DisplayState == EQuestTreeNodeState.Available)
		{
			SeqPlayer.PlayLevelSequenceByName("Jumpy");
		}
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
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		EQuestTreeNodeState displayState = data.DisplayState;
		GetItem(4).SetUIActive(!data.IsTracking && displayState == EQuestTreeNodeState.Locked);
		GetItem(1).SetUIActive(!data.IsTracking && displayState == EQuestTreeNodeState.Finished);
		GetItem(2).SetUIActive(!data.IsTracking && displayState == EQuestTreeNodeState.Available);
		GetItem(3).SetUIActive(data.IsTracking);
		GetItem(5).SetUIActive(!data.IsTracking && displayState == EQuestTreeNodeState.InProgress);
		SetSpriteByPath(data.TypeIconPath, GetSprite(6), setSize: false);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(7);
		QuestTreeNode config = data.Config;
		instance.SetLocalTextNew(text, config.Name);
	}

	[AsyncStateMachine(typeof(_003CRefreshChildren_003Ed__20))]
	private UniTask RefreshChildren(QuestTreeNodeData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshChildren_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshChildren_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshLines(QuestTreeNodeData data)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		HideAllLines();
		int num;
		QuestTreeNode config;
		if (data.PreQuestNodes.Count != 0)
		{
			QuestTreeNodeData questTreeNodeData = data.PreQuestNodes[0];
			if (questTreeNodeData == null)
			{
				num = 0;
			}
			else
			{
				config = questTreeNodeData.Config;
				num = ((config.QuestType == 1) ? 1 : 0);
			}
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		GetItem(9).SetUIActive(true);
		UUIItem? item = GetItem(10);
		config = data.Config;
		item.SetUIActive(config.SortOrder < 0);
		UUIItem? item2 = GetItem(11);
		config = data.Config;
		item2.SetUIActive(((config.SortOrder > 0) & flag) && data.BelongedNode == null);
		GetItem(12).SetUIActive(data.BelongedNode != null);
		UUIItem? item3 = GetItem(24);
		int uIActive;
		if (data.IsInPredecessorUnion() && data.IsLastNodeOfPredecessorUnion())
		{
			QuestTreeNodeData? nextQuestNode = data.NextQuestNode;
			if (nextQuestNode == null || nextQuestNode.State != EQuestTreeNodeState.None)
			{
				uIActive = ((data.State == EQuestTreeNodeState.Finished) ? 1 : 0);
				goto IL_00e5;
			}
		}
		uIActive = 0;
		goto IL_00e5;
		IL_012d:
		UUIItem? item4;
		int uIActive2;
		item4.SetUIActive((byte)uIActive2 != 0);
		return;
		IL_00e5:
		item3.SetUIActive((byte)uIActive != 0);
		item4 = GetItem(23);
		if (data.IsInPredecessorUnion() && !data.IsFirstNodeOfPredecessorUnion() && !data.IsLastNodeOfPredecessorUnion())
		{
			QuestTreeNodeData? nextQuestNode2 = data.NextQuestNode;
			if (nextQuestNode2 == null || nextQuestNode2.State != EQuestTreeNodeState.None)
			{
				uIActive2 = ((data.State == EQuestTreeNodeState.Finished) ? 1 : 0);
				goto IL_012d;
			}
		}
		uIActive2 = 0;
		goto IL_012d;
	}

	[AsyncStateMachine(typeof(_003CAttachNextNodeParallel_003Ed__22))]
	private UniTask<IQuestTreeNodeItem?> AttachNextNodeParallel(QuestTreeNodeData nextNode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAttachNextNodeParallel_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IQuestTreeNodeItem>.Create();
		obj._003C_003E4__this = this;
		obj.nextNode = nextNode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAttachNextNodeParallel_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAttachNextNodeDown_003Ed__23))]
	private UniTask<IQuestTreeNodeItem?> AttachNextNodeDown(QuestTreeNodeData nextNode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAttachNextNodeDown_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IQuestTreeNodeItem>.Create();
		obj._003C_003E4__this = this;
		obj.nextNode = nextNode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAttachNextNodeDown_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideAllLines()
	{
		GetItem(10).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		GetItem(12).SetUIActive(false);
		GetItem(24).SetUIActive(false);
		GetItem(23).SetUIActive(false);
		GetItem(15).SetUIActive(false);
		GetItem(16).SetUIActive(false);
		GetItem(17).SetUIActive(false);
		GetItem(18).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		GetItem(14).SetUIActive(false);
		GetItem(19).SetUIActive(false);
		GetItem(20).SetUIActive(false);
		GetItem(21).SetUIActive(false);
		GetItem(22).SetUIActive(false);
	}

	private void OnClickToggle(EToggleState _)
	{
		QuestTreeModel.Instance.ViewModelChapter.SelectData(Data);
		QuestTreeController.Instance.ReportClickNode(Data);
		QuestTreeController.Instance.OpenNodeDetailView(Data);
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
		if (data == Data && Data.BelongedNode == null)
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
