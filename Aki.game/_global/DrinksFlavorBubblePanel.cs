using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DrinksFlavorBubblePanel : UiPanelBase
{
	private static class EItem
	{
		public const int Bubble1 = 0;

		public const int Bubble2 = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DrinksFlavorBubblePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksFlavorBubblePanel drinksFlavorBubblePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					drinksFlavorBubblePanel.Bubble1 = new DrinksFlavorBubble();
					drinksFlavorBubblePanel.BubbleList.Add(drinksFlavorBubblePanel.Bubble1);
					list.Add(drinksFlavorBubblePanel.Bubble1.CreateThenShowByActorAsync(((UActorComponent)drinksFlavorBubblePanel.GetItem(0)).GetOwner()));
					drinksFlavorBubblePanel.Bubble2 = new DrinksFlavorBubble();
					drinksFlavorBubblePanel.BubbleList.Add(drinksFlavorBubblePanel.Bubble2);
					list.Add(drinksFlavorBubblePanel.Bubble2.CreateThenShowByActorAsync(((UActorComponent)drinksFlavorBubblePanel.GetItem(1)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	protected DrinksFlavorBubble Bubble1;

	protected DrinksFlavorBubble Bubble2;

	protected List<DrinksFlavorBubble> BubbleList = new List<DrinksFlavorBubble>();

	protected Vector OriginPos = Vector.Create();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Vector originPos = OriginPos;
		FVector uIWorldPosition = RootItem.GetUIWorldPosition();
		originPos.FromUeVector(ref uIWorldPosition);
	}

	public void RefreshOnStart()
	{
		Bubble1.SetUiActive(visibility: false);
		Bubble2.SetUiActive(visibility: false);
	}

	public void Refresh()
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		EDrinksPlayStep curStep = DrinksModel.Instance.GetCurStep();
		DrinksResultInfo currentPlayData = DrinksModel.Instance.GetCurrentPlayData();
		int[] array = new int[3];
		if (curStep == EDrinksPlayStep.Batching)
		{
			if (currentPlayData.Batching == null)
			{
				return;
			}
			foreach (int item in currentPlayData.Batching)
			{
				DrinksBatching value = DrinksConfig.Instance.GetBatching(item).Value;
				foreach (KeyValuePair<int, int> item2 in value.Flavor())
				{
					array[item2.Key] += item2.Value;
				}
			}
		}
		else
		{
			int index = ((curStep != EDrinksPlayStep.Drink1) ? 1 : 0);
			DrinksDrinkBase value2 = DrinksConfig.Instance.GetDrinkBase(currentPlayData.DrinkBase[index]).Value;
			foreach (KeyValuePair<int, int> item3 in value2.Flavor())
			{
				array[item3.Key] = item3.Value;
			}
		}
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			if (array[i] > 0)
			{
				if (num < BubbleList.Count)
				{
					UpdateBubble(num, i, array[i]);
				}
				num++;
			}
		}
		for (int j = num; j < BubbleList.Count; j++)
		{
			BubbleList[j].SetUiActive(visibility: false);
		}
	}

	private void UpdateBubble(int index, int type, int value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		FVector uIWorldPosition = RootItem.GetUIWorldPosition();
		float val = uIWorldPosition.X + RootItem.GetWidth() / 2f * (float)((index >= 1) ? 1 : (-1));
		float num = uIWorldPosition.Z + RootItem.GetHeight() / 2f;
		float num2 = uIWorldPosition.Z - RootItem.GetHeight() / 2f;
		float randomFloatNumber = MathUtils.Instance.GetRandomFloatNumber(Math.Min(uIWorldPosition.X, val), Math.Max(uIWorldPosition.X, val));
		float randomFloatNumber2 = MathUtils.Instance.GetRandomFloatNumber(num, num2);
		BubbleList[index].SetUiActive(visibility: true);
		BubbleList[index].Refresh((EDrinksFlavorType)type, value, randomFloatNumber, randomFloatNumber2);
	}
}
