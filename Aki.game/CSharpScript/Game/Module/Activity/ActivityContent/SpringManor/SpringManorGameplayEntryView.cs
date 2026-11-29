using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorGameplayEntryView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorGameplayEntryView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorGameplayEntryView springManorGameplayEntryView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					FunctionItem functionItem = new FunctionItem(ESpringFunctionType.Card);
					springManorGameplayEntryView.FunctionItems.Add(functionItem);
					list.Add(functionItem.CreateThenShowByActorAsync(((UActorComponent)springManorGameplayEntryView.GetItem(0)).GetOwner()));
					FunctionItem functionItem2 = new FunctionItem(ESpringFunctionType.Drink);
					springManorGameplayEntryView.FunctionItems.Add(functionItem2);
					list.Add(functionItem2.CreateThenShowByActorAsync(((UActorComponent)springManorGameplayEntryView.GetItem(1)).GetOwner()));
					FunctionItem functionItem3 = new FunctionItem(ESpringFunctionType.Draw);
					springManorGameplayEntryView.FunctionItems.Add(functionItem3);
					list.Add(functionItem3.CreateThenShowByActorAsync(((UActorComponent)springManorGameplayEntryView.GetItem(2)).GetOwner()));
					FunctionItem functionItem4 = new FunctionItem(ESpringFunctionType.Publicity);
					springManorGameplayEntryView.FunctionItems.Add(functionItem4);
					list.Add(functionItem4.CreateThenShowByActorAsync(((UActorComponent)springManorGameplayEntryView.GetItem(3)).GetOwner()));
					springManorGameplayEntryView.Caption = new PopupCaptionItem();
					list.Add(springManorGameplayEntryView.Caption.CreateThenShowByActorAsync(((UActorComponent)springManorGameplayEntryView.GetItem(4)).GetOwner()));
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

	private const int TICK_INTERVAL = 500;

	private readonly List<FunctionItem> FunctionItems = new List<FunctionItem>();

	private PopupCaptionItem? Caption;

	private double Timer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickClose)) };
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

	protected override void OnBeforeShow()
	{
		PauseTimeDilation();
	}

	protected override void OnBeforeHide()
	{
		ResumeTimeDilation();
	}

	protected override void OnStart()
	{
		Caption?.SetCloseCallBack(OnClickClose);
	}

	protected void PauseTimeDilation()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("SpringManorGameplayEntryView");
	}

	protected void ResumeTimeDilation()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("SpringManorGameplayEntryView");
	}

	protected override void OnTick(float delta)
	{
		if (Timer > 0.0)
		{
			Timer -= delta;
			return;
		}
		Timer = 500.0;
		foreach (FunctionItem functionItem in FunctionItems)
		{
			functionItem.Refresh();
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
