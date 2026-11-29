using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeChapterGroupItem : GridProxyAbstract<List<QuestTreeChapterData>>
{
	private class EComponentDefine
	{
		public const int ItemSelf = 0;

		public const int ItemContainer1 = 1;

		public const int ItemContainer2 = 2;

		public const int ItemContainer3 = 3;

		public const int ItemContainer4 = 4;

		public const int ItemContainer5 = 5;

		public const int ItemAttachPoint1 = 6;

		public const int ItemAttachPoint2 = 7;

		public const int ItemAttachPoint3 = 8;

		public const int ItemAttachPoint4 = 9;

		public const int ItemAttachPoint5 = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeChapterGroupItem _003C_003E4__this;

		public List<QuestTreeChapterData> data;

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
			QuestTreeChapterGroupItem questTreeChapterGroupItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = questTreeChapterGroupItem.RefreshImp(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__8>(ref val2, ref this);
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
	private struct _003CRefreshImp_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<QuestTreeChapterData> data;

		public QuestTreeChapterGroupItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeChapterGroupItem questTreeChapterGroupItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				}
				if (data.Count != 0 && data.Count <= 5)
				{
					questTreeChapterGroupItem.DataList = data;
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 5; i++)
					{
						if (i < questTreeChapterGroupItem.DataList.Count)
						{
							QuestTreeChapterData questTreeChapterData = questTreeChapterGroupItem.DataList[i];
							QuestTreeChapterItem questTreeChapterItem = questTreeChapterGroupItem.ChapterItemList[i];
							list.Add(questTreeChapterItem.LoadOrRefresh(questTreeChapterData, questTreeChapterGroupItem.AttachPointList[i]));
							questTreeChapterGroupItem.ContainerList[i].SetUIActive(true);
						}
						else
						{
							questTreeChapterGroupItem.ContainerList[i].SetUIActive(false);
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshImp_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0115;
				}
				goto end_IL_000e;
				IL_0115:
				val.GetResult();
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

	private List<QuestTreeChapterData> DataList = new List<QuestTreeChapterData>();

	private List<UUIItem> AttachPointList = new List<UUIItem>();

	private List<UUIItem> ContainerList = new List<UUIItem>();

	private List<QuestTreeChapterItem> ChapterItemList = new List<QuestTreeChapterItem>();

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		AttachPointList.Add(GetItem(6));
		AttachPointList.Add(GetItem(7));
		AttachPointList.Add(GetItem(8));
		AttachPointList.Add(GetItem(9));
		AttachPointList.Add(GetItem(10));
		ContainerList.Add(GetItem(1));
		ContainerList.Add(GetItem(2));
		ContainerList.Add(GetItem(3));
		ContainerList.Add(GetItem(4));
		ContainerList.Add(GetItem(5));
		ChapterItemList = new List<QuestTreeChapterItem>();
		for (int i = 0; i < 5; i++)
		{
			ChapterItemList.Add(new QuestTreeChapterItem());
		}
	}

	public override void Refresh(List<QuestTreeChapterData> data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		RefreshImp(data);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__8))]
	public override UniTask RefreshAsync(List<QuestTreeChapterData> data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshImp_003Ed__9))]
	private UniTask RefreshImp(List<QuestTreeChapterData> data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshImp_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshImp_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem? GetChapterToggleUiItem(int chapterId)
	{
		foreach (QuestTreeChapterItem chapterItem in ChapterItemList)
		{
			if (chapterItem.GetChapterId() == chapterId)
			{
				return chapterItem.GetToggleUiItem();
			}
		}
		return null;
	}
}
