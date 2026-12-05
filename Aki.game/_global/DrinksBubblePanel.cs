using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DrinksBubblePanel : UiPanelBase
{
	private static class EItem
	{
		public const int Bubble1 = 0;

		public const int Bubble2 = 1;

		public const int Bubble3 = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DrinksBubblePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksBubblePanel drinksBubblePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					drinksBubblePanel.Bubble1 = new DrinksBubbleItem();
					list.Add(drinksBubblePanel.Bubble1.CreateThenShowByActorAsync(((UActorComponent)drinksBubblePanel.GetItem(0)).GetOwner()));
					drinksBubblePanel.Bubble2 = new DrinksBubbleItem();
					list.Add(drinksBubblePanel.Bubble2.CreateThenShowByActorAsync(((UActorComponent)drinksBubblePanel.GetItem(1)).GetOwner()));
					drinksBubblePanel.Bubble3 = new DrinksBubbleItem();
					list.Add(drinksBubblePanel.Bubble3.CreateThenShowByActorAsync(((UActorComponent)drinksBubblePanel.GetItem(2)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	protected DrinksBubbleItem Bubble1;

	protected DrinksBubbleItem Bubble2;

	protected DrinksBubbleItem Bubble3;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		Bubble1.SetUiActive(visibility: false);
		Bubble2.SetUiActive(visibility: false);
		Bubble3.SetUiActive(visibility: false);
	}

	public void UpdateState(bool isEnd)
	{
		EDrinksPlayStep curStep = DrinksModel.Instance.GetCurStep();
		DrinksResultInfo currentPlayData = DrinksModel.Instance.GetCurrentPlayData();
		switch (curStep)
		{
		case EDrinksPlayStep.Ornament:
			Bubble1.SetIsVisible(value: false);
			Bubble2.SetIsVisible(value: false);
			Bubble3.SetIsVisible(value: false);
			return;
		case EDrinksPlayStep.Drink1:
			Bubble2.SetIsVisible(value: false);
			Bubble3.SetIsVisible(value: false);
			Bubble1.SetIsVisible(currentPlayData.DrinkBase[0] != 0, isEnd);
			if (currentPlayData.DrinkBase[0] != 0)
			{
				Bubble1.Update(isBatching: false, currentPlayData.DrinkBase[0]);
			}
			return;
		case EDrinksPlayStep.Drink2:
			Bubble2.SetIsVisible(value: false);
			Bubble3.SetIsVisible(value: false);
			Bubble1.SetIsVisible(currentPlayData.DrinkBase[1] != 0, isEnd);
			if (currentPlayData.DrinkBase[1] != 0)
			{
				Bubble1.Update(isBatching: false, currentPlayData.DrinkBase[1]);
			}
			return;
		}
		IReadOnlyList<int> readOnlyList = currentPlayData.Batching ?? Array.Empty<int>();
		int count = readOnlyList.Count;
		Bubble2.SetIsVisible(count == 2, isEnd);
		Bubble3.SetIsVisible(count == 2, isEnd);
		Bubble1.SetIsVisible(count == 1, isEnd);
		switch (count)
		{
		case 1:
			Bubble1.Update(isBatching: true, readOnlyList[0]);
			break;
		case 2:
			Bubble2.Update(isBatching: true, readOnlyList[0]);
			Bubble3.Update(isBatching: true, readOnlyList[1]);
			break;
		}
	}

	public void HideBubble()
	{
		Bubble1.SetIsVisible(value: false);
		Bubble2.SetIsVisible(value: false);
		Bubble3.SetIsVisible(value: false);
	}
}
