using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.PathLine.PathLine_Bullet;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BatchBulletPositionSpline : IBatchBulletPositionShape
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoad_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BatchBulletPositionSpline _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BatchBulletPositionSpline batchBulletPositionSpline = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					BatchBulletPositionSpline batchBulletPositionSpline2 = _003C_003E4__this;
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					ResourceSystem.Instance.LoadAsync<UClass>(batchBulletPositionSpline.SplineClassPath, (Action<UClass, string>)((UClass? asset, string _) =>
					{
						//IL_0083: Unknown result type (might be due to invalid IL or missing references)
						//IL_0089: Unknown result type (might be due to invalid IL or missing references)
						//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
						//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
						//IL_013c: Unknown result type (might be due to invalid IL or missing references)
						Transform val2 = Transform.Create();
						Vector val3 = BulletPool.CreateVector();
						if (batchBulletPositionSpline2.End != null)
						{
							batchBulletPositionSpline2.End.Subtraction(batchBulletPositionSpline2.Start, val3);
							MathUtils.Instance.LookRotationForwardFirst(val3, Vector.UpVectorProxy, (object)val2.GetRotation());
						}
						else
						{
							val2.SetRotation((IQuat)(object)batchBulletPositionSpline2.Rotator.Quaternion((Quat)null));
						}
						val2.SetLocation((IVector)(object)batchBulletPositionSpline2.Start);
						batchBulletPositionSpline2.Spline = ActorSystem.Instance.Get(asset.ClassStackOnlyPtr, val2.ToUeTransform(), (AActor)null, true) as BP_BasePathLineBullet_C;
						batchBulletPositionSpline2.SplineComp = batchBulletPositionSpline2.Spline.Spline;
						if (batchBulletPositionSpline2.End != null)
						{
							int num2 = batchBulletPositionSpline2.SplineComp.GetNumberOfSplinePoints() - 1;
							FVectorDouble val4 = batchBulletPositionSpline2.SplineComp.D_GetLocationAtSplinePoint(num2, (ESplineCoordinateSpace)0);
							double num3 = val4.SizeSquared();
							double num4 = Math.Sqrt(Vector.DistSquared(batchBulletPositionSpline2.Start, batchBulletPositionSpline2.End) / num3);
							val3.FromUeVector(Vector.OneVectorProxy);
							val3.MultiplyEqual(num4);
							((AActor)batchBulletPositionSpline2.Spline).D_SetActorScale3D(val3.ToUeVector(false));
						}
						BulletPool.RecycleVector(val3);
						batchBulletPositionSpline2.SplineComp.Duration = batchBulletPositionSpline2.Duration;
						tcs.TrySetResult();
					}), 100, "js_undefined");
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoad_003Ed__19>(ref val, ref this);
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

	private string? SplineClassPath;

	private BP_BasePathLineBullet_C? Spline;

	private USplineComponent? SplineComp;

	private Vector? Start;

	private Vector? End;

	private Rotator? Rotator;

	private float Duration;

	private float Delay;

	private float Intervals;

	private string? PathEffectOnEnd;

	private string? BulletIdOnEnd;

	private string? PathEffectOnBreak;

	private string? BulletIdOnBreak;

	private SkillBehaviorBatchBulletTask? Context;

	private bool DestroyOnEnd;

	private bool SummonChildBullet;

	public static BatchBulletPositionSpline Create(CharacterCustomValueComponent customValueComp, SBatchBulletPositionSpline config, SkillBehaviorBatchBulletTask taskContext)
	{
		BatchBulletPositionSpline batchBulletPositionSpline = new BatchBulletPositionSpline();
		batchBulletPositionSpline.FromUeConfig(customValueComp, config);
		batchBulletPositionSpline.Intervals = taskContext.GetInterval();
		batchBulletPositionSpline.Context = taskContext;
		return batchBulletPositionSpline;
	}

	private BatchBulletPositionSpline()
	{
	}

	private void FromUeConfig(CharacterCustomValueComponent customValueComp, SBatchBulletPositionSpline spline)
	{
		SplineClassPath = ((FSoftObjectPtr)spline.SplineClass).ToAssetPathName();
		Start = (customValueComp.GetBlackboard(spline.StartKey).TryGetVector(out Vector value) ? value : null);
		if (StringUtils.IsBlank(spline.EndKey.ToString()))
		{
			Rotator = (customValueComp.GetBlackboard(spline.RotatorKey).TryGetRotator(out Rotator value2) ? value2 : null);
		}
		else
		{
			End = (customValueComp.GetBlackboard(spline.EndKey).TryGetVector(out Vector value3) ? value3 : null);
		}
		Duration = (float)customValueComp.GetBlackboard(spline.DurationKey, TFormulaValue.FromFloat(0f));
		Delay = spline.Delay;
		PathEffectOnEnd = ((FSoftObjectPtr)spline.EffectOfEnd).ToAssetPathName();
		BulletIdOnEnd = spline.BulletIdOfEnd;
		DestroyOnEnd = spline.DestroyAllOnEnd;
		BulletIdOnBreak = spline.BulletIdOnBreak;
		PathEffectOnBreak = ((FSoftObjectPtr)spline.EffectOnBreak).ToAssetPathName();
		SummonChildBullet = spline.DestroySummonBullet;
	}

	[AsyncStateMachine(typeof(_003CLoad_003Ed__19))]
	public UniTask Load()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoad_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoad_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnBreak()
	{
		OnSplineFinish(PathEffectOnBreak, BulletIdOnBreak);
	}

	public void OnEnd()
	{
		OnSplineFinish(PathEffectOnEnd, BulletIdOnEnd);
	}

	private void OnSplineFinish(string? pathEffect, string? bulletId)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		bool flag = StringUtils.IsBlank(pathEffect);
		bool flag2 = StringUtils.IsBlank(bulletId);
		if (flag & flag2)
		{
			ActorSystem.Instance.Put("样条曲线批量子弹", (AActor)(object)Spline, (TClearFunction)null);
			Spline = null;
			SplineComp = null;
			return;
		}
		USplineComponent? splineComp = SplineComp;
		Nullable transform = ((splineComp != null) ? new Nullable(splineComp.D_GetTransformAtTime(Duration, (ESplineCoordinateSpace)1, true, true)) : ((Nullable)null));
		if (!flag)
		{
			int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, in transform, pathEffect, "样条批量子弹末尾特效", new EffectContext(Context?.GetOwner()?.EntityId));
			EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, id, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		}
		if (!flag2)
		{
			TsBaseCharacter? owner = Context.GetOwner();
			int skillId = Context.GetSkillId();
			Skill skill = Context.GetSkillComponent()?.GetSkill(skillId);
			BulletUtil.CreateBulletFromAN(preContextId: (skill == null || !skill.SkillBehaviorAnimNotifyMessageId.HasValue) ? skill?.CombatMessageId : skill?.SkillBehaviorAnimNotifyMessageId, owner: owner, bulletRowName: bulletId, initialTransform: transform, skillId: skillId, needSync: false);
		}
		ActorSystem.Instance.Put("样条曲线批量子弹", (AActor)(object)Spline, (TClearFunction)null);
		Spline = null;
		SplineComp = null;
	}

	public Transform? ToTransform(int index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		float num = Delay + Intervals * (float)index;
		return Transform.Create((ITransform)(object)SplineComp.D_GetTransformAtTime(num, (ESplineCoordinateSpace)1, true, true));
	}

	public Vector? ToTargetLocation(Transform? transform)
	{
		return null;
	}

	public float GetDelay()
	{
		return Delay;
	}

	public bool IsDestroyOnEnd()
	{
		return DestroyOnEnd;
	}

	public bool IsSummonChildBullet()
	{
		return SummonChildBullet;
	}
}
