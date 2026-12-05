using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTalentTreeRowNodeListItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Node1 = 0;

		public const int Node2 = 1;

		public const int Node3 = 2;

		public const int Node4 = 3;

		public const int Node5 = 4;

		public const int Node6 = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseTalentTreeRowNodeListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseTalentTreeRowNodeListItem trapDefenseTalentTreeRowNodeListItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					for (int i = 0; i < 6; i++)
					{
						trapDefenseTalentTreeRowNodeListItem.NodeItemList.Add(new TrapDefenseTalentTreeNodeItem());
					}
					List<UniTask> list = new List<UniTask>();
					for (int j = 0; j < trapDefenseTalentTreeRowNodeListItem.NodeItemList.Count; j++)
					{
						list.Add(trapDefenseTalentTreeRowNodeListItem.NodeItemList[j].CreateThenShowByActorAsync(((UActorComponent)trapDefenseTalentTreeRowNodeListItem.GetItem(j)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	private readonly List<TrapDefenseTalentTreeNodeItem> NodeItemList = new List<TrapDefenseTalentTreeNodeItem>();

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public TrapDefenseTalentTreeNodeItem GetNodeItem(int index)
	{
		if (index < 0 || index >= NodeItemList.Count)
		{
			return null;
		}
		return NodeItemList[index];
	}

	public List<UUIItem> GetAllLines()
	{
		List<UUIItem> list = new List<UUIItem>();
		foreach (TrapDefenseTalentTreeNodeItem nodeItem in NodeItemList)
		{
			UUIItem[] allLines = nodeItem.GetAllLines();
			foreach (UUIItem item in allLines)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public (UUIItem, UUIItem)? GetLinesByIndexInLineId(int index)
	{
		if (index < 6)
		{
			return NodeItemList[index].GetUpLines();
		}
		if (index >= 12 && index < 18)
		{
			return NodeItemList[index - 12].GetDownLines();
		}
		if (index >= 6 && index < 12)
		{
			return NodeItemList[index - 6].GetMidLines();
		}
		return null;
	}
}
