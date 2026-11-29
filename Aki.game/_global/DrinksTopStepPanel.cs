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

public class DrinksTopStepPanel : UiPanelBase
{
	private static class EDefine
	{
		public const int Title = 0;

		public const int TogStep1 = 1;

		public const int TogStep2 = 2;

		public const int TogStep3 = 3;

		public const int TogStep4 = 4;

		public const int TogStep5 = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DrinksTopStepPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksTopStepPanel drinksTopStepPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					drinksTopStepPanel.StepItem1 = new DrinksTopStepItem(0);
					drinksTopStepPanel.StepItemList.Add(drinksTopStepPanel.StepItem1);
					list.Add(drinksTopStepPanel.StepItem1.CreateThenShowByActorAsync(((UActorComponent)drinksTopStepPanel.GetItem(1)).GetOwner()));
					drinksTopStepPanel.StepItem2 = new DrinksTopStepItem(1);
					drinksTopStepPanel.StepItemList.Add(drinksTopStepPanel.StepItem2);
					list.Add(drinksTopStepPanel.StepItem2.CreateThenShowByActorAsync(((UActorComponent)drinksTopStepPanel.GetItem(2)).GetOwner()));
					drinksTopStepPanel.StepItem3 = new DrinksTopStepItem(2);
					drinksTopStepPanel.StepItemList.Add(drinksTopStepPanel.StepItem3);
					list.Add(drinksTopStepPanel.StepItem3.CreateThenShowByActorAsync(((UActorComponent)drinksTopStepPanel.GetItem(3)).GetOwner()));
					drinksTopStepPanel.StepItem4 = new DrinksTopStepItem(3);
					drinksTopStepPanel.StepItemList.Add(drinksTopStepPanel.StepItem4);
					list.Add(drinksTopStepPanel.StepItem4.CreateThenShowByActorAsync(((UActorComponent)drinksTopStepPanel.GetItem(4)).GetOwner()));
					drinksTopStepPanel.StepItem5 = new DrinksTopStepItem(4);
					drinksTopStepPanel.StepItemList.Add(drinksTopStepPanel.StepItem5);
					list.Add(drinksTopStepPanel.StepItem5.CreateThenShowByActorAsync(((UActorComponent)drinksTopStepPanel.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	protected int CurStep;

	protected List<DrinksTopStepItem> StepItemList = new List<DrinksTopStepItem>();

	protected DrinksTopStepItem? StepItem1;

	protected DrinksTopStepItem? StepItem2;

	protected DrinksTopStepItem? StepItem3;

	protected DrinksTopStepItem? StepItem4;

	protected DrinksTopStepItem? StepItem5;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateStep()
	{
		EDrinksPlayStep curStep = DrinksModel.Instance.GetCurStep();
		RefreshTitle(curStep);
		foreach (DrinksTopStepItem stepItem in StepItemList)
		{
			stepItem.UpdateCurState(curStep);
		}
	}

	public void UpdateStepItem()
	{
		foreach (DrinksTopStepItem stepItem in StepItemList)
		{
			stepItem.UpdateStepItem();
		}
	}

	protected void RefreshTitle(EDrinksPlayStep step)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable stepConfig = DrinksConfig.Instance.GetStepConfig(step);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		DrinksStepConfig value = stepConfig.Value;
		instance.SetLocalTextNew(text, value.StepTitle);
	}
}
