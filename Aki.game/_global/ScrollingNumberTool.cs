using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ScrollingNumberTool
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCurve_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ScrollingNumberTool _003C_003E4__this;

		public string curveResId;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ScrollingNumberTool scrollingNumberTool = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = scrollingNumberTool.LoadCurveFloat(curveResId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurve_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				scrollingNumberTool.UiCurveNumber = result;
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
	private struct _003CLoadCurveFloat_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		public string resId;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath(resId), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurveFloat_003Ed__14>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private UCurveFloat? UiCurveNumber;

	private TimerHandle? ScrollingPlayerTimer;

	private Action<float>? OnUpdateCallback;

	private Action? OnCompleteCallback;

	private float StartValue;

	private float EndValue;

	private float CurrentValue;

	private float Duration;

	private float ElapsedTime;

	private bool IsScrolling;

	[AsyncStateMachine(typeof(_003CInitCurve_003Ed__10))]
	public UniTask InitCurve(string curveResId = "UiCurve_ScrollingTime")
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurve_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.curveResId = curveResId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurve_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Init(float startValue, float endValue, Action<float> onUpdateCallback, int duration = 1000, Action? onCompleteCallback = null)
	{
		RemoveTimer();
		OnUpdateCallback = onUpdateCallback;
		OnCompleteCallback = onCompleteCallback;
		StartValue = startValue;
		EndValue = endValue;
		Duration = duration;
		CurrentValue = startValue;
		UpdateDisplay();
	}

	public void StartScrolling()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		IsScrolling = true;
		ElapsedTime = 0f;
		StartValue = CurrentValue;
		RemoveTimer();
		ScrollingPlayerTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)Update, 20f, 1f, (Stat)null, (string)null, true);
	}

	public void Clear()
	{
		UiCurveNumber = null;
		OnUpdateCallback = null;
		OnCompleteCallback = null;
		RemoveTimer();
	}

	[AsyncStateMachine(typeof(_003CLoadCurveFloat_003Ed__14))]
	private UniTask<UCurveFloat> LoadCurveFloat(string resId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveFloat_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj.resId = resId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveFloat_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RemoveTimer()
	{
		if (ScrollingPlayerTimer != null && TimerSystem.GameplayTimeInstance.Has(ScrollingPlayerTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(ScrollingPlayerTimer);
		}
		ScrollingPlayerTimer = null;
	}

	private void Update(float deltaTime)
	{
		if (IsScrolling)
		{
			ElapsedTime += deltaTime;
			float num = Math.Min(ElapsedTime / Duration, 1f);
			float num2 = ((UiCurveNumber == null) ? EaseOutQuad(num) : UiCurveNumber.GetFloatValue(num));
			CurrentValue = StartValue + (EndValue - StartValue) * num2;
			UpdateDisplay();
			if (num >= 1f)
			{
				RemoveTimer();
				IsScrolling = false;
				CurrentValue = EndValue;
				UpdateDisplay();
				Action? onCompleteCallback = OnCompleteCallback;
				OnCompleteCallback = null;
				onCompleteCallback?.Invoke();
			}
		}
	}

	private void UpdateDisplay()
	{
		OnUpdateCallback?.Invoke(CurrentValue);
	}

	private float EaseOutQuad(float t)
	{
		return t * (2f - t);
	}

	public void SetTargetNumber(int targetNumber, int? duration = null)
	{
		EndValue = targetNumber;
		if (duration.HasValue)
		{
			Duration = duration.Value;
		}
		StartScrolling();
	}

	public float GetCurrentValue()
	{
		return CurrentValue;
	}
}
