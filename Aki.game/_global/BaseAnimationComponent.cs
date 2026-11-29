using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class BaseAnimationComponent : EntityComponent, IStaticVariableResetter
{
	private const int SPLIT_LINE = -90;

	private const int FORCE_DISABLE_ANIM_OPTIMIZATION_TIME = 100;

	private const string RUN_F = "Run_F";

	private const string RUN_POSE_F = "Run_Pose_F";

	private const string WALK_F = "Walk_F";

	private const string WALK_POSE_F = "Walk_Pose_F";

	private static float[]? _xAngleLimits;

	private static float[]? _yAngleLimits;

	protected USkeletalMeshComponent? Mesh;

	protected BaseCharacterComponent? ActorComp;

	protected int SightTargetItemId;

	protected Vector? SightTargetPoint;

	protected AActor? SightTargetActor;

	protected float HeadBaseYaw;

	protected float HeadBaseYawBuffer;

	protected bool EnableSightDirectInternal;

	public bool IgnoreMontageBlinkCurve;

	public bool DisableBlink;

	public bool DisableHumanIk;

	private float[] XAngleLimits = new float[2];

	private float[] YAngleLimits = new float[2];

	private readonly float[] XAngleLimitsDefault = new float[2];

	private readonly float[] YAngleLimitsDefault = new float[2];

	protected bool NoLimitForXAngle;

	protected readonly Vector SightDirect = Vector.Create();

	protected Vector2D LookAtBlendSpaceVector2D = Vector2D.Create();

	protected bool EnableBlendSpaceLookAtInner;

	private int CachedHasKuroRootMotionFrame = -1;

	private bool CachedHasKuroRootMotion;

	protected readonly Vector SightDirect2 = Vector.Create();

	protected bool SightDirectIsEqual = true;

	protected UAnimInstance? ShellAnimInstanceInternal;

	protected UAnimInstance? MainAnimInstanceInternal;

	protected UAnimInstance? SpecialAnimInstanceInternal;

	protected bool IsPlayer;

	protected readonly HashSet<EForceDisableAnimOptimization> ForceDisableAnimOptimizationSet = new HashSet<EForceDisableAnimOptimization>();

	protected EVisibilityBasedAnimTickOption DefaultVisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)3;

	private readonly Dictionary<EPerformGroup, MontageManager> MontageManagerMap = new Dictionary<EPerformGroup, MontageManager>();

	public HashSet<USkeletalMeshComponent>? NoUpdateMeshes;

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpSightQuat;

	public TimerHandle? CurMontageTimerHandle;

	private static float[] xAngleLimits => _xAngleLimits;

	private static float[] yAngleLimits => _yAngleLimits;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(BaseCharacterComponent),
		typeof(CreatureDataComponent)
	};

	public TsBaseCharacter? Actor { get; protected set; }

	public bool EnableSightDirect
	{
		get
		{
			return EnableSightDirectInternal;
		}
		set
		{
			if (EnableSightDirectInternal != value)
			{
				EnableSightDirectInternal = value;
				if (!value)
				{
					SightDirect.DeepCopy(Vector.RightVectorProxy);
					SightDirect2.DeepCopy(Vector.RightVectorProxy);
					SightDirectIsEqual = true;
				}
			}
		}
	}

	public bool EnableBlendSpaceLookAt => EnableBlendSpaceLookAtInner;

	public bool HasKuroRootMotion
	{
		get
		{
			if (ShellAnimInstance == null)
			{
				return false;
			}
			if (CachedHasKuroRootMotionFrame != Time.Instance.Frame)
			{
				CachedHasKuroRootMotion = ShellAnimInstance.HasKuroRootMotionAnim();
				CachedHasKuroRootMotionFrame = Time.Instance.Frame;
			}
			return CachedHasKuroRootMotion;
		}
	}

	public UAnimInstance? ShellAnimInstance => ShellAnimInstanceInternal;

	public UAnimInstance? MainAnimInstance => MainAnimInstanceInternal;

	public UAnimInstance? SpecialAnimInstance => SpecialAnimInstanceInternal;

	public MontageManager MontageManager => GetMontageManager();

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	static BaseAnimationComponent()
	{
		TmpSightQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_xAngleLimits = new float[2] { -0.54105204f, 0.54105204f };
		_yAngleLimits = new float[2]
		{
			-(float)Math.PI / 10f,
			0.54105204f
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_xAngleLimits = null;
		_yAngleLimits = null;
	}

	public USkeleton? GetSkeleton()
	{
		USkeletalMeshComponent? mesh = Mesh;
		if (mesh == null)
		{
			return null;
		}
		USkeletalMesh skeletalMesh = ((USkinnedMeshComponent)mesh).SkeletalMesh;
		if (skeletalMesh == null)
		{
			return null;
		}
		return skeletalMesh.Skeleton;
	}

	public MontageManager GetMontageManager(EPerformGroup group = EPerformGroup.DefaultGroup)
	{
		if (MontageManagerMap.TryGetValue(group, out MontageManager value))
		{
			return value;
		}
		value = new MontageManager();
		value.Init(this, group);
		MontageManagerMap[group] = value;
		return value;
	}

	public EPerformGroup? FindGroupByMontageHandleId(int handleId)
	{
		foreach (var (value, montageManager2) in MontageManagerMap)
		{
			if (montageManager2.IsMontagePlaying(handleId))
			{
				return value;
			}
		}
		return null;
	}

	public void StopMontageByHandleId(IStopMontageParam param)
	{
		foreach (MontageManager value in MontageManagerMap.Values)
		{
			value.StopMontage(param);
		}
	}

	public void ClearCallbackByHandleId(int handleId)
	{
		foreach (MontageManager value in MontageManagerMap.Values)
		{
			value.ClearCallback(handleId);
		}
	}

	protected override bool OnInit()
	{
		Array.Copy(xAngleLimits, XAngleLimits, 2);
		Array.Copy(yAngleLimits, YAngleLimits, 2);
		Array.Copy(xAngleLimits, XAngleLimitsDefault, 2);
		Array.Copy(yAngleLimits, YAngleLimitsDefault, 2);
		GetMontageManager();
		return true;
	}

	protected override bool OnClear()
	{
		foreach (MontageManager value in MontageManagerMap.Values)
		{
			value.Clear();
		}
		MontageManagerMap.Clear();
		NoUpdateMeshes?.Clear();
		return true;
	}

	protected override void OnEnable()
	{
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.AnimCompActiveStateChange, p1: true);
	}

	protected override void OnDisable(string reason)
	{
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.AnimCompActiveStateChange, p1: false);
	}

	public void SetSightLimit(float[] xLimits, float[] yLimits, bool changeDefaultValue = false)
	{
		XAngleLimits[0] = xLimits[0] * ((float)Math.PI / 180f);
		XAngleLimits[1] = xLimits[1] * ((float)Math.PI / 180f);
		YAngleLimits[0] = yLimits[0] * ((float)Math.PI / 180f);
		YAngleLimits[1] = yLimits[1] * ((float)Math.PI / 180f);
		if (changeDefaultValue)
		{
			XAngleLimitsDefault[0] = XAngleLimits[0];
			XAngleLimitsDefault[1] = XAngleLimits[1];
			YAngleLimitsDefault[0] = YAngleLimits[0];
			YAngleLimitsDefault[1] = YAngleLimits[1];
		}
		NoLimitForXAngle = (double)XAngleLimits[0] <= -Math.PI && (double)XAngleLimits[1] >= Math.PI;
	}

	public void ResetSightLimit()
	{
		XAngleLimits[0] = XAngleLimitsDefault[0];
		XAngleLimits[1] = XAngleLimitsDefault[1];
		YAngleLimits[0] = YAngleLimitsDefault[0];
		YAngleLimits[1] = YAngleLimitsDefault[1];
	}

	public float[][] GetSightLimit()
	{
		return new float[2][]
		{
			new float[2]
			{
				XAngleLimits[0] * 57.29578f,
				XAngleLimits[1] * 57.29578f
			},
			new float[2]
			{
				YAngleLimits[0] * 57.29578f,
				YAngleLimits[1] * 57.29578f
			}
		};
	}

	public float[][] GetDefaultSightLimit()
	{
		return new float[2][]
		{
			new float[2]
			{
				XAngleLimitsDefault[0] * 57.29578f,
				XAngleLimitsDefault[1] * 57.29578f
			},
			new float[2]
			{
				YAngleLimitsDefault[0] * 57.29578f,
				YAngleLimitsDefault[1] * 57.29578f
			}
		};
	}

	public void SetHeadBaseYaw(float angle)
	{
		HeadBaseYaw = MathUtils.Instance.WrapAngle(angle);
	}

	public void SetSightTargetItem(BaseActorComponent? target)
	{
		SightTargetPoint = null;
		SightTargetActor = null;
		SightTargetItemId = ((target != null) ? ((ObjectBase)((EntityComponent)target).Entity).Id : 0);
	}

	public BaseActorComponent? GetSightTargetItem()
	{
		if (SightTargetItemId == 0)
		{
			return null;
		}
		BaseActorComponent component = EntitySystem.Instance.GetComponent<BaseActorComponent>(SightTargetItemId);
		if (component == null)
		{
			SightTargetItemId = 0;
		}
		return component;
	}

	public void SetSightTargetPoint(Vector? point)
	{
		SightTargetItemId = 0;
		SightTargetActor = null;
		SightTargetPoint = point;
	}

	public Vector? GetSightTargetPoint()
	{
		return SightTargetPoint;
	}

	public void SetSightTargetActor(AActor? actor)
	{
		SightTargetPoint = null;
		SightTargetItemId = 0;
		SightTargetActor = ((actor != null && ((UnrealObject)actor).IsValid()) ? actor : null);
	}

	public AActor? GetSightTargetActor()
	{
		AActor? sightTargetActor = SightTargetActor;
		if (sightTargetActor == null || !((UnrealObject)sightTargetActor).IsValid())
		{
			SightTargetActor = null;
			return null;
		}
		return SightTargetActor;
	}

	public FVector GetSightDirect()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return SightDirect.ToUeVectorOld();
	}

	public float GetHeadBaseYawBuffer()
	{
		return HeadBaseYawBuffer;
	}

	public Vector GetTsSightDirect()
	{
		return SightDirect;
	}

	public Vector GetWorldSightDirect(Vector outV)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (Mesh == null)
		{
			outV.DeepCopy(SightDirect);
			return outV;
		}
		TmpSightQuat.FromUeQuat(((USceneComponent)Mesh).K2_GetComponentQuaternion());
		TmpSightQuat.RotateVector(SightDirect, outV);
		return outV;
	}

	public Vector GetWorldDefaultSightDirect(Vector outV)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (Mesh == null)
		{
			outV.DeepCopy(Vector.RightVectorProxy);
			return outV;
		}
		TmpSightQuat.FromUeQuat(((USceneComponent)Mesh).K2_GetComponentQuaternion());
		TmpSightQuat.RotateVector(Vector.RightVectorProxy, outV);
		return outV;
	}

	public Vector GetBoneWorldLocation(FName boneName, Vector outV)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (Mesh != null)
		{
			FVectorDouble val = ((USceneComponent)Mesh).D_GetSocketLocation(boneName);
			outV.FromUeVector(ref val);
		}
		return outV;
	}

	public Vector2D GetTsLookAt()
	{
		return LookAtBlendSpaceVector2D;
	}

	public string? GetMontageResPathByName(string montageName)
	{
		if (string.IsNullOrEmpty(montageName) || montageName.Contains("/"))
		{
			return montageName;
		}
		if (!string.IsNullOrEmpty(ActorComp.ModelResPath))
		{
			return $"{ActorComp.ModelResPath}/{montageName}.{montageName}";
		}
		return null;
	}

	protected void CheckNpcAnimationAssets()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		if (!GlobalData.IsPlayInEditor)
		{
			return;
		}
		BaseCharacterComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid || TEnumAsByte<EAnimationMode>.op_Implicit(Mesh.AnimationMode) == 1 || (int)ActorComp.CreatureData.GetEntityType() != 1)
		{
			return;
		}
		UAnimInstance mainAnimInstance = MainAnimInstance;
		if (mainAnimInstance == null || !((UnrealObject)mainAnimInstance).IsValid())
		{
			return;
		}
		TSet<UAnimationAsset> val = new TSet<UAnimationAsset>();
		UKuroStaticLibrary.GetAnimAssetsByAnimInstance(mainAnimInstance, ref val);
		if (val.Num() == 0)
		{
			return;
		}
		for (int i = 0; i < val.Num(); i++)
		{
			UAnimationAsset element = val.GetElement(i);
			UAnimSequence val2 = (UAnimSequence)(object)((element is UAnimSequence) ? element : null);
			if (val2 != null)
			{
				string name = ((UnrealUObject)val2).GetName();
				if ((name.Contains("Run_F") || name.Contains("Run_Pose_F") || name.Contains("Walk_F") || name.Contains("Walk_Pose_F")) && val2.bEnableRootMotion)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("AssetName", ((UnrealUObject)ActorComp.Actor).GetName());
					buffer[1] = ("AnimName", name);
					instance.Warn((ELogModule)75, (ELogAuthor)30, "Npc移动相关动画资源错误使用了RootMotion", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
	}

	protected virtual void GetAnimInstanceFromMesh()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected I4, but got Unknown
		CheckLinkAnimInstance();
		ShellAnimInstanceInternal = Mesh.GetAnimInstance();
		MainAnimInstanceInternal = Mesh.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE);
		if (MainAnimInstanceInternal == null)
		{
			MainAnimInstanceInternal = ShellAnimInstanceInternal;
		}
		SpecialAnimInstanceInternal = Mesh.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_SPECIAL);
		ModelComponent? modelComponent = ActorComp.CreatureData.GetModelComponent();
		int valueOrDefault = ((int?)((modelComponent != null) ? modelComponent.AbpAnimScheme : ((Nullable)null))).GetValueOrDefault();
		UAnimInstance? mainAnimInstanceInternal = MainAnimInstanceInternal;
		if (mainAnimInstanceInternal != null)
		{
			mainAnimInstanceInternal.SetAnimAssetVariantIndex(valueOrDefault, 0f);
		}
	}

	protected void StartAnimInstance()
	{
		UAnimInstance? mainAnimInstanceInternal = MainAnimInstanceInternal;
		UKuroAnimInstance val = (UKuroAnimInstance)(object)((mainAnimInstanceInternal is UKuroAnimInstance) ? mainAnimInstanceInternal : null);
		if (val != null)
		{
			val.OnComponentStart();
		}
		if (SpecialAnimInstanceInternal != null)
		{
			UAnimInstance? specialAnimInstanceInternal = SpecialAnimInstanceInternal;
			UKuroAnimInstance val2 = (UKuroAnimInstance)(object)((specialAnimInstanceInternal is UKuroAnimInstance) ? specialAnimInstanceInternal : null);
			if (val2 != null)
			{
				val2.OnComponentStart();
			}
		}
		StartAllAttachedAnimInstance();
	}

	protected void ClampSightDirect(Vector inV, Vector outV)
	{
		double d = inV.Z / inV.Size();
		double num = MathUtils.Instance.Clamp(Math.Asin(d), (double)YAngleLimits[0], (double)YAngleLimits[1]);
		d = Math.Sin(num);
		double num2 = Math.Cos(num);
		double y = inV.Y;
		double num3 = 0.0 - inV.X;
		double num4 = ((Math.Abs(y) > 0.0001 || Math.Abs(num3) > 0.0001) ? MathUtils.Instance.Clamp(Math.Atan2(num3, y), (double)XAngleLimits[0], (double)XAngleLimits[1]) : 0.0);
		y = Math.Cos(num4) * num2;
		num3 = Math.Sin(num4) * num2;
		outV.X = 0.0 - num3;
		outV.Y = y;
		outV.Z = d;
	}

	private void StartAllAttachedAnimInstance()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> val = ((AActor)ActorComp.Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		for (int i = 0; i < val.Num(); i++)
		{
			UActorComponent val2 = val.Get(i);
			USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
			if (val3 == null)
			{
				continue;
			}
			UAnimInstance animInstance = val3.GetAnimInstance();
			if (animInstance != null)
			{
				UKuroAnimInstance val4 = (UKuroAnimInstance)(object)((animInstance is UKuroAnimInstance) ? animInstance : null);
				if (val4 != null && animInstance != MainAnimInstance)
				{
					val4.OnComponentStart();
				}
			}
			UAnimInstance linkedAnimGraphInstanceByTag = val3.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE);
			if (linkedAnimGraphInstanceByTag != null)
			{
				UKuroAnimInstance val5 = (UKuroAnimInstance)(object)((linkedAnimGraphInstanceByTag is UKuroAnimInstance) ? linkedAnimGraphInstanceByTag : null);
				if (val5 != null && linkedAnimGraphInstanceByTag != MainAnimInstance)
				{
					val5.OnComponentStart();
				}
			}
		}
	}

	private void CheckLinkAnimInstance()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (((ACharacter)Actor).Mesh.GetLinkedAnimGraphInstanceByTag(FNameUtil.NONE) != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			BaseCharacterComponent? actorComp = ActorComp;
			object item;
			if (actorComp == null)
			{
				item = null;
			}
			else
			{
				AActor? owner = actorComp.Owner;
				item = ((owner != null) ? ((UnrealUObject)owner).GetName() : null);
			}
			reference = ("Actor", item);
			ref(string, object) reference2 = ref buffer[1];
			UAnimInstance animInstance = ((ACharacter)Actor).Mesh.GetAnimInstance();
			reference2 = ("AnimInstance", (animInstance != null) ? ((UnrealUObject)animInstance).GetName() : null);
			instance.Error((ELogModule)29, (ELogAuthor)58, "检测出该Actor有空的动画LinkGraph节点,将会影响同步,GAS等功能,请找对应策划修复", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public static void LerpDirect2dByMaxAngle(Vector from, Vector to, float maxAngle, Vector outV, bool noLimitForXAngle = false)
	{
		double num = MathUtils.Instance.GetAngleByVector2D((IVector)(object)from);
		if (num < -90.0)
		{
			num += 360.0;
		}
		double num2 = MathUtils.Instance.GetAngleByVector2D((IVector)(object)to);
		if (num2 < -90.0)
		{
			num2 += 360.0;
		}
		double num3 = Math.Asin(from.Z) * 57.295780181884766;
		double num4 = Math.Asin(to.Z) * 57.295780181884766;
		double num5 = num2 - num;
		if (noLimitForXAngle)
		{
			if (num5 > 180.0)
			{
				num5 -= 360.0;
			}
			else if (num5 < -180.0)
			{
				num5 += 360.0;
			}
		}
		double num6 = num4 - num3;
		double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
		if (num7 > (double)maxAngle)
		{
			num5 *= (double)maxAngle / num7;
			num6 *= (double)maxAngle / num7;
		}
		double num8 = num + num5;
		double num9 = (num3 + num6) * 0.01745329238474369;
		outV.Z = Math.Sin(num9);
		double num10 = Math.Cos(num9);
		outV.X = Math.Cos(num8 * 0.01745329238474369) * num10;
		outV.Y = Math.Sin(num8 * 0.01745329238474369) * num10;
	}

	public static void LerpVector2dByAlpha(Vector from, Vector to, float alpha, Vector outV, bool noLimitForXAngle = false)
	{
		double num = MathUtils.Instance.GetAngleByVector2D((IVector)(object)from);
		if (num < -90.0)
		{
			num += 360.0;
		}
		double num2 = MathUtils.Instance.GetAngleByVector2D((IVector)(object)to);
		if (num2 < -90.0)
		{
			num2 += 360.0;
		}
		double num3 = Math.Asin(from.Z) * 57.295780181884766;
		double num4 = Math.Asin(to.Z) * 57.295780181884766;
		double num5 = num2 - num;
		if (noLimitForXAngle)
		{
			if (num5 > 180.0)
			{
				num5 -= 360.0;
			}
			else if (num5 < -180.0)
			{
				num5 += 360.0;
			}
		}
		double num6 = num4 - num3;
		num5 *= (double)alpha;
		num6 *= (double)alpha;
		double num7 = num + num5;
		double num8 = (num3 + num6) * 0.01745329238474369;
		outV.Z = Math.Sin(num8);
		double num9 = Math.Cos(num8);
		outV.X = Math.Cos(num7 * 0.01745329238474369) * num9;
		outV.Y = Math.Sin(num7 * 0.01745329238474369) * num9;
	}

	protected virtual void InitBaseInfo()
	{
	}

	public EVisibilityBasedAnimTickOption GetAnimDefaultTickOption()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return DefaultVisibilityBasedAnimTickOption;
	}

	public bool StartForceDisableAnimOptimization(EForceDisableAnimOptimization reason, bool enableAutoCancel = true)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		if (ForceDisableAnimOptimizationSet.Contains(reason))
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)36, "动画优化强制关闭-重复", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
			return false;
		}
		ForceDisableAnimOptimizationSet.Add(reason);
		RefreshAnimOptimization();
		if (enableAutoCancel)
		{
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				CancelForceDisableAnimOptimization(reason);
			}), 100f, (Stat)null, (string)null, true, 1f);
		}
		return true;
	}

	public bool StartForceDisableAnimOptimization2(EForceDisableAnimOptimization reason)
	{
		if (ForceDisableAnimOptimizationSet.Contains(reason))
		{
			return false;
		}
		Log.Instance.Info((ELogModule)29, (ELogAuthor)36, "动画优化强制关闭-开始", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
		ForceDisableAnimOptimizationSet.Add(reason);
		RefreshAnimOptimization();
		return true;
	}

	public void CancelForceDisableAnimOptimization(EForceDisableAnimOptimization reason)
	{
		if (ForceDisableAnimOptimizationSet.Remove(reason))
		{
			RefreshAnimOptimization();
		}
	}

	public void RefreshAnimOptimization()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (Actor == null)
		{
			return;
		}
		bool flag = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>()?.IsInFighting ?? false;
		bool flag2 = ForceDisableAnimOptimizationSet.Count > 0;
		bool flag3 = flag2 | flag;
		TArray<UActorComponent> val = ((AActor)Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		EVisibilityBasedAnimTickOption visibilityBasedAnimTickOption = RefreshVisibilityBasedAnimTickOption(flag2, flag);
		for (int i = 0; i < val.Num(); i++)
		{
			UActorComponent val2 = val.Get(i);
			USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
			((USkinnedMeshComponent)val3).bEnableUpdateRateOptimizations = !flag3;
			HashSet<USkeletalMeshComponent>? noUpdateMeshes = NoUpdateMeshes;
			if (noUpdateMeshes != null && noUpdateMeshes.Contains(val3))
			{
				((USkinnedMeshComponent)val3).VisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)3;
			}
			else
			{
				((USkinnedMeshComponent)val3).VisibilityBasedAnimTickOption = visibilityBasedAnimTickOption;
			}
		}
	}

	public void SetNoUpdateMeshes(HashSet<USkeletalMeshComponent> meshes)
	{
		if (NoUpdateMeshes == null)
		{
			NoUpdateMeshes = new HashSet<USkeletalMeshComponent>();
		}
		else
		{
			NoUpdateMeshes.Clear();
		}
		foreach (USkeletalMeshComponent mesh in meshes)
		{
			NoUpdateMeshes.Add(mesh);
		}
		RefreshAnimOptimization();
	}

	protected EVisibilityBasedAnimTickOption RefreshVisibilityBasedAnimTickOption(bool forceDisableAnimOptimization, bool inFight)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected I4, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		EVisibilityBasedAnimTickOption val = DefaultVisibilityBasedAnimTickOption;
		if (!forceDisableAnimOptimization && !inFight)
		{
			return val;
		}
		if (inFight)
		{
			return (EVisibilityBasedAnimTickOption)0;
		}
		foreach (EForceDisableAnimOptimization item in ForceDisableAnimOptimizationSet)
		{
			val = (EVisibilityBasedAnimTickOption)(byte)Math.Min((int)val, (int)CharacterAnimOptimizationSetting.Instance.DisableAnimOptimizationTypeDefines[(int)item]);
		}
		return val;
	}

	public void UpdateLoopState(UAnimMontage montage, bool? isLoop)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (!isLoop.HasValue)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < montage.CompositeSections.Num(); i++)
		{
			FCompositeSection val = montage.CompositeSections.Get(i);
			FName sectionName = val.SectionName;
			if (sectionName.Equals(CharacterNameDefines.Instance.LOOP_SECTION))
			{
				flag = true;
				break;
			}
			sectionName = val.SectionName;
			if (sectionName.Equals(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME))
			{
				flag2 = true;
				break;
			}
		}
		if (isLoop.Value)
		{
			if (flag)
			{
				MainAnimInstance.Montage_SetNextSection(CharacterNameDefines.Instance.LOOP_SECTION, CharacterNameDefines.Instance.LOOP_SECTION, montage);
			}
			else if (flag2)
			{
				MainAnimInstance.Montage_SetNextSection(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, montage);
			}
		}
		else if (flag)
		{
			MainAnimInstance.Montage_SetNextSection(CharacterNameDefines.Instance.LOOP_SECTION, CharacterNameDefines.Instance.END_SECTION, montage);
		}
		else if (flag2)
		{
			MainAnimInstance.Montage_SetNextSection(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, CharacterNameDefines.Instance.NULL_SECTION, montage);
		}
	}

	public void StopMontageForLoopState(UAnimMontage montage, bool singleSecForceStop = true)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		TArray<FCompositeSection> compositeSections = montage.CompositeSections;
		int num = compositeSections.Num();
		bool flag = false;
		FName val;
		for (int i = 0; i < num; i++)
		{
			val = compositeSections.Get(i).SectionName;
			if (val.Equals(CharacterNameDefines.Instance.END_SECTION))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			if (singleSecForceStop)
			{
				MainAnimInstance.Montage_Stop(0.5f, montage);
			}
			else
			{
				UpdateLoopState(montage, false);
			}
			return;
		}
		val = MainAnimInstance.Montage_GetCurrentSection((UAnimMontage)null);
		if (!val.Equals(CharacterNameDefines.Instance.END_SECTION))
		{
			MainAnimInstance.Montage_JumpToSection(CharacterNameDefines.Instance.END_SECTION, montage);
		}
	}

	protected override void OnTick(float delta)
	{
		foreach (MontageManager value in MontageManagerMap.Values)
		{
			value.OnTick(delta);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseAnimationComponent baseAnimationComponent = (BaseAnimationComponent)(object)componentTemplate;
		if (baseAnimationComponent.Actor == null)
		{
			Actor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Actor), "Actor"))
		{
			return false;
		}
		if (baseAnimationComponent.Mesh == null)
		{
			Mesh = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Mesh), "Mesh"))
		{
			return false;
		}
		if (baseAnimationComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		SightTargetItemId = baseAnimationComponent.SightTargetItemId;
		if (baseAnimationComponent.SightTargetPoint == null)
		{
			SightTargetPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SightTargetPoint), "SightTargetPoint"))
		{
			return false;
		}
		if (baseAnimationComponent.SightTargetActor == null)
		{
			SightTargetActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SightTargetActor), "SightTargetActor"))
		{
			return false;
		}
		HeadBaseYaw = baseAnimationComponent.HeadBaseYaw;
		HeadBaseYawBuffer = baseAnimationComponent.HeadBaseYawBuffer;
		EnableSightDirectInternal = baseAnimationComponent.EnableSightDirectInternal;
		IgnoreMontageBlinkCurve = baseAnimationComponent.IgnoreMontageBlinkCurve;
		DisableBlink = baseAnimationComponent.DisableBlink;
		DisableHumanIk = baseAnimationComponent.DisableHumanIk;
		if (baseAnimationComponent.XAngleLimits == null)
		{
			XAngleLimits = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)XAngleLimits), "XAngleLimits"))
		{
			return false;
		}
		if (baseAnimationComponent.YAngleLimits == null)
		{
			YAngleLimits = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)YAngleLimits), "YAngleLimits"))
		{
			return false;
		}
		NoLimitForXAngle = baseAnimationComponent.NoLimitForXAngle;
		if (baseAnimationComponent.SightDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SightDirect), "SightDirect"))
		{
			return false;
		}
		if (baseAnimationComponent.LookAtBlendSpaceVector2D == null)
		{
			LookAtBlendSpaceVector2D = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LookAtBlendSpaceVector2D), "LookAtBlendSpaceVector2D"))
		{
			return false;
		}
		EnableBlendSpaceLookAtInner = baseAnimationComponent.EnableBlendSpaceLookAtInner;
		CachedHasKuroRootMotionFrame = baseAnimationComponent.CachedHasKuroRootMotionFrame;
		CachedHasKuroRootMotion = baseAnimationComponent.CachedHasKuroRootMotion;
		if (baseAnimationComponent.SightDirect2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SightDirect2), "SightDirect2"))
		{
			return false;
		}
		SightDirectIsEqual = baseAnimationComponent.SightDirectIsEqual;
		if (baseAnimationComponent.ShellAnimInstanceInternal == null)
		{
			ShellAnimInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ShellAnimInstanceInternal), "ShellAnimInstanceInternal"))
		{
			return false;
		}
		if (baseAnimationComponent.MainAnimInstanceInternal == null)
		{
			MainAnimInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MainAnimInstanceInternal), "MainAnimInstanceInternal"))
		{
			return false;
		}
		if (baseAnimationComponent.SpecialAnimInstanceInternal == null)
		{
			SpecialAnimInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SpecialAnimInstanceInternal), "SpecialAnimInstanceInternal"))
		{
			return false;
		}
		IsPlayer = baseAnimationComponent.IsPlayer;
		if (baseAnimationComponent.ForceDisableAnimOptimizationSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<EForceDisableAnimOptimization>(ForceDisableAnimOptimizationSet), "ForceDisableAnimOptimizationSet"))
		{
			return false;
		}
		DefaultVisibilityBasedAnimTickOption = baseAnimationComponent.DefaultVisibilityBasedAnimTickOption;
		if (baseAnimationComponent.MontageManagerMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MontageManagerMap), "MontageManagerMap"))
		{
			return false;
		}
		if (baseAnimationComponent.NoUpdateMeshes == null)
		{
			NoUpdateMeshes = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<USkeletalMeshComponent>(NoUpdateMeshes), "NoUpdateMeshes"))
		{
			return false;
		}
		if (baseAnimationComponent.CurMontageTimerHandle == null)
		{
			CurMontageTimerHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurMontageTimerHandle), "CurMontageTimerHandle"))
		{
			return false;
		}
		return true;
	}

	public BaseAnimationComponent()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
	}
}
