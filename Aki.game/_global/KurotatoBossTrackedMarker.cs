using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class KurotatoBossTrackedMarker : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int DirectionArrow = 0;

		public const int TextureHpBar = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateByPoolResourceIdAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoBossTrackedMarker _003C_003E4__this;

		public string resourceId;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoBossTrackedMarker kurotatoBossTrackedMarker = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f8;
					}
					val2 = kurotatoBossTrackedMarker.CreatePoolActorAsync(resourceId, parentItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateByPoolResourceIdAsync_003Ed__39>(ref val, ref this);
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
				if (!kurotatoBossTrackedMarker.IsDestroyOrDestroying && !kurotatoBossTrackedMarker.WaitToDestroy)
				{
					val2 = kurotatoBossTrackedMarker.CreateByActorAsync(kurotatoBossTrackedMarker.MarkerActor.Actor, parentItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateByPoolResourceIdAsync_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_00f8;
				}
				goto end_IL_000e;
				IL_00f8:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePoolActorAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoBossTrackedMarker _003C_003E4__this;

		public string resourceId;

		public UUIItem parentItem;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoBossTrackedMarker kurotatoBossTrackedMarker = _003C_003E4__this;
			try
			{
				Awaiter<UiPoolActor> val;
				if (num != 0)
				{
					kurotatoBossTrackedMarker.ResourceId = resourceId;
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
					val = UiActorPool.Instance.GetAsync(resourcePath, parentItem).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003CCreatePoolActorAsync_003Ed__40>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UiPoolActor result = val.GetResult();
				kurotatoBossTrackedMarker.MarkerActor = result;
				if (parentItem != null)
				{
					kurotatoBossTrackedMarker.MarkerActor.UiItem.SetUIParent(parentItem, false);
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

	private const float MAX_A = 1176f;

	private const float MARGIN_A = 1008f;

	private const float MAX_B = 712.5f;

	private const float MARGIN_B = 495f;

	private const float RAD_2_DEG = 180f / (float)Math.PI;

	protected UUIItem? DirectionArrow;

	protected UUITexture TextureHpBar;

	protected UiPoolActor? MarkerActor;

	protected string? ResourceId;

	protected LevelSequencePlayer? AnimSequencePlayer;

	protected FVector2D ScreenPositionRef;

	protected int TrackedEntityId;

	protected KscEntityHandle? TrackedEntity;

	protected Vector2D ScreenPosition;

	protected Vector2D LastScreenPosition;

	protected readonly Vector2D PointTransport = new Vector2D(1.0, -1.0);

	protected bool InRange;

	protected Rotator TempRotator;

	protected float LimitA;

	protected float LimitB;

	protected bool TickEnabled;

	protected TMap<EKSC_AttrType, int>? AttrMap;

	protected int LastValidMaxHp = -1;

	protected float CurrentBarPercent = -1f;

	protected float SourceBarPercent;

	protected float TargetBarPercent;

	protected float HpBarLerpTime = -1f;

	protected float HpBarLerpDuration;

	protected int CurHp
	{
		get
		{
			TMap<EKSC_AttrType, int>? attrMap = AttrMap;
			int? num = ((attrMap != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrMap, (EKSC_AttrType)3) : ((int?)null));
			if (num.HasValue && num.GetValueOrDefault() > 0)
			{
				return num.Value;
			}
			return 0;
		}
	}

	protected int MaxHp
	{
		get
		{
			TMap<EKSC_AttrType, int>? attrMap = AttrMap;
			int? num = ((attrMap != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrMap, (EKSC_AttrType)2) : ((int?)null));
			if (num.HasValue && num.GetValueOrDefault() > 0)
			{
				LastValidMaxHp = num.Value;
				return num.Value;
			}
			return LastValidMaxHp;
		}
	}

	public KurotatoBossTrackedMarker(int entityId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		TrackedEntityId = entityId;
		PotatoSubModel potatoSubModel = KuroSimpleCombatController.Instance.GetSubModel(EKscGameplayType.Potato) as PotatoSubModel;
		TrackedEntity = potatoSubModel.KscEntities.GetValueOrDefault(entityId);
		ScreenPosition = Vector2D.Create();
		LastScreenPosition = Vector2D.Create();
		TempRotator = new Rotator();
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		LimitA = Math.Min(1176f, (((uiRootItem != null) ? uiRootItem.GetWidth() : 0f) - 1008f) / 2f);
		LimitB = Math.Min(712.5f, (((uiRootItem != null) ? uiRootItem.GetHeight() : 0f) - 495f) / 2f);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture))
		};
	}

	protected override void OnStart()
	{
		DirectionArrow = GetItem(0);
		TextureHpBar = GetTexture(1);
		HpBarLerpDuration = ConfigCommonParamById.GetIntConfig("KurotatoBossHpBarAttenuateSpeed").Value;
		AnimSequencePlayer = new LevelSequencePlayer(GetRootItem());
		AnimSequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				Recycle();
			}
		});
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		if (InRange)
		{
			SetUiActive(visibility: false);
			return;
		}
		LevelSequencePlayer? animSequencePlayer = AnimSequencePlayer;
		if (animSequencePlayer != null && animSequencePlayer.IsPlayingSequence("Close"))
		{
			AnimSequencePlayer.StopSequenceByKey("Close");
		}
		AnimSequencePlayer?.PlayOrReplaySequenceByName("Start");
	}

	protected override void OnBeforeShow()
	{
		TickEnabled = true;
	}

	protected override void OnBeforeHide()
	{
		TickEnabled = false;
	}

	[AsyncStateMachine(typeof(_003CCreateByPoolResourceIdAsync_003Ed__39))]
	public UniTask CreateByPoolResourceIdAsync(string resourceId, UUIItem? parentItem = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateByPoolResourceIdAsync_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateByPoolResourceIdAsync_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreatePoolActorAsync_003Ed__40))]
	private UniTask CreatePoolActorAsync(string resourceId, UUIItem? parentItem = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePoolActorAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePoolActorAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Recycle()
	{
		UiActorPool.Instance.RecycleAsync(MarkerActor, ResourceId);
	}

	public void DelayRecycle()
	{
		LevelSequencePlayer? animSequencePlayer = AnimSequencePlayer;
		if (animSequencePlayer != null && animSequencePlayer.IsPlayingSequence("Start"))
		{
			AnimSequencePlayer.StopSequenceByKey("Start");
		}
		else
		{
			LevelSequencePlayer? animSequencePlayer2 = AnimSequencePlayer;
			if (animSequencePlayer2 != null && animSequencePlayer2.IsPlayingSequence("Close"))
			{
				return;
			}
		}
		AnimSequencePlayer?.PlayOrReplaySequenceByName("Close");
	}

	public void OnTick(float deltaTime)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (TickEnabled && Global.CharacterController != null && TrackedEntity != null)
		{
			AKSC_Entity kscEntity = TrackedEntity.KscEntity;
			if (kscEntity != null)
			{
				UpdateTargetPosition(((AActor)kscEntity).K2_GetActorLocation());
				TickHpBar(deltaTime);
			}
		}
	}

	private void TickHpBar(float delta)
	{
		if (AttrMap == null)
		{
			KscEntityHandle? trackedEntity = TrackedEntity;
			object attrMap;
			if (trackedEntity == null)
			{
				attrMap = null;
			}
			else
			{
				AKSC_Entity? kscEntity = trackedEntity.KscEntity;
				if (kscEntity == null)
				{
					attrMap = null;
				}
				else
				{
					UKSC_SkillComp skillComp = kscEntity.GetSkillComp();
					if (skillComp == null)
					{
						attrMap = null;
					}
					else
					{
						UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
						attrMap = ((attrSet_ != null) ? attrSet_.Attrs_ : null);
					}
				}
			}
			AttrMap = (TMap<EKSC_AttrType, int>?)attrMap;
			if (AttrMap == null)
			{
				return;
			}
		}
		if (MaxHp <= 0)
		{
			return;
		}
		float num = MathUtils.Instance.Clamp((float)CurHp / (float)MaxHp, 0f, 1f);
		if (CurrentBarPercent < 0f)
		{
			ApplyBarPercent(num);
			return;
		}
		if (num >= CurrentBarPercent)
		{
			if (num != CurrentBarPercent)
			{
				ApplyBarPercent(num);
			}
			HpBarLerpTime = -1f;
			return;
		}
		if (HpBarLerpTime < 0f || num != TargetBarPercent)
		{
			SourceBarPercent = CurrentBarPercent;
			TargetBarPercent = num;
			HpBarLerpTime = 0f;
		}
		HpBarLerpTime += delta;
		if (HpBarLerpTime >= HpBarLerpDuration)
		{
			ApplyBarPercent(TargetBarPercent);
			HpBarLerpTime = -1f;
		}
		else
		{
			float num2 = HpBarLerpTime / HpBarLerpDuration;
			ApplyBarPercent(MathUtils.Instance.Lerp(SourceBarPercent, TargetBarPercent, num2));
		}
	}

	private void ApplyBarPercent(float percent)
	{
		CurrentBarPercent = percent;
		TextureHpBar.SetFillAmount(percent);
	}

	public void UpdateTargetPosition(FVector targetPosition)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		FVectorDouble val = FVectorDouble.op_Implicit(ref targetPosition);
		bool flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ScreenPositionRef, false);
		if (!flag)
		{
			Nullable cameraTransform = CameraModel.Instance.MainModel.CameraTransform;
			FTransformDouble value = cameraTransform.Value;
			val = FVectorDouble.op_Implicit(ref targetPosition);
			FVectorDouble val2 = value.InverseTransformPositionNoScale(ref val);
			val2.X = 0.0 - val2.X;
			value = cameraTransform.Value;
			FVectorDouble val3 = value.TransformPositionNoScale(ref val2);
			UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val3, ref ScreenPositionRef, false);
		}
		ScreenPosition.Set((double)ScreenPositionRef.X, (double)ScreenPositionRef.Y);
		if (!LastScreenPosition.Equals(ScreenPosition, 1.0))
		{
			LastScreenPosition.DeepCopy(ScreenPosition);
			BattleUiModel instance = BattleUiModel.Instance;
			ScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset).MultiplyEqual(PointTransport);
			InRange = ClampToEllipse(ScreenPosition, flag);
			RootItem.SetAnchorOffset(ScreenPosition.ToUeVector2D(false));
			if (!InRange)
			{
				TempRotator.Reset();
				TempRotator.Yaw = (float)(Math.Atan2(ScreenPosition.Y, ScreenPosition.X) * 57.2957763671875 - 90.0);
				UUIItem? directionArrow = DirectionArrow;
				FRotator val4 = TempRotator.ToUeRotator();
				directionArrow.SetUIRelativeRotation(ref val4);
				SetUiActive(visibility: true);
			}
			else
			{
				SetUiActive(visibility: false);
			}
		}
	}

	protected bool ClampToEllipse(Vector2D vector, bool inFront)
	{
		double x = vector.X;
		double y = vector.Y;
		float limitA = LimitA;
		float limitB = LimitB;
		if (inFront && x * x / (double)(limitA * limitA) + y * y / (double)(limitB * limitB) <= 1.0)
		{
			return true;
		}
		double num = (double)(limitA * limitB) / Math.Sqrt((double)(limitB * limitB) * x * x + (double)(limitA * limitA) * y * y);
		vector.MultiplyEqual(num);
		return false;
	}
}
