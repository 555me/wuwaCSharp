using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToPhoneMsgSetting : global::SkipTask
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenPhoneMsgSettingAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int itemId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_014d;
					}
					if (!UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
					{
						goto IL_008a;
					}
					val = UiManager.Instance.CloseViewAsync(EUiViewName.ItemTipsView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenPhoneMsgSettingAsync_003Ed__1>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_008a;
				IL_014d:
				val.GetResult();
				goto end_IL_0007;
				IL_008a:
				if (!UiManager.Instance.IsViewShow(EUiViewName.PhoneMsgSettingView))
				{
					if (UiManager.Instance.IsViewShow(EUiViewName.PayShopRootView))
					{
						if (UiManager.Instance.IsViewHide(EUiViewName.PhoneMsgSettingView))
						{
							if (UiManager.Instance.GetViewByName(EUiViewName.PhoneMsgSettingView) is PhoneMsgSettingView phoneMsgSettingView)
							{
								phoneMsgSettingView.JumpToTargetById(itemId);
							}
							val = UiManager.Instance.CloseViewAsync(EUiViewName.PayShopRootView).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenPhoneMsgSettingAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_014d;
						}
						UiManager.Instance.CloseAndOpenView(EUiViewName.PayShopRootView, EUiViewName.PhoneMsgSettingView, itemId);
					}
					else
					{
						UiManager.Instance.OpenView(EUiViewName.PhoneMsgSettingView, itemId);
					}
				}
				end_IL_0007:;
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

	protected override void OnRun(params object?[] data)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Finish();
		int itemId = Convert.ToInt32(data[0]);
		if (!FunctionModel.Instance.IsOpen(EFunctionType.PhoneMsg))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MessageSystemUnlockTip");
		}
		else
		{
			UniTaskExtensions.Forget(OpenPhoneMsgSettingAsync(itemId));
		}
	}

	[AsyncStateMachine(typeof(_003COpenPhoneMsgSettingAsync_003Ed__1))]
	private UniTask OpenPhoneMsgSettingAsync(int itemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenPhoneMsgSettingAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.itemId = itemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenPhoneMsgSettingAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
