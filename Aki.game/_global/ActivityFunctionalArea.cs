using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityFunctionalArea : UiPanelBase
{
	private class EComponents
	{
		public const int PanelCondition = 0;

		public const int ButtonFunction = 1;

		public const int PanelCircle = 2;

		public const int ButtonCircle = 3;

		public const int PanelTip = 4;

		public const int TxtTip = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCircleButtonAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFunctionalArea _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFunctionalArea activityFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activityFunctionalArea.GetItem(3);
					activityFunctionalArea.CircleButton = new ButtonSpriteItem();
					UniTask val = activityFunctionalArea.CircleButton.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCircleButtonAsync_003Ed__18>(ref val2, ref this);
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
	private struct _003CCreateFunctionButtonAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFunctionalArea _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFunctionalArea activityFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activityFunctionalArea.GetItem(1);
					activityFunctionalArea.FunctionButton = new ActivityButtonItem();
					UniTask val = activityFunctionalArea.FunctionButton.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateFunctionButtonAsync_003Ed__19>(ref val2, ref this);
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
	private struct _003CCreatePanelLockAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFunctionalArea _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFunctionalArea activityFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activityFunctionalArea.GetItem(0);
					activityFunctionalArea.PanelLock = new FunctionalPanelConditionLock();
					UniTask val = activityFunctionalArea.PanelLock.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePanelLockAsync_003Ed__17>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFunctionalArea _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFunctionalArea activityFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						activityFunctionalArea.CreatePanelLockAsync(),
						activityFunctionalArea.CreateCircleButtonAsync(),
						activityFunctionalArea.CreateFunctionButtonAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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

	protected readonly ActivityBaseData? Data;

	public ActivityButtonItem? FunctionButton { get; set; }

	public ButtonSpriteItem? CircleButton { get; set; }

	public FunctionalPanelConditionLock? PanelLock { get; set; }

	public ActivityFunctionalArea(ActivityBaseData? data)
	{
		Data = data;
	}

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
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreatePanelLockAsync_003Ed__17))]
	private UniTask CreatePanelLockAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePanelLockAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePanelLockAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCircleButtonAsync_003Ed__18))]
	private UniTask CreateCircleButtonAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCircleButtonAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCircleButtonAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateFunctionButtonAsync_003Ed__19))]
	private UniTask CreateFunctionButtonAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateFunctionButtonAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateFunctionButtonAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SetRewardRedDotVisible(bVisible: false);
	}

	public void SetLockTextByTextId(string textId, params string[] args)
	{
		PanelLock.SetTextByTextId(textId, args);
	}

	public void SetLockTextByText(string text)
	{
		PanelLock.SetTextByText(text);
	}

	public void SetLockSpriteVisible(bool bVisible)
	{
		PanelLock.SetSpriteVisible(bVisible);
	}

	public void SetPanelConditionVisible(bool bVisible)
	{
		GetItem(0).SetUIActive(bVisible);
	}

	public void SetRewardButtonVisible(bool state)
	{
		GetItem(2).SetUIActive(state);
	}

	public void SetRewardButtonFunction(Action buttonFunction)
	{
		CircleButton.SetFunction(buttonFunction);
	}

	public void SetRewardRedDotVisible(bool bVisible)
	{
		CircleButton.SetRedDotVisible(bVisible);
	}

	public void BindRewardRedDot(ERedDotName redDotName, int uId = 0)
	{
		CircleButton.BindRedDot(redDotName, uId);
	}

	public void UnbindRewardRedDot()
	{
		CircleButton.UnBindRedDot();
	}

	public void SetFunctionButtonVisible(bool bVisible)
	{
		FunctionButton?.SetUiActive(bVisible);
	}

	public void SetPanelTipByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(5), textId, args);
	}

	public void SetPanelTipByText(string text)
	{
		GetText(5).SetText(text, true);
	}

	public void SetPanelTipVisible(bool bVisible)
	{
		GetItem(4).SetUIActive(bVisible);
	}

	public void RefreshGeneralPerformance(IActivityFunctionAreaParams? @params = null)
	{
		if (Data == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "未传递活动数据,请传递数据再刷新", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool flag = Data.IsUnLock();
		bool flag2 = Data.CanPreOpen();
		bool flag3 = Data.HasPreOpenCondition();
		if (flag)
		{
			if (@params != null)
			{
				SetGeneralUnlockPerformance(@params);
			}
		}
		else if (!flag3)
		{
			FunctionButton.SetUiActive(visibility: false);
			SetPerformanceConditionLock(Data.ConditionGroupId, Data.Id);
		}
		else if (flag2)
		{
			SetPanelTipByTextId("ActivityPreOpenTip");
			SetPanelConditionVisible(bVisible: true);
			FunctionButton.SetLocalTextNew("ActivityPreOpen");
			FunctionButton.SetFunction(() =>
			{
				ActivityController.Instance.JumpAndLog(Data, () =>
				{
					if (@params?.BeforePreOpenCheck == null || @params.BeforePreOpenCheck())
					{
						OpenPreOpenRequestConfirmBox();
					}
				});
			});
			FunctionButton.SetUiActive(visibility: true);
			SetPanelConditionVisible(bVisible: false);
		}
		else
		{
			FunctionButton.SetUiActive(visibility: false);
			SetPerformanceConditionLock(Data.PreOpenConditionGroupId, Data.Id);
		}
	}

	public void SetGeneralUnlockPerformance(IActivityFunctionAreaParams @params)
	{
		SetPanelConditionVisible(bVisible: false);
		if (@params.UnlockBtnTextId != null)
		{
			if (@params.UnlockBtnTextArgs != null)
			{
				ActivityButtonItem? functionButton = FunctionButton;
				string unlockBtnTextId = @params.UnlockBtnTextId;
				object[] unlockBtnTextArgs = @params.UnlockBtnTextArgs;
				functionButton.SetLocalTextNew(unlockBtnTextId, unlockBtnTextArgs);
			}
			else
			{
				FunctionButton.SetLocalTextNew(@params.UnlockBtnTextId);
			}
		}
		if (@params.UnlockBtnFunction != null)
		{
			FunctionButton.SetFunction(@params.UnlockBtnFunction);
		}
		FunctionButton.SetUiActive(visibility: true);
	}

	public void SetPerformanceOpenTimeOver()
	{
		SetPanelConditionVisible(bVisible: true);
		SetLockTextByTextId("Activity_EndDesc01");
		PanelLock.SetButtonVisible(bVisible: false);
		SetRewardButtonVisible(state: false);
		FunctionButton.SetUiActive(visibility: false);
	}

	public void SetPerformanceConditionLock(int conditionGroupId, int activityId)
	{
		SetPanelConditionVisible(bVisible: true);
		PanelLock.SetButtonVisible(bVisible: true);
		string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(conditionGroupId);
		if (conditionGroupHintText != null)
		{
			SetLockTextByTextId(conditionGroupHintText);
		}
		PanelLock.ButtonCallBack = () =>
		{
			ActivityController.Instance.OpenActivityConditionView(activityId);
		};
	}

	public void OpenPreOpenRequestConfirmBox()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityPreOpen);
		Action value = () =>
		{
			Action<bool> callback = (bool success) =>
			{
				if (success)
				{
					EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Data.Id);
				}
			};
			ActivityController.Instance.RequestPreOpenActivity(Data, callback);
		};
		confirmBoxDataNew.FunctionMap[2] = value;
		Activity value2 = Data.LocalConfig.Value;
		string preOpenText = value2.PreOpenText;
		if (preOpenText != null)
		{
			confirmBoxDataNew.SetTextArgs(ConfigMultiTextLang.GetLocalTextNew(preOpenText, (string)null));
		}
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}
}
