using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.TuningStand;

public class TuningStandNodeTween
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCurveDamage_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TuningStandNodeTween _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TuningStandNodeTween tuningStandNodeTween = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ff;
					}
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("TuningTrail03"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurveDamage_003Ed__18>(ref val, ref this);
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
				tuningStandNodeTween.CurveZ = result;
				val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath(tuningStandNodeTween.CurveNameX), (EResourceLoadPriority)100).Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurveDamage_003Ed__18>(ref val, ref this);
					return;
				}
				goto IL_00ff;
				IL_00ff:
				result = val.GetResult();
				tuningStandNodeTween.CurveX = result;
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

	protected ULTweener? TweenerX;

	protected ULTweener? TweenerZ;

	protected FLTweenFloatSetterDynamic DelegateX;

	protected FLTweenFloatSetterDynamic DelegateZ;

	protected UCurveFloat? CurveX;

	protected UCurveFloat? CurveZ;

	protected LevelSequencePlayer? SequencePlayer;

	protected UUIItem NodeItem { get; }

	protected string CurveNameX { get; }

	public TuningStandNodeTween(UUIItem nodeItem, string curveNameX)
	{
		NodeItem = nodeItem;
		CurveNameX = curveNameX;
		DelegateX = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(TweenCallX));
		DelegateZ = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(TweenCallZ));
		SequencePlayer = new LevelSequencePlayer(NodeItem);
	}

	private void TweenCallX(float value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((USceneComponent)NodeItem).D_K2_GetComponentLocation();
		FVectorDouble val2 = Vector.Create((double)value, val.Y, val.Z).ToUeVector(false);
		((USceneComponent)NodeItem).D_K2_SetWorldLocation(val2, false, ref WorldGlobal.SweepHitResult, false);
	}

	private void TweenCallZ(float value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((USceneComponent)NodeItem).D_K2_GetComponentLocation();
		FVectorDouble val2 = Vector.Create(val.X, val.Y, (double)value).ToUeVector(false);
		((USceneComponent)NodeItem).D_K2_SetWorldLocation(val2, false, ref WorldGlobal.SweepHitResult, false);
	}

	private void OnTweenerEndX()
	{
		if (TweenerX != null)
		{
			TweenerX = null;
		}
		EventSystem.Instance.Emit(EEventName.TuningStandSuccessShowEnd);
	}

	private void OnTweenerEndZ()
	{
		if (TweenerZ != null)
		{
			TweenerZ = null;
		}
	}

	[AsyncStateMachine(typeof(_003CInitCurveDamage_003Ed__18))]
	public UniTask InitCurveDamage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurveDamage_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurveDamage_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayTween(FVectorDouble start, FVectorDouble end, bool needVisible = true)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		TweenerX = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, DelegateX, (float)start.X, (float)end.X, 1f, 0f, (LTweenEase)5);
		TweenerZ = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, DelegateZ, (float)start.Z, (float)end.Z, 1f, 0f, (LTweenEase)5);
		NodeItem.SetUIActive(needVisible);
		((USceneComponent)NodeItem).D_K2_SetWorldLocation(start, false, ref WorldGlobal.SweepHitResult, false);
		SequencePlayer.PlayLevelSequenceByName("Start");
		if (TweenerX != null)
		{
			TweenerX.SetEase((LTweenEase)28);
			TweenerX.SetCurveFloat(CurveX);
			TweenerX.OnCompleteCallBack.Bind((Action)OnTweenerEndX);
		}
		if (TweenerZ != null)
		{
			TweenerZ.SetEase((LTweenEase)28);
			TweenerZ.SetCurveFloat(CurveZ);
			TweenerZ.OnCompleteCallBack.Bind((Action)OnTweenerEndZ);
		}
	}

	public void Clear()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(TweenCallX));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(TweenCallZ));
		CurveX = null;
		CurveZ = null;
		if (TweenerX != null)
		{
			TweenerX = null;
		}
		if (TweenerZ != null)
		{
			TweenerZ = null;
		}
		SequencePlayer = null;
	}
}
