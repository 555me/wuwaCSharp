using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LordChallengeResultButton : UiPanelBase
{
	private class EButtonChildType
	{
		public const int ButtonText = 0;

		public const int DescriptionItem = 1;

		public const int DescriptionText = 2;

		public const int Button = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordChallengeResultButton _003C_003E4__this;

		public Action onClickCall;

		public AActor rootActor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordChallengeResultButton lordChallengeResultButton = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					lordChallengeResultButton.OnClickEvent = onClickCall;
					UniTask val = lordChallengeResultButton.CreateByActorAsync(rootActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__4>(ref val2, ref this);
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

	private Action? OnClickEvent;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickedButton)) };
	}

	protected override void OnBeforeShow()
	{
		GetText(0).SetText("", true);
		GetText(2).SetText("", true);
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__4))]
	public UniTask InitializeAsync(AActor rootActor, Action onClickCall)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.onClickCall = onClickCall;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedButton()
	{
		OnClickEvent?.Invoke();
	}

	public void SetFloatText(string text)
	{
		((UUIItem)GetText(2)).SetUIActive(true);
		GetText(2).SetText(text, true);
	}

	public void SetFloatText(string textId, params string[] args)
	{
		((UUIItem)GetText(2)).SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textId, args);
	}

	public void SetBtnText(string text)
	{
		GetText(0).SetText(text, true);
	}
}
