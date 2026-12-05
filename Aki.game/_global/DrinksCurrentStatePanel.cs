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

public class DrinksCurrentStatePanel : UiPanelBase
{
	private static class EItem
	{
		public const int Item0 = 0;

		public const int Item1 = 1;

		public const int Item2 = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DrinksCurrentStatePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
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
			DrinksCurrentStatePanel drinksCurrentStatePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					drinksCurrentStatePanel.Item0 = new DrinksFlavorValueItem();
					list.Add(drinksCurrentStatePanel.Item0.CreateThenShowByActorAsync(((UActorComponent)drinksCurrentStatePanel.GetItem(0)).GetOwner()));
					drinksCurrentStatePanel.Item1 = new DrinksFlavorValueItem();
					list.Add(drinksCurrentStatePanel.Item1.CreateThenShowByActorAsync(((UActorComponent)drinksCurrentStatePanel.GetItem(1)).GetOwner()));
					drinksCurrentStatePanel.Item2 = new DrinksFlavorValueItem();
					list.Add(drinksCurrentStatePanel.Item2.CreateThenShowByActorAsync(((UActorComponent)drinksCurrentStatePanel.GetItem(2)).GetOwner()));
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
				drinksCurrentStatePanel.ItemList.Add(drinksCurrentStatePanel.Item0);
				drinksCurrentStatePanel.ItemList.Add(drinksCurrentStatePanel.Item1);
				drinksCurrentStatePanel.ItemList.Add(drinksCurrentStatePanel.Item2);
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

	protected List<DrinksFlavorValueItem> ItemList = new List<DrinksFlavorValueItem>();

	protected DrinksFlavorValueItem? Item0;

	protected DrinksFlavorValueItem? Item1;

	protected DrinksFlavorValueItem? Item2;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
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

	protected override void OnStart()
	{
		foreach (DrinksFlavorValueItem item in ItemList)
		{
			item.RefreshState(isActive: false, new string[1] { "0" }, needAlpha: false);
		}
	}

	public void RefreshItem(EDrinksFlavorType id, bool isActive, string value, string plus = "", bool needAlpha = false)
	{
		List<string> list = new List<string> { value };
		if (plus != "")
		{
			list.Add(plus);
		}
		ItemList[(int)id].RefreshState(isActive, list.ToArray(), needAlpha);
	}

	public void UpdateStep()
	{
		EDrinksPlayStep curStep = DrinksModel.Instance.GetCurStep();
		int[] currentFlavorValueOnStart = DrinksModel.Instance.GetCurrentFlavorValueOnStart();
		DrinksResultInfo currentPlayData = DrinksModel.Instance.GetCurrentPlayData();
		switch (curStep)
		{
		case EDrinksPlayStep.Drink1:
			OnDrinkSelected(currentPlayData.DrinkBase[0]);
			break;
		case EDrinksPlayStep.Drink2:
			OnDrinkSelected(currentPlayData.DrinkBase[1]);
			break;
		case EDrinksPlayStep.Batching:
		{
			HashSet<int> hashSet = new HashSet<int>();
			if (currentPlayData.Batching != null)
			{
				foreach (int item in currentPlayData.Batching)
				{
					hashSet.Add(item);
				}
			}
			OnBatchingSelected(hashSet);
			break;
		}
		default:
		{
			for (int i = 0; i < currentFlavorValueOnStart.Length; i++)
			{
				RefreshItem((EDrinksFlavorType)i, isActive: false, currentFlavorValueOnStart[i].ToString());
			}
			break;
		}
		}
	}

	public void RefreshOnEnterSeq()
	{
		int[] currentFlavorValueForce = DrinksModel.Instance.GetCurrentFlavorValueForce();
		for (int i = 0; i < currentFlavorValueForce.Length; i++)
		{
			RefreshItem((EDrinksFlavorType)i, isActive: false, currentFlavorValueForce[i].ToString());
		}
	}

	public void OnDrinkSelected(int id)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		int[] currentFlavorValue = DrinksModel.Instance.GetCurrentFlavorValue();
		if (id == 0)
		{
			for (int i = 0; i < 3; i++)
			{
				RefreshItem((EDrinksFlavorType)i, isActive: false, currentFlavorValue[i].ToString());
			}
			return;
		}
		Nullable drinkBase = DrinksConfig.Instance.GetDrinkBase(id);
		DrinksModel instance = DrinksModel.Instance;
		DrinksDrinkBase value = drinkBase.Value;
		Dictionary<int, int[]> drinksFlavorRange = instance.GetDrinksFlavorRange(value.DrinkId);
		for (int j = 0; j < 3; j++)
		{
			value = drinkBase.Value;
			if (value.Flavor().ContainsKey(j))
			{
				int[] array = drinksFlavorRange[j];
				string plus = $"{currentFlavorValue[j] + array[0]}~{currentFlavorValue[j] + array[1]}";
				int id2 = j;
				value = drinkBase.Value;
				RefreshItem((EDrinksFlavorType)id2, value.Flavor().ContainsKey(j), $"{currentFlavorValue[j]}", plus, needAlpha: true);
			}
			else
			{
				int id3 = j;
				value = drinkBase.Value;
				RefreshItem((EDrinksFlavorType)id3, value.Flavor().ContainsKey(j), $"{currentFlavorValue[j]}", "", needAlpha: true);
			}
		}
	}

	public void OnBatchingSelected(HashSet<int> set)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int[] currentFlavorValue = DrinksModel.Instance.GetCurrentFlavorValue();
		int[] array = new int[3];
		foreach (int item in set)
		{
			DrinksBatching value = DrinksConfig.Instance.GetBatching(item).Value;
			foreach (KeyValuePair<int, int> item2 in value.Flavor())
			{
				int key = item2.Key;
				int value2 = item2.Value;
				array[key] += value2;
			}
		}
		for (int i = 0; i < 3; i++)
		{
			RefreshItem((EDrinksFlavorType)i, array[i] != 0, currentFlavorValue[i].ToString(), (array[i] == 0) ? "" : (currentFlavorValue[i] + array[i]).ToString(), set.Count > 0);
		}
	}
}
