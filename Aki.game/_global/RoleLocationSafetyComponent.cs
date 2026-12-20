using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Teleport;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class RoleLocationSafetyComponent : EntityComponent, IStaticVariableResetter
{
	public const string PROFILE_KEY = "SafetyTrace";

	public const float PLANAR_LIMIT = 3200000f;

	public const float HIGHT_LIMIT = -1000000f;

	public const float TELEPORT_THREHOLD = 1000f;

	public const float TELEPORT_THREHOLD_SQUARED = 1000000f;

	public const int LOW_FREQ_TEST_INTERNAL = 1000;

	public const int LOW_FREQ_MAX_NOT_SAFETY_COUNT = 3;

	public const int MID_FREQ_TEST_INTERNAL = 1000;

	public const int MID_FREQ_MAX_NOT_SAFETY_COUNT = 2;

	public const int HIGH_FREQ_TEST_INTERNAL = 500;

	public const int HIGH_FREQ_MAX_NOT_SAFETY_COUNT = 2;

	public const int SUPER_HIGH_FREQ_TEST_INTERNAL = 250;

	public const int SUPER_HIGH_FREQ_MAX_NOT_SAFETY_COUNT = 2;

	public static int[]? disableTag;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EDetectionFrequency, int> freqEnumToLevelNum;

	private CharacterActorComponent? ActorComp;

	private CharacterUnifiedStateComponent? UnifiedComp;

	private readonly List<ITagTask> DisableTagTasks = new List<ITagTask>();

	private int DisableTagCount;

	private int DisableKey;

	private int MaxNotSafetyCount = 3;

	private int TestInterval = 1000;

	private readonly CachedSafetyLocationRecorder LastSafetyLocationRecorder = new CachedSafetyLocationRecorder();

	private readonly ConfigSafetyLocationRecorder SceneSafetyLocationRecorder = new ConfigSafetyLocationRecorder();

	private int NotSafetyCount;

	private TimerHandle? Timer;

	private readonly Vector StartLocation = Vector.Create();

	private readonly Vector EndLocation = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private bool InTeleport;

	private double NextCheckTime;

	private readonly Vector LastValidLocation = Vector.Create();

	private readonly Rotator LastValidRotator = Rotator.Create();

	private AActor? CacheHitActor;

	private UActorComponent? CacheHitComponent;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterUnifiedStateComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	static RoleLocationSafetyComponent()
	{
		disableTag = null;
		freqEnumToLevelNum = new Dictionary<EDetectionFrequency, int>
		{
			{
				(EDetectionFrequency)0,
				0
			},
			{
				(EDetectionFrequency)1,
				1
			},
			{
				(EDetectionFrequency)2,
				2
			},
			{
				(EDetectionFrequency)3,
				3
			}
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		disableTag = new int[1] { GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.坐下"] };
	}

	public static void ResetStaticDefaultValue()
	{
		disableTag = null;
	}

	private void OnStateInherit(Entity oldEntity, bool _)
	{
		RoleLocationSafetyComponent component = oldEntity.GetComponent<RoleLocationSafetyComponent>();
		if (component == null)
		{
			return;
		}
		if (MathUtils.Instance.IsValidVector((IVector)(object)component.LastValidLocation, 100000000))
		{
			LastValidLocation.DeepCopy(component.LastValidLocation);
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent component2 = oldEntity.GetComponent<CharacterActorComponent>();
			object item;
			if (component2 == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = component2.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Char", item);
			buffer[1] = ("Location", component.LastValidLocation);
			instance.Error((ELogModule)85, (ELogAuthor)6, "Safety Inherit: Invalid Location", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (MathUtils.Instance.IsValidRotator((IRotator)(object)component.LastValidRotator, 100000000))
		{
			LastValidRotator.DeepCopy(component.LastValidRotator);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			ref(string, object) reference2 = ref buffer2[0];
			CharacterActorComponent component3 = oldEntity.GetComponent<CharacterActorComponent>();
			object item2;
			if (component3 == null)
			{
				item2 = null;
			}
			else
			{
				TsBaseCharacter actor2 = component3.Actor;
				item2 = ((actor2 != null) ? ((UnrealUObject)actor2).GetName() : null);
			}
			reference2 = ("Char", item2);
			buffer2[1] = ("Rotator", component.LastValidRotator);
			instance2.Error((ELogModule)85, (ELogAuthor)6, "Safety Inherit: Invalid Rotator", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (!ActorComp.IsRoleAndCtrlByMe)
		{
			return;
		}
		SceneSafetyLocationRecorder.SafetyLocationConfigMap.Clear();
		foreach (KeyValuePair<long, LocationSafetyComponent> item3 in component.SceneSafetyLocationRecorder.SafetyLocationConfigMap)
		{
			SceneSafetyLocationRecorder.SafetyLocationConfigMap[item3.Key] = item3.Value;
		}
		component.SceneSafetyLocationRecorder.SafetyLocationConfigMap.Clear();
		UpdateSafetyTestFreq();
		LastSafetyLocationRecorder.IsSafety = false;
		if (!component.LastSafetyLocationRecorder.IsSafety)
		{
			return;
		}
		CharacterActorComponent component4 = oldEntity.GetComponent<CharacterActorComponent>();
		if (component4.DefaultHalfHeight == ActorComp.DefaultHalfHeight && component4.DefaultRadius == ActorComp.DefaultRadius)
		{
			LastSafetyLocationRecorder.IsSafety = true;
			LastSafetyLocationRecorder.SafetyLocation.DeepCopy(component.LastSafetyLocationRecorder.SafetyLocation);
		}
		else
		{
			Vector val = Vector.Create((IVector)(object)component.LastSafetyLocationRecorder.SafetyLocation);
			val.Z += (double)(ActorComp.DefaultHalfHeight - component4.DefaultHalfHeight);
			LastSafetyLocationRecorder.IsSafety = SafetyPlaceTest(val);
			if (LastSafetyLocationRecorder.IsSafety)
			{
				LastSafetyLocationRecorder.SafetyLocation.DeepCopy(val);
			}
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
		buffer3[0] = ("IsSafety", LastSafetyLocationRecorder.IsSafety);
		buffer3[1] = ("OldLocation", component.LastSafetyLocationRecorder.SafetyLocation);
		buffer3[2] = ("NewLocation", LastSafetyLocationRecorder.SafetyLocation);
		instance3.Info((ELogModule)85, (ELogAuthor)6, "Inherit LastSafety", (ReadOnlySpan<(string, object)>)buffer3);
	}

	private void OnTeleportStart(bool b)
	{
		InTeleport = true;
	}

	private void OnTeleportComplete(TeleportContext? teleportContext)
	{
		InTeleport = false;
		LastSafetyLocationRecorder.IsSafety = false;
		NotSafetyCount = 0;
	}

	private void OnElevatorMove()
	{
		LastSafetyLocationRecorder.IsSafety = false;
		NotSafetyCount = 0;
	}

	private void OnGravityDirectChanged(Vector _1, bool _2)
	{
		LastSafetyLocationRecorder.IsSafety = false;
		NotSafetyCount = 0;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		UnifiedComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.ElevatorMove, OnElevatorMove);
		EventSystem.Instance.AddWithTarget<Vector, bool>(((EntityComponent)this).Entity, EEventName.CharGravityDirectChanged, OnGravityDirectChanged);
		DisableTagCount = 0;
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component != null && disableTag != null)
		{
			int[] array = disableTag;
			foreach (int num in array)
			{
				if (component.HasTag(num))
				{
					DisableTagCount++;
				}
				DisableTagTasks.Add(component.ListenForTagAddOrRemove(num, OnDisableTagsChanged));
			}
		}
		if (MathUtils.Instance.IsValidVector((IVector)(object)ActorComp.ActorLocationProxy, 100000000))
		{
			LastValidLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? actorComp = ActorComp;
			object item;
			if (actorComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = actorComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Character", item);
			buffer[1] = ("ErrorLocation", ActorComp?.ActorLocationProxy);
			instance.Error((ELogModule)85, (ELogAuthor)6, "Safety Init: InValid Location", (ReadOnlySpan<(string, object)>)buffer);
			LastValidLocation.Set(0.0, 0.0, 0.0);
		}
		if (MathUtils.Instance.IsValidRotator((IRotator)(object)ActorComp.ActorRotationProxy, 100000000))
		{
			LastValidRotator.DeepCopy(ActorComp.ActorRotationProxy);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			ref(string, object) reference2 = ref buffer2[0];
			CharacterActorComponent? actorComp2 = ActorComp;
			object item2;
			if (actorComp2 == null)
			{
				item2 = null;
			}
			else
			{
				TsBaseCharacter actor2 = actorComp2.Actor;
				item2 = ((actor2 != null) ? ((UnrealUObject)actor2).GetName() : null);
			}
			reference2 = ("Character", item2);
			buffer2[1] = ("ErrorRotator", ActorComp?.ActorRotationProxy);
			instance2.Error((ELogModule)85, (ELogAuthor)6, "Safety Init: InValid Rotator", (ReadOnlySpan<(string, object)>)buffer2);
			LastValidRotator.Set(0f, 0f, 0f);
		}
		return true;
	}

	private void OnDisableTagsChanged(int tagId, bool tagExists)
	{
		if (tagExists)
		{
			if (DisableTagCount == 0)
			{
				DisableKey = ((EntityComponent)this).Disable("[RoleLocationSafetyComponent.OnDisableTagsChanged] 包含坐下Tag");
			}
			DisableTagCount++;
			return;
		}
		DisableTagCount--;
		if (DisableTagCount == 0)
		{
			LastSafetyLocationRecorder.IsSafety = false;
			((EntityComponent)this).Enable((int?)DisableKey, "[RoleLocationSafetyComponent.OnDisableTagsChanged] 不含坐下Tag");
		}
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, (Delegate)new Action<Entity, bool>(OnStateInherit));
		EventSystem.Instance.Remove(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart));
		EventSystem.Instance.Remove(EEventName.TeleportComplete, (Delegate)new Action<TeleportContext>(OnTeleportComplete));
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.ElevatorMove, OnElevatorMove);
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharGravityDirectChanged, (Delegate)new Action<Vector, bool>(OnGravityDirectChanged));
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
		}
		foreach (ITagTask disableTagTask in DisableTagTasks)
		{
			disableTagTask.EndTask();
		}
		DisableTagTasks.Clear();
		return true;
	}

	protected override void OnActivate()
	{
		LastSafetyLocationRecorder.SafetyLocation.DeepCopy(ActorComp.ActorLocationProxy);
		LastSafetyLocationRecorder.IsSafety = false;
	}

	protected override void OnEnable()
	{
		if (ActorComp != null && !LastSafetyLocationRecorder.IsSafety)
		{
			LastSafetyLocationRecorder.IsSafety = SafetyPlaceTest(ActorComp.ActorLocationProxy);
			if (LastSafetyLocationRecorder.IsSafety)
			{
				LastSafetyLocationRecorder.SafetyLocation.DeepCopy(ActorComp.ActorLocationProxy);
			}
		}
	}

	private bool SafetyPlaceTest(Vector location)
	{
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		if (!MathUtils.Instance.IsValidVector((IVector)(object)location, 100000000))
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)32, "当前角色坐标包含NaN", new ReadOnlySpan<(string, object)>(("location", (object)location)));
			return false;
		}
		StartLocation.DeepCopy(location);
		ActorComp.ActorUpProxy.Multiply((double)(ActorComp.DefaultHalfHeight - ActorComp.DefaultRadius), TmpVector);
		location.Addition(TmpVector, StartLocation);
		location.Subtraction(TmpVector, EndLocation);
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		actorTrace.Radius = ActorComp.DefaultRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)StartLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)EndLocation);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		if (!TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "SafetyTrace", "SafetyTrace"))
		{
			return true;
		}
		int hitCount = ((UTraceBaseElement)actorTrace).HitResult.GetHitCount();
		for (int i = 0; i < hitCount; i++)
		{
			if (!(((UTraceBaseElement)actorTrace).HitResult.Actors.Get(i).Get() is TsBaseCharacter))
			{
				float num = ((UTraceBaseElement)actorTrace).HitResult.TimeArray.Get(i);
				UKuroHitResult hitResult = ((UTraceBaseElement)actorTrace).HitResult;
				Nullable val = ((hitResult != null) ? new Nullable(hitResult.Actors.Get(i)) : ((Nullable)null));
				CacheHitActor = (val.HasValue ? TWeakObjectPtr<AActor>.op_Implicit(val.GetValueOrDefault()) : null);
				UKuroHitResult hitResult2 = ((UTraceBaseElement)actorTrace).HitResult;
				Nullable val2 = ((hitResult2 != null) ? new Nullable(hitResult2.Components.Get(i)) : ((Nullable)null));
				CacheHitComponent = (UActorComponent?)(object)(val2.HasValue ? TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val2.GetValueOrDefault()) : null);
				return (double)num > 0.99999999;
			}
		}
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (!(NextCheckTime > Time.Instance.WorldTime))
		{
			NextCheckTime = Time.Instance.WorldTime + (double)TestInterval;
			if (((EntityComponent)this).Active && ((EntityComponent)this).Valid && !InTeleport && !GameModeModel.Instance.Loading && ActorComp.IsRoleAndCtrlByMe && !PlotModel.Instance.IsInPlot && ActorComp.IsDefaultCapsule && UnifiedComp.MoveState != ECharMoveState.Swing && UnifiedComp.PositionState != ECharPositionState.Ride && ((ObjectBase)((EntityComponent)this).Entity).Id == SceneTeamModel.Instance.GetCurrentEntity?.Id)
			{
				SafetyCheckAndFix();
			}
		}
	}

	private void SafetyCheckAndFix()
	{
		if (UnifiedComp.PositionState != ECharPositionState.Ground && !SafetyHeightTest(ActorComp.ActorLocationProxy))
		{
			WorldController.Instance.RequestToNearestTeleport();
		}
		else if (SafetyPlaceTest(ActorComp.ActorLocationProxy))
		{
			if (((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>()?.GetBuffById(640003011L) == null)
			{
				if (UnifiedComp.PositionState == ECharPositionState.Ground)
				{
					LastSafetyLocationRecorder.IsSafety = true;
					LastSafetyLocationRecorder.SafetyLocation.DeepCopy(ActorComp.ActorLocationProxy);
				}
				NotSafetyCount = 0;
			}
		}
		else if (++NotSafetyCount >= MaxNotSafetyCount)
		{
			NotSafetyCount = 0;
			BackToSafetyPlace();
		}
	}

	protected override void OnAfterTick(float delta)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		if (MathUtils.Instance.IsValidVector((IVector)(object)ActorComp.ActorLocationProxy, 100000000))
		{
			LastValidLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? actorComp = ActorComp;
			object item;
			if (actorComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = actorComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Character", item);
			buffer[1] = ("ErrorLocation", ActorComp?.ActorLocationProxy);
			instance.Error((ELogModule)85, (ELogAuthor)6, "Safety: InValid Location", (ReadOnlySpan<(string, object)>)buffer);
			UniTaskExtensions.Forget<bool>(TeleportController.Instance.TeleportToPositionNoLoading(LastValidLocation.ToUeVector(false), null, "RoleLocationSafetyComponent.OnAfterTick"));
		}
		if (MathUtils.Instance.IsValidRotator((IRotator)(object)ActorComp.ActorRotationProxy, 100000000))
		{
			LastValidRotator.DeepCopy(ActorComp.ActorRotationProxy);
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		ref(string, object) reference2 = ref buffer2[0];
		CharacterActorComponent? actorComp2 = ActorComp;
		object item2;
		if (actorComp2 == null)
		{
			item2 = null;
		}
		else
		{
			TsBaseCharacter actor2 = actorComp2.Actor;
			item2 = ((actor2 != null) ? ((UnrealUObject)actor2).GetName() : null);
		}
		reference2 = ("Character", item2);
		buffer2[1] = ("ErrorRotator", ActorComp?.ActorRotationProxy);
		instance2.Error((ELogModule)85, (ELogAuthor)6, "Safety: InValid Rotator", (ReadOnlySpan<(string, object)>)buffer2);
		ActorComp.SetActorRotation(LastValidRotator.ToUeRotator(), "RoleSafetyNotValid", sweep: false);
	}

	private bool SafetyHeightTest(Vector location)
	{
		if (Math.Abs(location.X) > 3200000.0 || Math.Abs(location.Y) > 3200000.0 || location.Z < -1000000.0)
		{
			Log.Instance.Warn((ELogModule)65, (ELogAuthor)7, "超过极限区间", new ReadOnlySpan<(string, object)>(("location", (object)location)));
			return false;
		}
		return true;
	}

	private void UpdateSafetyTestFreq()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected I4, but got Unknown
		EDetectionFrequency val = (EDetectionFrequency)0;
		foreach (LocationSafetyComponent value in SceneSafetyLocationRecorder.SafetyLocationConfigMap.Values)
		{
			if (freqEnumToLevelNum.GetValueOrDefault(value.DetectionFrequency, 0) > freqEnumToLevelNum.GetValueOrDefault(val, 0))
			{
				val = value.DetectionFrequency;
			}
		}
		switch ((int)val)
		{
		case 0:
			TestInterval = 1000;
			MaxNotSafetyCount = 3;
			break;
		case 1:
			TestInterval = 1000;
			MaxNotSafetyCount = 2;
			break;
		case 2:
			TestInterval = 500;
			MaxNotSafetyCount = 2;
			break;
		case 3:
			TestInterval = 250;
			MaxNotSafetyCount = 2;
			break;
		}
	}

	public void AddSafetyLocationConfig(Entity sceneItem, LocationSafetyComponent sceneItemConfig)
	{
		Log.Instance.Info((ELogModule)65, (ELogAuthor)40, "场景实体向玩家注册安全位置信息", new ReadOnlySpan<(string, object)>(("SceneItemId", (object)((ObjectBase)sceneItem).Id)));
		SceneSafetyLocationRecorder.SafetyLocationConfigMap[((ObjectBase)sceneItem).Id] = sceneItemConfig;
		UpdateSafetyTestFreq();
	}

	public void RemoveSafetyLocationConfig(Entity sceneItem)
	{
		Log.Instance.Info((ELogModule)65, (ELogAuthor)40, "场景实体向玩家注册安全位置信息", new ReadOnlySpan<(string, object)>(("SceneItemId", (object)((ObjectBase)sceneItem).Id)));
		SceneSafetyLocationRecorder.SafetyLocationConfigMap.Remove(((ObjectBase)sceneItem).Id);
		UpdateSafetyTestFreq();
	}

	protected void BackToSafetyPlace()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("From", ActorComp.ActorLocationProxy);
		ref(string, object) reference = ref buffer[1];
		AActor? cacheHitActor = CacheHitActor;
		reference = ("HitActor", (cacheHitActor != null) ? ((UnrealUObject)cacheHitActor).GetName() : null);
		buffer[2] = ("HitComp", CacheHitComponent);
		ref(string, object) reference2 = ref buffer[3];
		AActor? cacheHitActor2 = CacheHitActor;
		reference2 = ("Transform", (cacheHitActor2 != null) ? new Nullable(cacheHitActor2.D_GetTransform()) : ((Nullable)null));
		instance.Info((ELogModule)85, (ELogAuthor)6, "BackToSafetyPlace", (ReadOnlySpan<(string, object)>)buffer);
		Vector val = null;
		if ((val = SceneSafetyLocationRecorder.GetSafetyLocation()) != null)
		{
			Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "BackToSafetyPlace Scene", new ReadOnlySpan<(string, object)>(("To", (object)val)));
			UniTaskExtensions.Forget<bool>(TeleportController.Instance.TeleportToPositionNoLoading(val.ToUeVector(false), null, "BackToSafetyPlace.Scene"));
		}
		else if (LocomotionUtils.FindSpaceForSafety(ActorComp, ActorComp.ScaledHalfHeight, ActorComp.ScaledRadius, TmpVector))
		{
			Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "BackToSafetyPlace Space", new ReadOnlySpan<(string, object)>(("To", (object)TmpVector)));
			ActorComp.SetActorLocation(TmpVector.ToUeVector(false), "BackToSafetyPlace.Space", sweep: false);
		}
		else if ((val = LastSafetyLocationRecorder.GetSafetyLocation()) != null)
		{
			Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "BackToSafetyPlace Last", new ReadOnlySpan<(string, object)>(("To", (object)val)));
			if (Vector.DistSquared(ActorComp.ActorLocationProxy, val) > 1000000.0)
			{
				UniTaskExtensions.Forget<bool>(TeleportController.Instance.TeleportToPositionNoLoading(val.ToUeVector(false), null, "BackToSafetyPlace.Last"));
			}
			else
			{
				ActorComp.SetActorLocation(val.ToUeVector(false), "BackToSafetyPlace.Last", sweep: false);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleLocationSafetyComponent roleLocationSafetyComponent = (RoleLocationSafetyComponent)(object)componentTemplate;
		if (roleLocationSafetyComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (roleLocationSafetyComponent.UnifiedComp == null)
		{
			UnifiedComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedComp), "UnifiedComp"))
		{
			return false;
		}
		if (roleLocationSafetyComponent.DisableTagTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisableTagTasks), "DisableTagTasks"))
		{
			return false;
		}
		DisableTagCount = roleLocationSafetyComponent.DisableTagCount;
		DisableKey = roleLocationSafetyComponent.DisableKey;
		MaxNotSafetyCount = roleLocationSafetyComponent.MaxNotSafetyCount;
		TestInterval = roleLocationSafetyComponent.TestInterval;
		if (roleLocationSafetyComponent.LastSafetyLocationRecorder != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastSafetyLocationRecorder), "LastSafetyLocationRecorder"))
		{
			return false;
		}
		if (roleLocationSafetyComponent.SceneSafetyLocationRecorder != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SceneSafetyLocationRecorder), "SceneSafetyLocationRecorder"))
		{
			return false;
		}
		NotSafetyCount = roleLocationSafetyComponent.NotSafetyCount;
		if (roleLocationSafetyComponent.Timer == null)
		{
			Timer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Timer), "Timer"))
		{
			return false;
		}
		if (roleLocationSafetyComponent.StartLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StartLocation), "StartLocation"))
		{
			return false;
		}
		if (roleLocationSafetyComponent.EndLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndLocation), "EndLocation"))
		{
			return false;
		}
		if (roleLocationSafetyComponent.TmpVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		InTeleport = roleLocationSafetyComponent.InTeleport;
		NextCheckTime = roleLocationSafetyComponent.NextCheckTime;
		if (roleLocationSafetyComponent.LastValidLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastValidLocation), "LastValidLocation"))
		{
			return false;
		}
		if (roleLocationSafetyComponent.LastValidRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastValidRotator), "LastValidRotator"))
		{
			return false;
		}
		if (roleLocationSafetyComponent.CacheHitActor == null)
		{
			CacheHitActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheHitActor), "CacheHitActor"))
		{
			return false;
		}
		if (roleLocationSafetyComponent.CacheHitComponent == null)
		{
			CacheHitComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheHitComponent), "CacheHitComponent"))
		{
			return false;
		}
		return true;
	}
}
