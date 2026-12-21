using System;
using System.Collections.Generic;
using CSharpScript.Game;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class UeSkeletalTickManageComponent : EntityComponent
{
	public const float MAX_TIME_DELAY_ANIM = 2f;

	public const float MAX_COLLECT_PERIOD_DELAY_ANIM = 0.125f;

	private static readonly FName TrailChainAfterMovementTag = new FName("KuroTrailChainAfterMovement");

	private const string PaperClusterMeshPath = "/Game/Aki/Character/Monster/Ordinary/MRO1MeiTiFeiPuMd00001/Model/SK_PaperClusterMain.SK_PaperClusterMain";

	private bool EnableFirstFrame;

	private int SkillStartCatchUpFrame = -1;

	private BaseActorComponent? ActorComp;

	private BaseUnifiedStateComponent? UnifiedStateComp;

	private int LastTickFrame = -1;

	private bool IsTakeOver;

	private ESkeletalMeshTickMode TickModeInternal;

	private Stat? ProxyTickStat;

	public USkeletalMeshComponent? MainSkelComp;

	private UAnimInstance? MainAnimInstance;

	private readonly Dictionary<USkeletalMeshComponent, (bool UpdateRateOptimizations, EVisibilityBasedAnimTickOption VisibilityTickOption)> AfterMovementSettings = new Dictionary<USkeletalMeshComponent, (bool, EVisibilityBasedAnimTickOption)>();

	protected readonly HashSet<EForceDisableAnimDelayReason> ForceDisableAnimDelaySet = new HashSet<EForceDisableAnimDelayReason>();

	protected ESkeletalMeshTickType TickType;

	public readonly List<USkeletalMeshComponent> SkeletalComps = new List<USkeletalMeshComponent>();

	private readonly List<USkeletalMeshComponent> FollowSkeletalComps = new List<USkeletalMeshComponent>();

	private readonly List<USkeletalMeshComponent> TickedComps = new List<USkeletalMeshComponent>();

	private readonly HashSet<USkeletalMeshComponent> DisabledSet = new HashSet<USkeletalMeshComponent>();

	private static readonly FName MainMeshName = new FName("CharacterMesh0");

	public ESkeletalMeshTickMode TickMode
	{
		get
		{
			return TickModeInternal;
		}
		protected set
		{
			if (TickModeInternal == value)
			{
				return;
			}
			ESkeletalMeshTickMode tickModeInternal = TickModeInternal;
			if (tickModeInternal == ESkeletalMeshTickMode.TsAfterMovement)
			{
				RestoreAfterMovementSettings();
			}
			TickModeInternal = value;
			switch (value)
			{
			case ESkeletalMeshTickMode.TsProxy:
			case ESkeletalMeshTickMode.TsProxyEvaluateOnTick:
				if (tickModeInternal == ESkeletalMeshTickMode.TsProxyMainMeshNotParallel)
				{
					if (SkeletalComps.Count > 0)
					{
						TickSystem.Instance.SetSkeletalMeshProxyTickFunction((ETickingGroup)0, SkeletalComps[0], 0);
					}
					break;
				}
				foreach (USkeletalMeshComponent skeletalComp in SkeletalComps)
				{
					TickSystem.Instance.SetSkeletalMeshProxyTickFunction((ETickingGroup)0, skeletalComp, 0);
				}
				foreach (USkeletalMeshComponent followSkeletalComp in FollowSkeletalComps)
				{
					TickSystem.Instance.SetSkeletalMeshProxyTickFunction((ETickingGroup)4, followSkeletalComp, 0);
				}
				break;
			case ESkeletalMeshTickMode.TsProxyMainMeshNotParallel:
			{
				if (tickModeInternal == ESkeletalMeshTickMode.TsProxy || tickModeInternal == ESkeletalMeshTickMode.TsProxyEvaluateOnTick)
				{
					if (SkeletalComps.Count > 0)
					{
						TickSystem.Instance.CleanSkeletalMeshProxyTickFunction(SkeletalComps[0]);
					}
					break;
				}
				int num = 0;
				foreach (USkeletalMeshComponent skeletalComp2 in SkeletalComps)
				{
					if (num > 0)
					{
						TickSystem.Instance.SetSkeletalMeshProxyTickFunction((ETickingGroup)0, skeletalComp2, 0);
					}
					num++;
				}
				foreach (USkeletalMeshComponent followSkeletalComp2 in FollowSkeletalComps)
				{
					TickSystem.Instance.SetSkeletalMeshProxyTickFunction((ETickingGroup)4, followSkeletalComp2, 0);
				}
				break;
			}
			default:
				foreach (USkeletalMeshComponent skeletalComp3 in SkeletalComps)
				{
					if (!((UnrealObject)skeletalComp3).IsValid())
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("EntityId", ((ObjectBase)(((EntityComponent)this).Entity?)).Id);
						buffer[1] = ("Actor", ActorComp?.Owner);
						instance.Error((ELogModule)86, (ELogAuthor)6, "NoSkeletalMesh", (ReadOnlySpan<(string, object)>)buffer);
					}
					TickSystem.Instance.CleanSkeletalMeshProxyTickFunction(skeletalComp3);
				}
				foreach (USkeletalMeshComponent followSkeletalComp3 in FollowSkeletalComps)
				{
					if (!((UnrealObject)followSkeletalComp3).IsValid())
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("EntityId", ((ObjectBase)(((EntityComponent)this).Entity?)).Id);
						buffer2[1] = ("Actor", ActorComp?.Owner);
						instance2.Error((ELogModule)86, (ELogAuthor)6, "NoSkeletalMesh", (ReadOnlySpan<(string, object)>)buffer2);
					}
					TickSystem.Instance.CleanSkeletalMeshProxyTickFunction(followSkeletalComp3);
				}
				break;
			}
			UeSkeletalTickController.DeleteManager(this);
			if (value == ESkeletalMeshTickMode.TsProxy || value == ESkeletalMeshTickMode.TsProxyMainMeshNotParallel || value == ESkeletalMeshTickMode.TsProxyEvaluateOnTick || value == ESkeletalMeshTickMode.TsAfterMovement)
			{
				UeSkeletalTickController.AddManager(this);
			}
			switch (value)
			{
			case ESkeletalMeshTickMode.TsAfterMovement:
				foreach (USkeletalMeshComponent skeletalComp4 in SkeletalComps)
				{
					ConfigureAfterMovementComponent(skeletalComp4);
				}
				{
					foreach (USkeletalMeshComponent followSkeletalComp4 in FollowSkeletalComps)
					{
						ConfigureAfterMovementComponent(followSkeletalComp4);
					}
					return;
				}
			case ESkeletalMeshTickMode.UeUpdate:
				foreach (USkeletalMeshComponent skeletalComp5 in SkeletalComps)
				{
					((UActorComponent)skeletalComp5).SetTickGroup((ETickingGroup)1);
					((UActorComponent)skeletalComp5).SetComponentTickEnabled(((EntityComponent)this).Active && !DisabledSet.Contains(skeletalComp5));
					((UActorComponent)skeletalComp5).SetKuroOnlyTickOutside(false);
				}
				{
					foreach (USkeletalMeshComponent followSkeletalComp5 in FollowSkeletalComps)
					{
						((UActorComponent)followSkeletalComp5).SetTickGroup((ETickingGroup)1);
						((UActorComponent)followSkeletalComp5).SetComponentTickEnabled(((EntityComponent)this).Active && !DisabledSet.Contains(followSkeletalComp5));
						((UActorComponent)followSkeletalComp5).SetKuroOnlyTickOutside(false);
					}
					return;
				}
			}
			foreach (USkeletalMeshComponent skeletalComp6 in SkeletalComps)
			{
				((UActorComponent)skeletalComp6).SetTickGroup((ETickingGroup)0);
				((UActorComponent)skeletalComp6).SetComponentTickEnabled(false);
				((UActorComponent)skeletalComp6).SetKuroOnlyTickOutside(true);
			}
			foreach (USkeletalMeshComponent followSkeletalComp6 in FollowSkeletalComps)
			{
				((UActorComponent)followSkeletalComp6).SetTickGroup((ETickingGroup)4);
				((UActorComponent)followSkeletalComp6).SetComponentTickEnabled(false);
				((UActorComponent)followSkeletalComp6).SetKuroOnlyTickOutside(true);
			}
		}
	}

	public override Type[] Dependencies => new Type[1] { typeof(BaseActorComponent) };

	public override bool NeedInitInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnActivate()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		UnifiedStateComp = ((EntityComponent)this).Entity.GetComponent<BaseUnifiedStateComponent>();
		TArray<UActorComponent> val = ActorComp.Owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
			if (val3 == null)
			{
				continue;
			}
			val3.bConsumeAllRootMotion = true;
			if (((USkinnedMeshComponent)val3).MasterPoseComponent.IsValid(false, false))
			{
				FollowSkeletalComps.Add(val3);
			}
			else
			{
				SkeletalComps.Add(val3);
				if (MainSkelComp == null)
				{
					MainSkelComp = val3;
				}
				else
				{
					val3.PrerequisiteComp = MainSkelComp;
				}
			}
			if (MainAnimInstance == null)
			{
				MainAnimInstance = val3.GetAnimInstance();
			}
		}
		if (MainAnimInstance != null)
		{
			MainAnimInstance.SetDelayAnimTime(0f, 0f);
			UAnimInstance? mainAnimInstance = MainAnimInstance;
			UKuroAnimInstance val4 = (UKuroAnimInstance)(object)((mainAnimInstance is UKuroAnimInstance) ? mainAnimInstance : null);
			if (val4 != null && val4.ExtraRibbonAnims.Num() > 0)
			{
				((EntityComponent)this).Entity.GetComponent<BaseAnimationComponent>()?.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.ExtraRibbon, enableAutoCancel: false);
			}
		}
		if (PerformanceController.Instance.IsEntityTickPerformanceTest && !RequiresAfterMovementTick())
		{
			TickMode = ESkeletalMeshTickMode.TsProxy;
		}
		else
		{
			RefreshTickMode();
		}
		CharacterAnimationComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		if (!((EntityComponent)this).Active && component != null)
		{
			TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)5, true, (Action<float>)component.EndAnimNotifyStates);
		}
		TickType = ESkeletalMeshTickType.AlwaysTick;
	}

	protected override bool OnEnd()
	{
		TickMode = ESkeletalMeshTickMode.None;
		TickType = ESkeletalMeshTickType.Unknown;
		foreach (USkeletalMeshComponent skeletalComp in SkeletalComps)
		{
			((UActorComponent)skeletalComp).SetComponentTickEnabled(false);
		}
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (TickMode == ESkeletalMeshTickMode.TsAfterMovement)
		{
			RefreshTickMode();
			return;
		}
		float num = delta * 0.001f * (((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f);
		if (((EntityComponent)this).Entity.GetTickInterval() > 1 && ForceDisableAnimDelaySet.Count == 0)
		{
			UAnimInstance? mainAnimInstance = MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.SetDelayAnimTime(Math.Min(2f, num), Math.Min(0.125f, num / 2f));
			}
		}
		else
		{
			BaseUnifiedStateComponent? unifiedStateComp = UnifiedStateComp;
			if (unifiedStateComp != null && unifiedStateComp.IsInFighting)
			{
				UAnimInstance? mainAnimInstance2 = MainAnimInstance;
				if (mainAnimInstance2 != null)
				{
					mainAnimInstance2.SetDelayAnimTime(0f, 2f);
				}
			}
			else
			{
				UAnimInstance? mainAnimInstance3 = MainAnimInstance;
				if (mainAnimInstance3 != null)
				{
					mainAnimInstance3.SetDelayAnimTime(0f, Math.Min(0.125f, num));
				}
			}
		}
		if (TickMode == ESkeletalMeshTickMode.TsProxyEvaluateOnTick)
		{
			UnlockEvaluation();
		}
		if (TickMode == ESkeletalMeshTickMode.TsTakeOver)
		{
			TakeOverModeTick(num);
		}
		RefreshTickMode();
	}

	public void TickAfterMovement(float deltaSeconds)
	{
		if (TickMode != ESkeletalMeshTickMode.TsAfterMovement || LastTickFrame == Time.Instance.Frame)
		{
			return;
		}
		LastTickFrame = Time.Instance.Frame;
		EnableFirstFrame = false;
		CleanupInvalidSkeletalComps();
		if (!RequiresAfterMovementTick())
		{
			RefreshTickMode();
		}
		else
		{
			if (TickType != ESkeletalMeshTickType.AlwaysTick && TickType != ESkeletalMeshTickType.OnlyMainMeshTick)
			{
				return;
			}
			USkeletalMeshComponent mainSkelComp = MainSkelComp;
			if (DisabledSet.Contains(mainSkelComp))
			{
				return;
			}
			float num = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
			float num2 = deltaSeconds * ((EntityComponent)this).TimeDilation * num;
			if (num2 <= 0f)
			{
				return;
			}
			try
			{
				MainAnimInstance = mainSkelComp.GetAnimInstance();
				UAnimInstance? mainAnimInstance = MainAnimInstance;
				if (mainAnimInstance != null)
				{
					mainAnimInstance.SetDelayAnimTime(0f, 0f);
				}
				UAnimInstance? mainAnimInstance2 = MainAnimInstance;
				if (mainAnimInstance2 != null)
				{
					mainAnimInstance2.AddDeltaForDelayAnim(num2);
				}
				ConfigureAfterMovementComponent(mainSkelComp);
				((UActorComponent)mainSkelComp).KuroTickComponentOutside(num2);
				mainSkelComp.DealCompleteParallelEvaluation();
				if (TickType != ESkeletalMeshTickType.AlwaysTick)
				{
					return;
				}
				foreach (USkeletalMeshComponent followSkeletalComp in FollowSkeletalComps)
				{
					if (!DisabledSet.Contains(followSkeletalComp))
					{
						ConfigureAfterMovementComponent(followSkeletalComp);
						((UActorComponent)followSkeletalComp).KuroTickComponentOutside(num2);
						followSkeletalComp.DealCompleteParallelEvaluation();
					}
				}
			}
			finally
			{
			}
		}
	}

	private bool RequiresAfterMovementTick()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent mainSkelComp = MainSkelComp;
		if (SkeletalComps.Count == 1 && ((UnrealObject)mainSkelComp).IsValid() && CheckMainMesh(mainSkelComp) && ((UActorComponent)mainSkelComp).ComponentHasTag(TrailChainAfterMovementTag))
		{
			return UKismetSystemLibrary.GetPathName((UObject)(object)((USkinnedMeshComponent)mainSkelComp).SkeletalMesh) == "/Game/Aki/Character/Monster/Ordinary/MRO1MeiTiFeiPuMd00001/Model/SK_PaperClusterMain.SK_PaperClusterMain";
		}
		return false;
	}

	private void ConfigureAfterMovementComponent(USkeletalMeshComponent component)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!AfterMovementSettings.ContainsKey(component))
		{
			AfterMovementSettings.Add(component, (((USkinnedMeshComponent)component).bEnableUpdateRateOptimizations, ((USkinnedMeshComponent)component).VisibilityBasedAnimTickOption));
			TickSystem.Instance.CleanSkeletalMeshProxyTickFunction(component);
			component.SetUseProxyDataBuffer(false);
			component.bUseDelayComplete = false;
			component.bUseKuroParallel = false;
			component.bUseParallelSkelCtrlNodeEval = false;
			((UActorComponent)component).SetComponentTickEnabled(false);
			((UActorComponent)component).SetKuroOnlyTickOutside(true);
			((UActorComponent)component).SetTickGroup((ETickingGroup)4);
		}
		((USkinnedMeshComponent)component).bEnableUpdateRateOptimizations = false;
		((USkinnedMeshComponent)component).VisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)0;
	}

	private void RestoreAfterMovementSettings()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (val2, tuple2) in AfterMovementSettings)
		{
			if (((UnrealObject)val2).IsValid())
			{
				((USkinnedMeshComponent)val2).bEnableUpdateRateOptimizations = tuple2.Item1;
				((USkinnedMeshComponent)val2).VisibilityBasedAnimTickOption = tuple2.Item2;
			}
		}
		AfterMovementSettings.Clear();
	}

	protected void TakeOverModeTick(float realTimeSeconds)
	{
		if (TickMode != ESkeletalMeshTickMode.TsTakeOver)
		{
			return;
		}
		LastTickFrame = Time.Instance.Frame;
		UAnimInstance? mainAnimInstance = MainAnimInstance;
		if (mainAnimInstance != null)
		{
			mainAnimInstance.AddDeltaForDelayAnim(realTimeSeconds);
		}
		CleanupInvalidSkeletalComps();
		foreach (USkeletalMeshComponent skeletalComp in SkeletalComps)
		{
			if (!DisabledSet.Contains(skeletalComp) && (TickType != ESkeletalMeshTickType.OnlyMainMeshTick || CheckMainMesh(skeletalComp)))
			{
				((UActorComponent)skeletalComp).KuroTickComponentOutside(realTimeSeconds);
			}
		}
		if (TickType == ESkeletalMeshTickType.OnlyMainMeshTick)
		{
			return;
		}
		foreach (USkeletalMeshComponent followSkeletalComp in FollowSkeletalComps)
		{
			if (!DisabledSet.Contains(followSkeletalComp))
			{
				((UActorComponent)followSkeletalComp).KuroTickComponentOutside(realTimeSeconds);
			}
		}
	}

	public void ProxyTick(float deltaSeconds, bool delayCompleteParallel = false)
	{
		if (TickType != ESkeletalMeshTickType.AlwaysTick && TickType != ESkeletalMeshTickType.OnlyMainMeshTick)
		{
			return;
		}
		LastTickFrame = Time.Instance.Frame;
		float? num = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale;
		float num2 = deltaSeconds * ((EntityComponent)this).TimeDilation * ((!num.HasValue || (EnableFirstFrame && num == 0f)) ? 1f : num.Value);
		UAnimInstance? mainAnimInstance = MainAnimInstance;
		if (mainAnimInstance != null)
		{
			mainAnimInstance.AddDeltaForDelayAnim(num2);
		}
		CleanupInvalidSkeletalComps();
		TickedComps.Clear();
		foreach (USkeletalMeshComponent skeletalComp in SkeletalComps)
		{
			bool flag = CheckMainMesh(skeletalComp);
			if ((TickType != ESkeletalMeshTickType.OnlyMainMeshTick || flag) && !DisabledSet.Contains(skeletalComp))
			{
				if (delayCompleteParallel && (!flag || TickMode != ESkeletalMeshTickMode.TsProxyMainMeshNotParallel))
				{
					TickedComps.Add(skeletalComp);
				}
				((UActorComponent)skeletalComp).KuroTickComponentOutside(num2);
			}
		}
	}

	public void UnlockEvaluation()
	{
		foreach (USkeletalMeshComponent tickedComp in TickedComps)
		{
			tickedComp.UnlockKuroEvaluation();
		}
	}

	public void DealComplete()
	{
		foreach (USkeletalMeshComponent tickedComp in TickedComps)
		{
			tickedComp.DealCompleteParallelEvaluation();
		}
	}

	public void AfterProxyTick(float deltaSeconds)
	{
		if (TickType != ESkeletalMeshTickType.AlwaysTick)
		{
			return;
		}
		CleanupInvalidSkeletalComps();
		float? num = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale;
		float num2 = deltaSeconds * ((EntityComponent)this).TimeDilation * ((!num.HasValue || (EnableFirstFrame && num == 0f)) ? 1f : num.Value);
		if (EnableFirstFrame)
		{
			EnableFirstFrame = false;
			if (LastTickFrame != Time.Instance.Frame)
			{
				foreach (USkeletalMeshComponent skeletalComp in SkeletalComps)
				{
					((UActorComponent)skeletalComp).KuroTickComponentOutside(deltaSeconds);
				}
			}
		}
		if (SkillStartCatchUpFrame == Time.Instance.Frame)
		{
			SkillStartCatchUpFrame = -1;
			foreach (USkeletalMeshComponent skeletalComp2 in SkeletalComps)
			{
				if (!DisabledSet.Contains(skeletalComp2))
				{
					skeletalComp2.ForceUpdateAnimation(num2, false);
				}
			}
		}
		USkeletalMeshComponent? mainSkelComp = MainSkelComp;
		if (mainSkelComp == null || !((USkinnedMeshComponent)mainSkelComp).RenderedAndNotSkipUpdate())
		{
			return;
		}
		foreach (USkeletalMeshComponent followSkeletalComp in FollowSkeletalComps)
		{
			if (!DisabledSet.Contains(followSkeletalComp))
			{
				((UActorComponent)followSkeletalComp).KuroTickComponentOutside(num2);
			}
		}
	}

	public void RequestSkillStartCatchUpTick()
	{
		if (LastTickFrame == Time.Instance.Frame)
		{
			SkillStartCatchUpFrame = Time.Instance.Frame;
		}
	}

	protected override void OnEnable()
	{
		if (TickMode != ESkeletalMeshTickMode.TsTakeOver)
		{
			EnableFirstFrame = true;
		}
		if (TickMode != ESkeletalMeshTickMode.UeUpdate)
		{
			return;
		}
		foreach (USkeletalMeshComponent skeletalComp in SkeletalComps)
		{
			((UActorComponent)skeletalComp).SetComponentTickEnabled(true);
		}
	}

	protected override void OnDisable(string reason)
	{
		SkillStartCatchUpFrame = -1;
		if (TickMode == ESkeletalMeshTickMode.UeUpdate)
		{
			foreach (USkeletalMeshComponent skeletalComp in SkeletalComps)
			{
				((UActorComponent)skeletalComp).SetComponentTickEnabled(false);
			}
		}
		UAnimInstance? mainAnimInstance = MainAnimInstance;
		if (mainAnimInstance != null)
		{
			mainAnimInstance.SetDelayAnimTime(0f, 2f);
		}
	}

	public void SetTakeOverTick(bool takeOver)
	{
		IsTakeOver = takeOver;
		RefreshTickMode();
	}

	public void SetLodBias(int lodBias)
	{
		foreach (USkeletalMeshComponent skeletalComp in SkeletalComps)
		{
			((USkinnedMeshComponent)skeletalComp).SetLODBias(lodBias);
		}
	}

	public bool SetSkeletalMeshTickType(ESkeletalMeshTickType type)
	{
		if (TickType == type)
		{
			return true;
		}
		long? num = ActorComp?.CreatureData.GetPbDataId();
		TickType = type;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Type", type);
		buffer[1] = ("PbDataId", num);
		instance.Info((ELogModule)29, (ELogAuthor)51, "[SetSkeletalMeshTickType] 设置SkeletalMeshTickType", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	protected bool CheckMainMesh(USkeletalMeshComponent skeletalComp)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)skeletalComp).IsValid())
		{
			return false;
		}
		return ((UnrealUObject)skeletalComp).GetFName() == MainMeshName;
	}

	private void RefreshTickMode()
	{
		if (IsTakeOver)
		{
			TickMode = ESkeletalMeshTickMode.TsTakeOver;
		}
		else if (RequiresAfterMovementTick())
		{
			TickMode = ESkeletalMeshTickMode.TsAfterMovement;
		}
		else if (!UeSkeletalTickController.MainRoleParallel && IsMainRole())
		{
			TickMode = ESkeletalMeshTickMode.TsProxyMainMeshNotParallel;
		}
		else
		{
			TickMode = ESkeletalMeshTickMode.TsProxy;
		}
	}

	protected bool IsMainRole()
	{
		return (object)ActorComp?.Owner == Global.BaseCharacter;
	}

	public bool StartForceDisableAnimDelay(EForceDisableAnimDelayReason reason)
	{
		if (ForceDisableAnimDelaySet.Contains(reason))
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)32, "动画缓动强制关闭 - 重复", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return false;
		}
		ForceDisableAnimDelaySet.Add(reason);
		return true;
	}

	public void CancelForceDisableAnimDelay(EForceDisableAnimDelayReason reason)
	{
		ForceDisableAnimDelaySet.Remove(reason);
	}

	public void RefreshCharacterAnimInstance()
	{
		BaseActorComponent? actorComp = ActorComp;
		object mainAnimInstance;
		if (actorComp == null)
		{
			mainAnimInstance = null;
		}
		else
		{
			USkeletalMeshComponent? skeletalMesh = actorComp.SkeletalMesh;
			mainAnimInstance = ((skeletalMesh != null) ? skeletalMesh.GetAnimInstance() : null);
		}
		MainAnimInstance = (UAnimInstance?)mainAnimInstance;
		UAnimInstance? mainAnimInstance2 = MainAnimInstance;
		if (mainAnimInstance2 != null)
		{
			mainAnimInstance2.SetDelayAnimTime(0f, 0f);
		}
	}

	public void AddOrRefreshSkeletalMeshComponent(USkeletalMeshComponent component)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return;
		}
		if (((UActorComponent)component).GetOwner() != ActorComp.Owner)
		{
			Log.Instance.Error((ELogModule)86, (ELogAuthor)6, "只能添加自身Actor的Component", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (MainSkelComp == null)
		{
			Log.Instance.Info((ELogModule)86, (ELogAuthor)6, "在初始化前不能添加SkelComp。会在OnActivate时自动加入", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (((USkinnedMeshComponent)component).MasterPoseComponent.IsValid(false, false))
		{
			int num = FollowSkeletalComps.IndexOf(component);
			if (num < 0)
			{
				FollowSkeletalComps.Add(component);
			}
			num = SkeletalComps.IndexOf(component);
			if (num >= 0)
			{
				SkeletalComps[num] = SkeletalComps[SkeletalComps.Count - 1];
				SkeletalComps.RemoveAt(SkeletalComps.Count - 1);
			}
		}
		else
		{
			int num2 = SkeletalComps.IndexOf(component);
			if (num2 < 0)
			{
				SkeletalComps.Add(component);
			}
			num2 = FollowSkeletalComps.IndexOf(component);
			if (num2 >= 0)
			{
				FollowSkeletalComps[num2] = FollowSkeletalComps[FollowSkeletalComps.Count - 1];
				FollowSkeletalComps.RemoveAt(FollowSkeletalComps.Count - 1);
			}
		}
		if (TickMode == ESkeletalMeshTickMode.TsAfterMovement)
		{
			if (RequiresAfterMovementTick())
			{
				ConfigureAfterMovementComponent(component);
				return;
			}
			RefreshTickMode();
		}
		if (TickMode == ESkeletalMeshTickMode.UeUpdate)
		{
			((UActorComponent)component).SetTickGroup((ETickingGroup)1);
			((UActorComponent)component).SetComponentTickEnabled(((EntityComponent)this).Active && !DisabledSet.Contains(component));
			((UActorComponent)component).SetKuroOnlyTickOutside(false);
		}
		else
		{
			((UActorComponent)component).SetTickGroup((ETickingGroup)(((USkinnedMeshComponent)component).MasterPoseComponent.IsValid(false, false) ? 4 : 0));
			((UActorComponent)component).SetComponentTickEnabled(false);
			((UActorComponent)component).SetKuroOnlyTickOutside(true);
		}
	}

	public void EnableOrDisableSkelTick(USkeletalMeshComponent component, bool enable = true)
	{
		if (enable)
		{
			DisabledSet.Remove(component);
		}
		else
		{
			DisabledSet.Add(component);
		}
		if (TickMode == ESkeletalMeshTickMode.UeUpdate)
		{
			((UActorComponent)component).SetComponentTickEnabled(((EntityComponent)this).Active && !DisabledSet.Contains(component));
		}
	}

	private void CleanupInvalidSkeletalComps()
	{
		for (int num = SkeletalComps.Count - 1; num >= 0; num--)
		{
			USkeletalMeshComponent val = SkeletalComps[num];
			if (!((UnrealObject)val).IsValid())
			{
				SkeletalComps[num] = SkeletalComps[SkeletalComps.Count - 1];
				SkeletalComps.RemoveAt(SkeletalComps.Count - 1);
				DisabledSet.Remove(val);
				if (MainSkelComp == val)
				{
					MainSkelComp = null;
				}
			}
		}
		for (int num2 = FollowSkeletalComps.Count - 1; num2 >= 0; num2--)
		{
			USkeletalMeshComponent val2 = FollowSkeletalComps[num2];
			if (!((UnrealObject)val2).IsValid())
			{
				FollowSkeletalComps[num2] = FollowSkeletalComps[FollowSkeletalComps.Count - 1];
				FollowSkeletalComps.RemoveAt(FollowSkeletalComps.Count - 1);
				DisabledSet.Remove(val2);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		UeSkeletalTickManageComponent ueSkeletalTickManageComponent = (UeSkeletalTickManageComponent)(object)componentTemplate;
		EnableFirstFrame = ueSkeletalTickManageComponent.EnableFirstFrame;
		SkillStartCatchUpFrame = ueSkeletalTickManageComponent.SkillStartCatchUpFrame;
		if (ueSkeletalTickManageComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (ueSkeletalTickManageComponent.UnifiedStateComp == null)
		{
			UnifiedStateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComp), "UnifiedStateComp"))
		{
			return false;
		}
		LastTickFrame = ueSkeletalTickManageComponent.LastTickFrame;
		IsTakeOver = ueSkeletalTickManageComponent.IsTakeOver;
		TickModeInternal = ueSkeletalTickManageComponent.TickModeInternal;
		if (ueSkeletalTickManageComponent.ProxyTickStat == null)
		{
			ProxyTickStat = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ProxyTickStat), "ProxyTickStat"))
		{
			return false;
		}
		if (ueSkeletalTickManageComponent.MainSkelComp == null)
		{
			MainSkelComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MainSkelComp), "MainSkelComp"))
		{
			return false;
		}
		if (ueSkeletalTickManageComponent.MainAnimInstance == null)
		{
			MainAnimInstance = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MainAnimInstance), "MainAnimInstance"))
		{
			return false;
		}
		if (ueSkeletalTickManageComponent.AfterMovementSettings != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AfterMovementSettings), "AfterMovementSettings"))
		{
			return false;
		}
		if (ueSkeletalTickManageComponent.ForceDisableAnimDelaySet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<EForceDisableAnimDelayReason>(ForceDisableAnimDelaySet), "ForceDisableAnimDelaySet"))
		{
			return false;
		}
		TickType = ueSkeletalTickManageComponent.TickType;
		if (ueSkeletalTickManageComponent.SkeletalComps != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkeletalComps), "SkeletalComps"))
		{
			return false;
		}
		if (ueSkeletalTickManageComponent.FollowSkeletalComps != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FollowSkeletalComps), "FollowSkeletalComps"))
		{
			return false;
		}
		if (ueSkeletalTickManageComponent.TickedComps != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TickedComps), "TickedComps"))
		{
			return false;
		}
		if (ueSkeletalTickManageComponent.DisabledSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<USkeletalMeshComponent>(DisabledSet), "DisabledSet"))
		{
			return false;
		}
		return true;
	}

	static UeSkeletalTickManageComponent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
