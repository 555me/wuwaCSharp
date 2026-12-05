using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonFailView : UiViewBase
{
	private static class EChildCom
	{
		public const int TextTips = 0;

		public const int BtnLeave = 1;

		public const int BtnAgain = 2;

		public const int TextLeftTime = 3;

		public const int RoleTrainingLayout = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLeaveInstance_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonFailView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonFailView instanceDungeonFailView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					instanceDungeonFailView.ClearAutoLeaveTimer();
				}
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLeaveInstance_003Ed__13>(ref val, ref this);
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
				}
				finally
				{
					if (num < 0 && UiManager.Instance.IsViewShow(instanceDungeonFailView.ViewInfo.Name))
					{
						instanceDungeonFailView.CloseMe();
					}
				}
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

	private int InstanceId;

	private TimerHandle? AutoLeaveTimerId;

	private TrainingView? TrainingView;

	private Nullable InstanceConfig
	{
		get
		{
			if (InstanceId == 0)
			{
				return null;
			}
			return InstanceDungeonConfig.Instance.GetConfig(InstanceId);
		}
	}

	public InstanceDungeonFailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBtnLeave));
		num++;
		span2[num] = (2, new Action(OnClickBtnAgain));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		InstanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		if (UiManager.Instance.IsViewShow(EUiViewName.ReviveView))
		{
			UiManager.Instance.CloseView(EUiViewName.ReviveView);
		}
		InitView();
		InitAutoLeaveTimer();
		TrainingView = new TrainingView();
		TrainingView.Show((UUILayoutBase)(object)GetVerticalLayout(4));
		SetButtonUiActive(2, value: false);
	}

	protected override void OnBeforeDestroy()
	{
		TrainingView?.Clear();
		TrainingView = null;
		ClearAutoLeaveTimer();
	}

	private void InitView()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		InstanceDungeon value = InstanceConfig.Value;
		text.ShowTextNew(value.FailTips);
	}

	private void InitAutoLeaveTimer()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		InstanceDungeon value = InstanceConfig.Value;
		int leftSecondToAutoLeave = value.AutoLeaveTime;
		AutoLeaveTimerId = TimerSystem.GameplayTimeInstance.Loop((TTimerAction)((float _) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (leftSecondToAutoLeave <= 0)
			{
				LeaveInstance();
			}
			else
			{
				LguiUtil.Instance.SetLocalText(GetText(3), "InstanceDungeonLeftTimeToAutoLeave", new _003C_003Ez__ReadOnlySingleElementList<object>(leftSecondToAutoLeave--));
			}
		}), 1000f, leftSecondToAutoLeave + 1, 1f, (Stat)null, (string)null, true);
	}

	private void ClearAutoLeaveTimer()
	{
		if (AutoLeaveTimerId != null && TimerSystem.GameplayTimeInstance.Has(AutoLeaveTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(AutoLeaveTimerId);
		}
		AutoLeaveTimerId = null;
	}

	[AsyncStateMachine(typeof(_003CLeaveInstance_003Ed__13))]
	private UniTask LeaveInstance()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveInstance_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveInstance_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBtnLeave()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		LeaveInstance();
	}

	private void OnClickBtnAgain()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ClearAutoLeaveTimer();
		UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon(), (Action<bool>)((bool _) =>
		{
			if (UiManager.Instance.IsViewShow(ViewInfo.Name))
			{
				CloseMe();
			}
		}));
	}
}
