using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SkillBehaviorBatchBulletTask
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SkillBehaviorBatchBulletTask _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkillBehaviorBatchBulletTask skillBehaviorBatchBulletTask = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask> { skillBehaviorBatchBulletTask.Shape.Load() };
					float num2 = skillBehaviorBatchBulletTask.Shape.GetDelay() * 1000f;
					if (num2 > 0f)
					{
						list.Add(TimerSystem.Instance.Wait(num2, (Stat)null));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartAsync_003Ed__19>(ref val2, ref this);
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
				skillBehaviorBatchBulletTask.Start();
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

	private string[]? Id;

	private float Interval;

	private int Number;

	private IBatchBulletPositionShape? Shape;

	private bool StartMoveAfterAllCreate;

	private int ContinueWithTagId;

	private BaseTagComponent? TagComponent;

	private BaseSkillComponent? SkillComponent;

	private TsBaseCharacter? Owner;

	private int SkillId;

	private bool StopOnSkillEnd;

	private int Counter;

	private List<int>? BulletEntityId;

	private TimerHandle? TimerHandle;

	public float GetInterval()
	{
		return Interval;
	}

	public BaseSkillComponent? GetSkillComponent()
	{
		return SkillComponent;
	}

	public TsBaseCharacter? GetOwner()
	{
		return Owner;
	}

	public int GetSkillId()
	{
		return SkillId;
	}

	public static SkillBehaviorBatchBulletTask Create(Entity owner, TSoftObjectPtr<UPrimaryDataAsset> configSoftPtr, int skillId)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		DAC_BatchCreateBullet_C dAC_BatchCreateBullet_C = ResourceSystem.Instance.Load<DAC_BatchCreateBullet_C>(((FSoftObjectPtr)configSoftPtr).ToAssetPathName(), "js_undefined");
		SSkillBehaviorBatchBullet sSkillBehaviorBatchBullet = dAC_BatchCreateBullet_C.Base;
		SkillBehaviorBatchBulletTask skillBehaviorBatchBulletTask = new SkillBehaviorBatchBulletTask();
		skillBehaviorBatchBulletTask.SkillId = skillId;
		skillBehaviorBatchBulletTask.Owner = owner.GetComponent<CharacterActorComponent>()?.Actor;
		if (GameplayTagUtils.IsValidTag((Nullable)sSkillBehaviorBatchBullet.ContinueWithTag))
		{
			skillBehaviorBatchBulletTask.TagComponent = owner.GetComponent<BaseTagComponent>();
		}
		skillBehaviorBatchBulletTask.SkillComponent = owner.GetComponent<BaseSkillComponent>();
		skillBehaviorBatchBulletTask.StopOnSkillEnd = sSkillBehaviorBatchBullet.StopOnSkillEnd;
		CharacterCustomValueComponent component = owner.GetComponent<CharacterCustomValueComponent>();
		skillBehaviorBatchBulletTask.ContinueWithTagId = GameplayTagExtensions.TagId(sSkillBehaviorBatchBullet.ContinueWithTag);
		skillBehaviorBatchBulletTask.Id = new string[sSkillBehaviorBatchBullet.Id.Num()];
		for (int i = 0; i < sSkillBehaviorBatchBullet.Id.Num(); i++)
		{
			skillBehaviorBatchBulletTask.Id[i] = sSkillBehaviorBatchBullet.Id.Get(i);
		}
		skillBehaviorBatchBulletTask.Interval = sSkillBehaviorBatchBullet.Interval;
		skillBehaviorBatchBulletTask.Number = sSkillBehaviorBatchBullet.Number;
		if (dAC_BatchCreateBullet_C.BeginPos == TEnumAsByte<EBatchBulletPosition>.op_Implicit(EBatchBulletPosition.DotMatrix))
		{
			DAC_BatchCreateBulletDotMatrix_C dAC_BatchCreateBulletDotMatrix_C = dAC_BatchCreateBullet_C as DAC_BatchCreateBulletDotMatrix_C;
			skillBehaviorBatchBulletTask.Shape = BatchBulletPositionDotMatrix.Create(component, dAC_BatchCreateBulletDotMatrix_C.Shape);
		}
		else if (dAC_BatchCreateBullet_C.BeginPos == TEnumAsByte<EBatchBulletPosition>.op_Implicit(EBatchBulletPosition.Circle))
		{
			DAC_BatchCreateBulletCircle_C dAC_BatchCreateBulletCircle_C = dAC_BatchCreateBullet_C as DAC_BatchCreateBulletCircle_C;
			skillBehaviorBatchBulletTask.Shape = BatchBulletPositionCircle.Create(component, dAC_BatchCreateBulletCircle_C.Shape);
			BatchBulletPositionCircle batchBulletPositionCircle = skillBehaviorBatchBulletTask.Shape as BatchBulletPositionCircle;
			if (Math.Abs(batchBulletPositionCircle.AngleInterval) < 1E-08)
			{
				batchBulletPositionCircle.AngleInterval = 360 / skillBehaviorBatchBulletTask.Number;
			}
		}
		else if (dAC_BatchCreateBullet_C.BeginPos == TEnumAsByte<EBatchBulletPosition>.op_Implicit(EBatchBulletPosition.Spline))
		{
			DAC_BatchCreateBulletSpline_C dAC_BatchCreateBulletSpline_C = dAC_BatchCreateBullet_C as DAC_BatchCreateBulletSpline_C;
			skillBehaviorBatchBulletTask.Shape = BatchBulletPositionSpline.Create(component, dAC_BatchCreateBulletSpline_C.Shape, skillBehaviorBatchBulletTask);
		}
		skillBehaviorBatchBulletTask.StartMoveAfterAllCreate = sSkillBehaviorBatchBullet.StartMoving == TEnumAsByte<EBatchBulletMoveStartMode>.op_Implicit(EBatchBulletMoveStartMode.所有生成才移动);
		return skillBehaviorBatchBulletTask;
	}

	[AsyncStateMachine(typeof(_003CStartAsync_003Ed__19))]
	public UniTask StartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Start()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		_ = BulletConstant.Instance.OpenCreateLog;
		if (Shape.GetDelay() > 0f && !IsCreateContinue())
		{
			Shape.OnBreak();
			return;
		}
		BulletEntityId = new List<int>();
		if (Interval > 0f)
		{
			Action();
			TimerHandle = TimerSystem.Instance.Loop((TTimerAction)Action, Interval * 1000f, Number - 1, 1f, (Stat)null, "[批量生成子弹]", true);
			return;
		}
		for (int i = 0; i < Number; i++)
		{
			if (TagComponent != null && !TagComponent.HasTag(ContinueWithTagId))
			{
				break;
			}
			if (SkillId != 0 && StopOnSkillEnd && (SkillComponent.CurrentSkill == null || SkillComponent.CurrentSkill.SkillId != SkillId))
			{
				break;
			}
			int num = CreateBullet(i);
			if (num != 0)
			{
				BulletEntityId.Add(num);
			}
		}
	}

	private void Action(float delta = 0f)
	{
		if (IsCreateContinue())
		{
			int num = CreateBullet(Counter);
			if (num != 0)
			{
				BulletEntityId.Add(num);
				if (StartMoveAfterAllCreate)
				{
					BulletController.Instance.SetBulletSpeedRatio(num, 0f);
					BulletController.Instance.SetBulletLiveRatio(num, 0f);
				}
			}
			else
			{
				Log.Instance.Error((ELogModule)72, (ELogAuthor)21, "批量生成子弹失败", default(ReadOnlySpan<(string, object)>));
			}
			Counter++;
			if (StartMoveAfterAllCreate && Counter >= Number)
			{
				for (int i = 0; i < Number; i++)
				{
					int id = BulletEntityId[i];
					BulletController.Instance.SetBulletSpeedRatio(id, 1f);
					BulletController.Instance.SetBulletLiveRatio(id, 1f);
				}
				Shape.OnEnd();
			}
			return;
		}
		TimerHandle? timerHandle = TimerHandle;
		if (timerHandle == null || !timerHandle.Remove())
		{
			Log.Instance.Error((ELogModule)72, (ELogAuthor)21, "停止批量生成子弹失败", default(ReadOnlySpan<(string, object)>));
		}
		Shape.OnBreak();
		if (Shape.IsDestroyOnEnd())
		{
			for (int j = 0; j < Number; j++)
			{
				BulletController.Instance.DestroyBullet(BulletEntityId[j], Shape.IsSummonChildBullet());
			}
		}
		else if (StartMoveAfterAllCreate)
		{
			for (int k = 0; k < Number; k++)
			{
				BulletController.Instance.SetBulletSpeedRatio(BulletEntityId[k], 1f);
			}
		}
	}

	private int CreateBullet(int index)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		string bulletRowName = Id[index % Id.Length];
		Transform val = Shape.ToTransform(index);
		if (val == null)
		{
			return 0;
		}
		Skill skill = SkillComponent?.GetSkill(SkillId);
		long? preContextId = ((skill == null || !skill.SkillBehaviorAnimNotifyMessageId.HasValue) ? skill?.CombatMessageId : skill?.SkillBehaviorAnimNotifyMessageId);
		Vector val2 = Shape.ToTargetLocation(val);
		return BulletUtil.CreateBulletFromAN(Owner, bulletRowName, val.ToUeTransform(), SkillId, needSync: false, preContextId, (val2 != null) ? new Nullable(val2.ToUeVector(false)) : ((Nullable)null));
	}

	private bool IsCreateContinue()
	{
		if (TagComponent != null && !TagComponent.HasTag(ContinueWithTagId))
		{
			return false;
		}
		if (StopOnSkillEnd && (SkillComponent.CurrentSkill == null || SkillComponent.CurrentSkill.SkillId != SkillId))
		{
			return false;
		}
		return true;
	}
}
