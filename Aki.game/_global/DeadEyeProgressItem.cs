using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DeadEyeProgressItem : UiPanelBase
{
	private class EViewComponent
	{
		public const int TipsNode = 0;

		public const int TipsText = 1;

		public const int ReduceSlider = 2;

		public const int EnergySlider = 3;

		public const int PanelReduceLength = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeProgressItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeProgressItem deadEyeProgressItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				}
				if (deadEyeProgressItem.RootSequencePlayer != null)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = deadEyeProgressItem.RootSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_008c;
				}
				goto end_IL_000e;
				IL_008c:
				val.GetResult();
				end_IL_000e:;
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

	private const float LERP_TIME = 1000f;

	private UUISliderComponent? EnergySlider;

	private UUISliderComponent? ReduceSlider;

	private LevelSequencePlayer? RootSequencePlayer;

	private float CurLerpTime = 1001f;

	private float ReduceSliderLerpStartValue;

	private bool StartSequenceFinished;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISliderComponent));
		num2++;
		span[num2] = (3, typeof(UUISliderComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RootSequencePlayer = new LevelSequencePlayer(RootItem);
		EnergySlider = GetSlider(3);
		ReduceSlider = GetSlider(2);
		SetRealProgressByEnergy(DeadEyeModeModel.Instance.CurrentEnergy);
		SetReduceProgressByEnergy(DeadEyeModeModel.Instance.CurrentEnergy);
		EnableReduceSlider(enable: false);
		EventSystem.Instance.Add(EEventName.DeadEyeModeTargetPointLocked, (Action)OnLockedTarget);
	}

	protected override void OnAfterShow()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (RootSequencePlayer != null)
		{
			CustomPromise<bool> stopPromise = new CustomPromise<bool>();
			UniTaskExtensions.ContinueWith(RootSequencePlayer.PlaySequenceAsync("Start", stopPromise), (Action)(() =>
			{
				StartSequenceFinished = true;
			}));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__11))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.DeadEyeModeTargetPointLocked, (Action)OnLockedTarget);
	}

	public void OnTick(float delta)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (StartSequenceFinished)
		{
			DeadEyeModeModel instance = DeadEyeModeModel.Instance;
			double num = (double)delta * TimeUtil.Instance.Millisecond;
			float num2 = (float)((double)instance.TimeConsumption * num);
			instance.CurrentEnergy = Math.Max(0f, instance.CurrentEnergy - num2);
			SetRealProgressByEnergy(instance.CurrentEnergy);
			if (CurLerpTime <= 1000f)
			{
				CurLerpTime += delta;
				float num3 = CurLerpTime / 1000f;
				float reduceProgress = MathCommon.Lerp(ReduceSliderLerpStartValue, EnergySlider.GetValue(), num3);
				SetReduceProgress(reduceProgress);
			}
			else if (ReduceSlider != null && ((ULGUIBehaviour)ReduceSlider).RootUIComp.Get().IsUIActiveSelf())
			{
				EnableReduceSlider(enable: false);
			}
		}
	}

	private void OnLockedTarget()
	{
		DeadEyeModeModel instance = DeadEyeModeModel.Instance;
		float currentEnergy = instance.CurrentEnergy;
		instance.CurrentEnergy -= DeadEyeModeModel.Instance.BulletConsumption;
		SetRealProgressByEnergy(instance.CurrentEnergy);
		CurLerpTime = ((currentEnergy == instance.CurrentEnergy) ? 1000 : 0);
		ReduceSliderLerpStartValue = ReduceSlider.GetValue();
		EnableReduceSlider(enable: true);
	}

	private void EnableReduceSlider(bool enable)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUISliderComponent? reduceSlider = ReduceSlider;
		if (reduceSlider != null)
		{
			((ULGUIBehaviour)reduceSlider).RootUIComp.Get().SetUIActive(enable);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(enable);
		}
	}

	private void SetRealProgressByEnergy(float energy)
	{
		SetRealProgress(energy / (float)DeadEyeModeModel.Instance.MaxEnergy);
	}

	private void SetReduceProgressByEnergy(float energy)
	{
		SetReduceProgress(energy / (float)DeadEyeModeModel.Instance.MaxEnergy);
	}

	private void SetRealProgress(float value)
	{
		SetSliderValue(EnergySlider, value);
	}

	private void SetReduceProgress(float value)
	{
		SetSliderValue(ReduceSlider, value);
	}

	private static void SetSliderValue(UUISliderComponent? slider, float value)
	{
		if (slider != null)
		{
			slider.SetValue(value, true);
		}
	}
}
