using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack.View;

public class QuickHackSkillPanel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSkillItemsAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<UUIItem> items;

		public Func<bool> canRespondToPlayerInput;

		public QuickHackSkillPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuickHackSkillPanel quickHackSkillPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<UUIItem>.Enumerator enumerator = items.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							UUIItem current = enumerator.Current;
							QuickHackSkillItem quickHackSkillItem = new QuickHackSkillItem(canRespondToPlayerInput);
							quickHackSkillPanel.SkillItemList.Add(quickHackSkillItem);
							list.Add(quickHackSkillItem.CreateByActorAsync(((UActorComponent)current).GetOwner()));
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSkillItemsAsync_003Ed__3>(ref val2, ref this);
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

	private readonly List<QuickHackSkillItem> SkillItemList = new List<QuickHackSkillItem>();

	private QuickHackSkillItem? CurrentItem;

	private int CurrentIndex = -1;

	[AsyncStateMachine(typeof(_003CInitSkillItemsAsync_003Ed__3))]
	public UniTask InitSkillItemsAsync(List<UUIItem> items, Func<bool> canRespondToPlayerInput)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSkillItemsAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.items = items;
		obj.canRespondToPlayerInput = canRespondToPlayerInput;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSkillItemsAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public QuickHackSkillItem? GetItem(int index)
	{
		if (index >= SkillItemList.Count)
		{
			return null;
		}
		return SkillItemList[index];
	}

	public void RefreshByData(List<QuickHackSkillInstance> dataList)
	{
		int count = SkillItemList.Count;
		int count2 = dataList.Count;
		for (int i = 0; i < count; i++)
		{
			QuickHackSkillItem quickHackSkillItem = SkillItemList[i];
			if (i >= count2)
			{
				quickHackSkillItem.SetActive(visibility: false);
				continue;
			}
			QuickHackSkillInstance data = dataList[i];
			quickHackSkillItem.Refresh(data, i == CurrentIndex, i);
			quickHackSkillItem.SetActive(visibility: true);
		}
	}

	public void Select(int index)
	{
		if (index != CurrentIndex && index < SkillItemList.Count)
		{
			CurrentItem?.OnDeselected();
			CurrentIndex = index;
			(CurrentItem = SkillItemList[index]).OnSelected();
		}
	}
}
