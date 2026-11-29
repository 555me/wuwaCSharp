using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleTaskItem : GridProxyAbstract<MotorTechTaskNode>
{
	private class EMotorTaskItemComponent
	{
		public const int TxtTitle = 0;

		public const int TxtProgress = 1;

		public const int DoingItem = 2;

		public const int DoneItem = 3;

		public const int BtnIcon = 4;

		public const int BtnJump = 5;

		public const int BtnGet = 6;

		public const int DoneMaskItem = 7;

		public const int TxtAddPointNum = 8;

		public const int TexIcon = 9;

		public const int TagRoot = 10;

		public const int ItemNavigation = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTaskItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTaskItem motorcycleTaskItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleTaskItem.TagItem = new MotorcycleTaskTagItem();
					UniTask val = motorcycleTaskItem.TagItem.CreateThenShowByResourceIdAsync("UiItem_MotorcycleTaskTag", motorcycleTaskItem.GetItem(10));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				motorcycleTaskItem.TagItem.SetUiActive(visibility: false);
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

	private int TreeType;

	private int JumpId;

	private TimerHandle? TimerHandle;

	private MotorcycleTaskTagItem? TagItem;

	private MotorTechTaskNode? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnBtnIconClick)),
			(6, new Action(OnBtnGetClick)),
			(5, new Action(OnBtnJumpClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTagCountDownTimer();
	}

	public override void Refresh(MotorTechTaskNode data, bool isSelected, int gridIndex)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		TreeType = data.TreeType;
		Nullable motorTaskConfig = MotorConfig.Instance.GetMotorTaskConfig(data.TaskId);
		Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(TreeType);
		if (motorTaskConfig.HasValue && motorTechTreeConfig.HasValue)
		{
			MotorTask value = motorTaskConfig.Value;
			JumpId = value.JumpId;
			int current = data.ProcessInfo.Current;
			int target = data.ProcessInfo.Target;
			ItemConfig instance = ItemConfig.Instance;
			MotorTechTree value2 = motorTechTreeConfig.Value;
			ItemInfo value3 = instance.GetConfig(value2.TpItemId).Value;
			string icon = value3.Icon;
			GetText(1).SetText(current + "/" + target, true);
			UUIText? text = GetText(8);
			value = motorTaskConfig.Value;
			text.SetText("+" + value.RewardTpCount, true);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(0);
			value = motorTaskConfig.Value;
			instance2.SetLocalTextNew(text2, value.Title);
			SetTextureByPath(icon, GetTexture(9));
			int waitRewardCount = data.RewardInfo.WaitRewardCount;
			int rewardedCount = data.RewardInfo.RewardedCount;
			int maxRewardCount = data.RewardInfo.MaxRewardCount;
			if (waitRewardCount > 0)
			{
				GetItem(2).SetUIActive(false);
				GetItem(3).SetUIActive(false);
				GetItem(7).SetUIActive(false);
				((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
				((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(true);
			}
			else if (maxRewardCount > 0 && rewardedCount >= maxRewardCount)
			{
				GetItem(2).SetUIActive(false);
				GetItem(3).SetUIActive(true);
				GetItem(7).SetUIActive(true);
				((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
				((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
			}
			else
			{
				value = motorTaskConfig.Value;
				bool flag = value.JumpId > 0;
				GetItem(2).SetUIActive(!flag);
				GetItem(3).SetUIActive(false);
				GetItem(7).SetUIActive(false);
				((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(flag);
				((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
			}
			bool flag2 = false;
			if (data.Type == EMotorTechTaskType.Loop)
			{
				flag2 = true;
			}
			else if (data.Type == EMotorTechTaskType.Limited)
			{
				double serverTime = TimeUtil.Instance.GetServerTime();
				flag2 = (double)data.EndTime > serverTime;
			}
			TagItem.SetUiActive(flag2);
			if (flag2)
			{
				TagItem.Refresh(data);
			}
			RefreshTagCountDown();
		}
	}

	private void RefreshTagCountDown()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		RemoveTagCountDownTimer();
		if (Data != null && Data.Type == EMotorTechTaskType.Limited)
		{
			TimerHandle = TimerSystem.Instance.Forever((TTimerAction)BeginTagCountDownTimer, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		}
	}

	private void BeginTagCountDownTimer(float delta)
	{
		long endTime = Data.EndTime;
		double serverTime = TimeUtil.Instance.GetServerTime();
		if ((double)endTime - serverTime <= 0.0)
		{
			TagItem.SetUiActive(visibility: false);
			RemoveTagCountDownTimer();
		}
		else
		{
			TagItem.SetUiActive(visibility: true);
			TagItem.Refresh(Data);
		}
	}

	private void RemoveTagCountDownTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void OnBtnIconClick()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		MotorTechTree value = MotorConfig.Instance.GetMotorTechTreeConfig(TreeType).Value;
		int tpItemId = value.TpItemId;
		ItemController.Instance.OpenItemTipsByItemId(tpItemId);
	}

	private void OnBtnGetClick()
	{
		int[] waitRewardTaskIds = MotorcycleDevelopModel.Instance.GetWaitRewardTaskIds(TreeType);
		MotorcycleDevelopController.Instance.RequestMotorTechTaskOneKeyReward(waitRewardTaskIds);
	}

	private void OnBtnJumpClick()
	{
		if (JumpId > 0)
		{
			SkipTaskManager.RunByConfigId(JumpId);
		}
	}

	public UUIItem GetBtnGet()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((ULGUIBehaviour)GetButton(6)).RootUIComp.Get();
	}

	public UUIItem GetNavigationItem()
	{
		return GetItem(11);
	}
}
