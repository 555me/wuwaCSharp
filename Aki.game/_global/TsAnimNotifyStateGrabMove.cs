using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateGrabMove.TsAnimNotifyStateGrabMove_C")]
public class TsAnimNotifyStateGrabMove : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private enum EGrabMoveState
	{
		Waiting,
		PullTargets,
		MoveSelf,
		Finished
	}

	private class GrabTargetInfo
	{
		public Entity? Entity;

		public BaseActorComponent? ActorComp;

		public CharacterMoveComponent? MoveComp;

		public readonly Vector StartLocation = Vector.Create();

		public readonly Vector RelativeOffset = Vector.Create();

		private int WhirlpoolId;

		private bool WhirlpoolOpened;

		private bool DirectMoveLogged;

		private int? CollisionDisableHandle;

		public void Init(Entity entity, BaseActorComponent actorComp, Vector mainStartLocation)
		{
			Entity = entity;
			ActorComp = actorComp;
			StartLocation.DeepCopy(actorComp.ActorLocationProxy);
			StartLocation.Subtraction(mainStartLocation, RelativeOffset);
		}

		public void BeginWhirlpool(CharacterMoveComponent? moveComp)
		{
			if (moveComp == null || !((EntityComponent)moveComp).Valid || ActorComp == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("TargetEntity", ((ObjectBase)(Entity?)).Id);
				buffer[1] = ("HasMoveComp", moveComp != null);
				buffer[2] = ("HasActorComp", ActorComp != null);
				instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] 目标Whirlpool开启失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				MoveComp = moveComp;
				WhirlpoolId = WhirlpoolPoint.GenId();
				moveComp.BeginWhirlpool(WhirlpoolId, 0.001f, StartLocation, ActorComp.ActorLocationProxy, -1f, EVelocityCurveType.None, cancelByHit: false);
				WhirlpoolOpened = true;
			}
		}

		public void DisableCollision()
		{
			if (!CollisionDisableHandle.HasValue)
			{
				BaseActorComponent? actorComp = ActorComp;
				if (actorComp != null && ((EntityComponent)actorComp).Valid)
				{
					CollisionDisableHandle = ActorComp.DisableCollision("TsAnimNotifyStateGrabMove.DisableTargetCollision");
				}
			}
		}

		public void RestoreCollision()
		{
			if (CollisionDisableHandle.HasValue)
			{
				ActorComp?.EnableCollision(CollisionDisableHandle.Value);
				CollisionDisableHandle = null;
			}
		}

		public bool UpdateWhirlpoolLocation(Vector location)
		{
			if (WhirlpoolOpened)
			{
				CharacterMoveComponent? moveComp = MoveComp;
				if (moveComp != null && ((EntityComponent)moveComp).Valid)
				{
					if (!MoveComp.GetWhirlpoolEnable() || MoveComp.GetWhirlpoolId() != WhirlpoolId)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("TargetEntity", ((ObjectBase)(Entity?)).Id);
						buffer[1] = ("SelfWhirlpoolId", WhirlpoolId);
						buffer[2] = ("CurrentWhirlpoolId", MoveComp.GetWhirlpoolId());
						buffer[3] = ("CurrentEnable", MoveComp.GetWhirlpoolEnable());
						instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] 目标Whirlpool已失效或被覆盖", (ReadOnlySpan<(string, object)>)buffer);
						WhirlpoolOpened = false;
						MoveComp = null;
						return false;
					}
					MoveComp.UpdateWhirlpoolLocation(location);
					return true;
				}
			}
			return false;
		}

		public bool TryMarkDirectMoveLogged()
		{
			if (DirectMoveLogged)
			{
				return false;
			}
			DirectMoveLogged = true;
			return true;
		}

		public void EndWhirlpool(string reason)
		{
			if (WhirlpoolOpened)
			{
				CharacterMoveComponent? moveComp = MoveComp;
				if (moveComp != null && ((EntityComponent)moveComp).Valid && MoveComp.GetWhirlpoolEnable() && MoveComp.GetWhirlpoolId() == WhirlpoolId)
				{
					MoveComp.EndWhirlpool(reason);
				}
			}
			WhirlpoolOpened = false;
			WhirlpoolId = 0;
			MoveComp = null;
		}

		public void Clear()
		{
			EndWhirlpool("TsAnimNotifyStateGrabMove.ClearTarget");
			RestoreCollision();
			Entity = null;
			ActorComp = null;
			StartLocation.Reset();
			RelativeOffset.Reset();
			DirectMoveLogged = false;
		}
	}

	private class GrabMoveParams
	{
		public Entity? OwnerEntity;

		public CharacterActorComponent? OwnerActorComp;

		public BaseMoveComponent? OwnerMoveComp;

		public BaseSkillComponent? SkillComp;

		public Entity? TargetEntity;

		public BaseActorComponent? TargetActorComp;

		public EGrabMoveState State;

		public float PullTime;

		public float PullDuration = 0.001f;

		public float MoveSelfTime;

		public float MoveSelfDuration = 0.001f;

		public float SelfBaseHeightRate;

		public float HitConfirmTime;

		public float GroupSupplementRemainTime;

		public bool MatchedBulletHit;

		public bool HasSkillTargetCache;

		public bool SelfFallingSet;

		public readonly Vector SelfStartLocation = Vector.Create();

		public readonly Vector MainTargetStartLocation = Vector.Create();

		public readonly Vector PullDirection = Vector.Create();

		public readonly HashSet<string> BulletIdSet = new HashSet<string>();

		public readonly List<GrabTargetInfo> TargetInfos = new List<GrabTargetInfo>();

		public Action<HitInformation, HitContext>? OnOwnerHit;

		public Action<ECharMoveState, ECharMoveState>? OnTargetMoveStateChanged;

		public Entity? MoveStateEventTarget;

		public void Clear()
		{
			if (OwnerEntity != null && OnOwnerHit != null && EventSystem.Instance.HasWithTarget(OwnerEntity, EEventName.CharHitLocal, OnOwnerHit))
			{
				EventSystem.Instance.RemoveWithTarget(OwnerEntity, EEventName.CharHitLocal, OnOwnerHit);
			}
			if (MoveStateEventTarget != null && OnTargetMoveStateChanged != null && EventSystem.Instance.HasWithTarget(MoveStateEventTarget, EEventName.CharOnUnifiedMoveStateChanged, OnTargetMoveStateChanged))
			{
				EventSystem.Instance.RemoveWithTarget(MoveStateEventTarget, EEventName.CharOnUnifiedMoveStateChanged, OnTargetMoveStateChanged);
			}
			foreach (GrabTargetInfo targetInfo in TargetInfos)
			{
				targetInfo.Clear();
			}
			TargetInfos.Clear();
			BulletIdSet.Clear();
			OwnerEntity = null;
			OwnerActorComp = null;
			OwnerMoveComp = null;
			SkillComp = null;
			TargetEntity = null;
			TargetActorComp = null;
			State = EGrabMoveState.Waiting;
			PullTime = 0f;
			PullDuration = 0.001f;
			MoveSelfTime = 0f;
			MoveSelfDuration = 0.001f;
			SelfBaseHeightRate = 0f;
			HitConfirmTime = 0f;
			GroupSupplementRemainTime = 0f;
			MatchedBulletHit = false;
			HasSkillTargetCache = false;
			SelfFallingSet = false;
			SelfStartLocation.Reset();
			MainTargetStartLocation.Reset();
			PullDirection.Reset();
			OnOwnerHit = null;
			OnTargetMoveStateChanged = null;
			MoveStateEventTarget = null;
		}
	}

	internal const string MOVE_REASON = "TsAnimNotifyStateGrabMove";

	internal const float MIN_CURVE_TIME = 0.001f;

	private static readonly FName HIT_CASE_SOCKET_NAME;

	private static List<EntityHandle>? QueryEntities;

	private static List<GrabMoveParams>? ParamPool;

	private static List<GrabTargetInfo>? TargetInfoPool;

	private static Dictionary<int, GrabMoveParams>? ParamMap;

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Vector TmpVector3 = Vector.Create();

	private readonly Vector TmpVector4 = Vector.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Rotator TmpRotator = Rotator.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateGrabMove.TsAnimNotifyStateGrabMove_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_可抓取Tag;

	private FGameplayTagContainer? _可抓取Tag;

	private static int __PropertyOffset_监听子弹Id列表;

	private TArray<string>? _监听子弹Id列表;

	private static int __PropertyOffset_命中后状态确认时间;

	private static int __PropertyOffset_运动曲线;

	private static int __PropertyOffset_目标停留距离;

	private static int __PropertyOffset_抓取忽略双方半径;

	private static int __PropertyOffset_目标拉取期望时间;

	private static int __PropertyOffset_目标拉取最长时间;

	private static int __PropertyOffset_群体抓取;

	private static int __PropertyOffset_群体搜索半径;

	private static int __PropertyOffset_群体最大抓取数量;

	private static int __PropertyOffset_群体补抓窗口时间;

	private static int __PropertyOffset_群体保持相对布局;

	private static int __PropertyOffset_群体最大散布半径;

	private static int __PropertyOffset_启用自身靠近;

	private static int __PropertyOffset_启用空中运动曲线;

	private static int __PropertyOffset_空中运动曲线;

	private static int __PropertyOffset_空中运动高度;

	private static int __PropertyOffset_锁点前保留距离;

	private static int __PropertyOffset_自身靠近忽略双方半径;

	private static int __PropertyOffset_自身靠近期望时间;

	private static int __PropertyOffset_自身靠近最长时间;

	private static int __PropertyOffset_自身高度偏移;

	private static int __PropertyOffset_自身最低落点高度;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FGameplayTagContainer 可抓取Tag
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _可抓取Tag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_可抓取Tag, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_可抓取Tag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_可抓取Tag, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> 监听子弹Id列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _监听子弹Id列表 ?? (_监听子弹Id列表 = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_监听子弹Id列表, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(监听子弹Id列表, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 命中后状态确认时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中后状态确认时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中后状态确认时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCurveFloat? 运动曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_运动曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_运动曲线), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 目标停留距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标停留距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标停留距离) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 抓取忽略双方半径
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_抓取忽略双方半径);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_抓取忽略双方半径) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 目标拉取期望时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标拉取期望时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标拉取期望时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 目标拉取最长时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标拉取最长时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标拉取最长时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 群体抓取
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体抓取);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体抓取) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 群体搜索半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体搜索半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体搜索半径) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 群体最大抓取数量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体最大抓取数量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体最大抓取数量) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 群体补抓窗口时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体补抓窗口时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体补抓窗口时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 群体保持相对布局
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体保持相对布局);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体保持相对布局) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 群体最大散布半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体最大散布半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_群体最大散布半径) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 启用自身靠近
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用自身靠近);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用自身靠近) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 启用空中运动曲线
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用空中运动曲线);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用空中运动曲线) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCurveFloat? 空中运动曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_空中运动曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_空中运动曲线), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 空中运动高度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_空中运动高度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_空中运动高度) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 锁点前保留距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁点前保留距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁点前保留距离) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 自身靠近忽略双方半径
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_自身靠近忽略双方半径);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_自身靠近忽略双方半径) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 自身靠近期望时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自身靠近期望时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自身靠近期望时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 自身靠近最长时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自身靠近最长时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自身靠近最长时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 自身高度偏移
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自身高度偏移);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自身高度偏移) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 自身最低落点高度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自身最低落点高度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自身最低落点高度) = value;
		}
	}

	static TsAnimNotifyStateGrabMove()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		HIT_CASE_SOCKET_NAME = new FName("HitCase");
		QueryEntities = null;
		ParamPool = null;
		TargetInfoPool = null;
		ParamMap = null;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		QueryEntities = new List<EntityHandle>();
		ParamPool = new List<GrabMoveParams>();
		TargetInfoPool = new List<GrabTargetInfo>();
		ParamMap = new Dictionary<int, GrabMoveParams>();
	}

	public static void ResetStaticDefaultValue()
	{
		QueryEntities = null;
		ParamPool = null;
		TargetInfoPool = null;
		ParamMap = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateGrabMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (!(val is TsBaseCharacter { CharacterActorComponent: var characterActorComponent } tsBaseCharacter))
		{
			Log instance = Log.Instance;
			(string, object) reference = ("OwnerName", (val != null) ? ((UnrealUObject)val).GetName() : null);
			instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] Begin失败，Owner不是TsBaseCharacter", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		Entity val2 = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		if (val2 == null || !((ObjectBase)val2).Valid)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("OwnerName", ((UnrealUObject)tsBaseCharacter).GetName());
			buffer[1] = ("EntityId", tsBaseCharacter.EntityId);
			instance2.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] Begin失败，Owner没有有效Entity", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (ParamMap.TryGetValue(tsBaseCharacter.EntityId, out GrabMoveParams value))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("OwnerEntity", tsBaseCharacter.EntityId);
			buffer2[1] = ("OldState", GetStateName(value.State));
			instance3.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] Begin时发现旧上下文，先释放", (ReadOnlySpan<(string, object)>)buffer2);
			ParamMap.Remove(tsBaseCharacter.EntityId);
			ReleaseParam(value);
		}
		BaseSkillComponent component = val2.GetComponent<BaseSkillComponent>();
		CharacterActorComponent characterActorComponent2 = tsBaseCharacter.CharacterActorComponent;
		BaseMoveComponent component2 = val2.GetComponent<BaseMoveComponent>();
		if (characterActorComponent2 == null || component2 == null)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("OwnerEntity", ((ObjectBase)val2).Id);
			buffer3[1] = ("HasActorComp", characterActorComponent2 != null);
			buffer3[2] = ("HasMoveComp", component2 != null);
			instance4.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] Begin失败，施法者组件缺失", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		GrabMoveParams grabMoveParams = AllocParam();
		grabMoveParams.OwnerEntity = val2;
		grabMoveParams.OwnerActorComp = characterActorComponent2;
		grabMoveParams.OwnerMoveComp = component2;
		grabMoveParams.SkillComp = component;
		grabMoveParams.SelfStartLocation.DeepCopy(characterActorComponent2.ActorLocationProxy);
		InitBulletIdSet(grabMoveParams);
		RefreshTarget(grabMoveParams);
		BindOwnerHitEvent(grabMoveParams);
		ParamMap[tsBaseCharacter.EntityId] = grabMoveParams;
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateGrabMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, frameDeltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = frameDeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		if (!(((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		if (!ParamMap.TryGetValue(tsBaseCharacter.EntityId, out GrabMoveParams value))
		{
			return false;
		}
		string invalidParamReason = GetInvalidParamReason(value);
		if (invalidParamReason != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("OwnerEntity", tsBaseCharacter.EntityId);
			buffer[1] = ("Reason", invalidParamReason);
			buffer[2] = ("State", GetStateName(value.State));
			buffer[3] = ("TargetEntity", ((ObjectBase)(value.TargetEntity?)).Id);
			buffer[4] = ("HasOwnerActorComp", value.OwnerActorComp != null);
			buffer[5] = ("HasOwnerMoveComp", value.OwnerMoveComp != null);
			buffer[6] = ("HasTargetActorComp", value.TargetActorComp != null);
			instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] Tick上下文失效，释放", (ReadOnlySpan<(string, object)>)buffer);
			ParamMap.Remove(tsBaseCharacter.EntityId);
			ReleaseParam(value);
			return false;
		}
		switch (value.State)
		{
		case EGrabMoveState.Waiting:
			TickWaiting(value, frameDeltaTime);
			break;
		case EGrabMoveState.PullTargets:
			TickPullTargets(value, frameDeltaTime);
			break;
		case EGrabMoveState.MoveSelf:
			TickMoveSelf(value, frameDeltaTime);
			break;
		}
		if (value.State == EGrabMoveState.Finished)
		{
			ParamMap.Remove(tsBaseCharacter.EntityId);
			ReleaseParam(value);
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateGrabMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		if (!(((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		if (ParamMap.TryGetValue(tsBaseCharacter.EntityId, out GrabMoveParams value))
		{
			ParamMap.Remove(tsBaseCharacter.EntityId);
			ReleaseParam(value);
		}
		return true;
	}

	private void TickWaiting(GrabMoveParams grabParams, float deltaTime)
	{
		if (!grabParams.MatchedBulletHit)
		{
			RefreshTarget(grabParams);
		}
		else if (CheckTargetGrabbable(grabParams.TargetEntity, "TickWaiting即时判定"))
		{
			StartPullTargets(grabParams);
		}
		else
		{
			if (!(grabParams.HitConfirmTime > 0f))
			{
				return;
			}
			grabParams.HitConfirmTime -= deltaTime;
			if (grabParams.HitConfirmTime <= 0f)
			{
				if (CheckTargetGrabbable(grabParams.TargetEntity, "HitConfirm结束判定"))
				{
					StartPullTargets(grabParams);
				}
				else
				{
					StartMoveSelf(grabParams);
				}
			}
		}
	}

	private void TickPullTargets(GrabMoveParams grabParams, float deltaTime)
	{
		if (grabParams.TargetInfos.Count == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("OwnerEntity", ((ObjectBase)(grabParams.OwnerEntity?)).Id);
			buffer[1] = ("MainTarget", ((ObjectBase)(grabParams.TargetEntity?)).Id);
			instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] 拉目标阶段目标列表为空，结束", (ReadOnlySpan<(string, object)>)buffer);
			grabParams.State = EGrabMoveState.Finished;
			return;
		}
		grabParams.PullTime += deltaTime;
		TickGroupSupplementCollect(grabParams, deltaTime);
		float timeRate = GetTimeRate(grabParams.PullTime, grabParams.PullDuration);
		float curveRate = GetCurveRate(运动曲线, timeRate);
		bool flag = timeRate >= 1f;
		foreach (GrabTargetInfo targetInfo in grabParams.TargetInfos)
		{
			Entity? entity = targetInfo.Entity;
			if (entity == null || !((ObjectBase)entity).Valid || targetInfo.ActorComp == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("TargetEntity", ((ObjectBase)(targetInfo.Entity?)).Id);
				buffer2[1] = ("HasActorComp", targetInfo.ActorComp != null);
				instance2.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] 拉目标Tick跳过无效目标", (ReadOnlySpan<(string, object)>)buffer2);
				continue;
			}
			GetTargetAimLocation(grabParams, targetInfo, TmpVector);
			CalcCurveLocation(targetInfo.StartLocation, TmpVector, curveRate, TmpVector2);
			if (targetInfo.UpdateWhirlpoolLocation(TmpVector2))
			{
				if (flag)
				{
					FinishPullTarget(targetInfo, TmpVector2);
				}
				continue;
			}
			TmpVector2.Subtraction(targetInfo.ActorComp.ActorLocationProxy, TmpVector3);
			if (targetInfo.TryMarkDirectMoveLogged())
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("TargetEntity", ((ObjectBase)targetInfo.Entity).Id);
				buffer3[1] = ("AimLocation", ((object)TmpVector).ToString());
				buffer3[2] = ("CurveLocation", ((object)TmpVector2).ToString());
				buffer3[3] = ("Offset", ((object)TmpVector3).ToString());
				instance3.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] Whirlpool不可用，使用直接位移拉目标", (ReadOnlySpan<(string, object)>)buffer3);
			}
			MoveActor(targetInfo.ActorComp, TmpVector3, deltaTime, "TsAnimNotifyStateGrabMove.PullTarget");
			if (flag)
			{
				targetInfo.RestoreCollision();
			}
		}
		if (flag)
		{
			grabParams.State = EGrabMoveState.Finished;
		}
	}

	private void FinishPullTarget(GrabTargetInfo targetInfo, Vector finishLocation)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		targetInfo.ActorComp?.SetActorLocation(finishLocation.ToUeVector(false), "TsAnimNotifyStateGrabMove.PullTargetFinish");
		targetInfo.EndWhirlpool("TsAnimNotifyStateGrabMove.PullTargetFinished");
		targetInfo.RestoreCollision();
	}

	private void TickMoveSelf(GrabMoveParams grabParams, float deltaTime)
	{
		if (grabParams.TargetActorComp == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("OwnerEntity", ((ObjectBase)(grabParams.OwnerEntity?)).Id);
			buffer[1] = ("TargetEntity", ((ObjectBase)(grabParams.TargetEntity?)).Id);
			instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] 自身靠近阶段目标组件丢失，结束", (ReadOnlySpan<(string, object)>)buffer);
			grabParams.State = EGrabMoveState.Finished;
			return;
		}
		grabParams.MoveSelfTime += deltaTime;
		float totalTime = Math.Max(grabParams.MoveSelfDuration, 0.001f);
		float timeRate = GetTimeRate(grabParams.MoveSelfTime, totalTime);
		float curveRate = GetCurveRate(运动曲线, timeRate);
		GetSelfAimLocation(grabParams, TmpVector);
		CalcSelfMoveLocation(grabParams, TmpVector, curveRate, timeRate, TmpVector2);
		ApplySelfAirMoveHeight(grabParams, timeRate, TmpVector2);
		TmpVector2.Subtraction(grabParams.OwnerActorComp.ActorLocationProxy, TmpVector3);
		grabParams.OwnerMoveComp.MoveCharacter(TmpVector3, deltaTime, "TsAnimNotifyStateGrabMove.MoveSelf");
		FaceTarget(grabParams, "TsAnimNotifyStateGrabMove.MoveSelfFacing");
		if (timeRate >= 1f)
		{
			grabParams.State = EGrabMoveState.Finished;
		}
	}

	private void StartPullTargets(GrabMoveParams grabParams)
	{
		string invalidParamReason = GetInvalidParamReason(grabParams, true);
		if (grabParams.State != EGrabMoveState.Waiting || invalidParamReason != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("OwnerEntity", ((ObjectBase)(grabParams.OwnerEntity?)).Id);
			buffer[1] = ("Reason", invalidParamReason);
			buffer[2] = ("State", GetStateName(grabParams.State));
			buffer[3] = ("TargetEntity", ((ObjectBase)(grabParams.TargetEntity?)).Id);
			buffer[4] = ("HasTargetActorComp", grabParams.TargetActorComp != null);
			instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] StartPullTargets失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			grabParams.State = EGrabMoveState.PullTargets;
			grabParams.PullTime = 0f;
			float groupSupplementTime = (grabParams.GroupSupplementRemainTime = (IsGroupSearchEnabled() ? GetGroupSupplementCollectTime() : 0f));
			grabParams.MainTargetStartLocation.DeepCopy(grabParams.TargetActorComp.ActorLocationProxy);
			GetPlanarDirection(grabParams.OwnerActorComp.ActorLocationProxy, grabParams.MainTargetStartLocation, grabParams.OwnerActorComp, grabParams.PullDirection);
			CollectPullTargets(grabParams);
			UpdatePullDuration(grabParams, groupSupplementTime);
		}
	}

	private void StartMoveSelf(GrabMoveParams grabParams)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		if (!启用自身靠近)
		{
			grabParams.State = EGrabMoveState.Finished;
			return;
		}
		string invalidParamReason = GetInvalidParamReason(grabParams, true);
		if (grabParams.State != EGrabMoveState.Waiting || invalidParamReason != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("OwnerEntity", ((ObjectBase)(grabParams.OwnerEntity?)).Id);
			buffer[1] = ("Reason", invalidParamReason);
			buffer[2] = ("State", GetStateName(grabParams.State));
			buffer[3] = ("TargetEntity", ((ObjectBase)(grabParams.TargetEntity?)).Id);
			buffer[4] = ("HasTargetActorComp", grabParams.TargetActorComp != null);
			instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] StartMoveSelf失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		grabParams.State = EGrabMoveState.MoveSelf;
		grabParams.MoveSelfTime = 0f;
		grabParams.SelfBaseHeightRate = 0f;
		grabParams.SelfStartLocation.DeepCopy(grabParams.OwnerActorComp.ActorLocationProxy);
		UpdateMoveSelfDuration(grabParams);
		if (!grabParams.SelfFallingSet)
		{
			grabParams.OwnerActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				Context = "[TsAnimNotifyStateGrabMove.StartMoveSelf]"
			});
			grabParams.SelfFallingSet = true;
		}
	}

	private void CollectPullTargets(GrabMoveParams grabParams)
	{
		grabParams.TargetInfos.Clear();
		AddPullTarget(grabParams, grabParams.TargetEntity, grabParams.TargetActorComp);
		if (!IsGroupSearchEnabled())
		{
			return;
		}
		List<EntityHandle> queryEntities = QueryEntities;
		queryEntities.Clear();
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(grabParams.MainTargetStartLocation, 群体搜索半径, (EEntityTypeQuery)496, queryEntities);
		int groupMaxCount = GetGroupMaxCount();
		foreach (EntityHandle item in queryEntities)
		{
			if (grabParams.TargetInfos.Count >= groupMaxCount)
			{
				break;
			}
			WorldEntity entity = item.Entity;
			if (item.Valid && entity != null && ((ObjectBase)entity).Valid && (object)entity != grabParams.OwnerEntity && (object)entity != grabParams.TargetEntity)
			{
				BaseActorComponent component = ((Entity)entity).GetComponent<BaseActorComponent>();
				if (component != null && CheckTargetGrabbable((Entity?)(object)entity))
				{
					AddPullTarget(grabParams, (Entity)(object)entity, component);
				}
			}
		}
	}

	private void TickGroupSupplementCollect(GrabMoveParams grabParams, float deltaTime)
	{
		if (grabParams.GroupSupplementRemainTime <= 0f || !IsGroupSearchEnabled())
		{
			return;
		}
		grabParams.GroupSupplementRemainTime -= deltaTime;
		int groupMaxCount = GetGroupMaxCount();
		if (grabParams.TargetInfos.Count >= groupMaxCount)
		{
			grabParams.GroupSupplementRemainTime = 0f;
			return;
		}
		List<EntityHandle> queryEntities = QueryEntities;
		queryEntities.Clear();
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(grabParams.MainTargetStartLocation, 群体搜索半径, (EEntityTypeQuery)496, queryEntities);
		foreach (EntityHandle item in queryEntities)
		{
			if (grabParams.TargetInfos.Count >= groupMaxCount)
			{
				grabParams.GroupSupplementRemainTime = 0f;
				break;
			}
			WorldEntity entity = item.Entity;
			if (item.Valid && entity != null && ((ObjectBase)entity).Valid && (object)entity != grabParams.OwnerEntity && (object)entity != grabParams.TargetEntity && !IsEntityInPullTargetList(grabParams, (Entity)(object)entity))
			{
				BaseActorComponent component = ((Entity)entity).GetComponent<BaseActorComponent>();
				if (component != null && CheckTargetGrabbable((Entity?)(object)entity))
				{
					AddPullTarget(grabParams, (Entity)(object)entity, component);
				}
			}
		}
	}

	private bool IsGroupSearchEnabled()
	{
		if (群体抓取 && 群体搜索半径 > 0f)
		{
			return 群体最大抓取数量 != 1f;
		}
		return false;
	}

	private int GetGroupMaxCount()
	{
		if (!(群体最大抓取数量 <= 0f))
		{
			return Math.Max(1, (int)Math.Ceiling(群体最大抓取数量));
		}
		return int.MaxValue;
	}

	private float GetGroupSupplementCollectTime()
	{
		return Math.Max(0f, 群体补抓窗口时间);
	}

	private bool IsEntityInPullTargetList(GrabMoveParams grabParams, Entity entity)
	{
		foreach (GrabTargetInfo targetInfo in grabParams.TargetInfos)
		{
			if (targetInfo.Entity == entity)
			{
				return true;
			}
		}
		return false;
	}

	private void AddPullTarget(GrabMoveParams grabParams, Entity entity, BaseActorComponent actorComp)
	{
		GrabTargetInfo grabTargetInfo = AllocTargetInfo();
		grabTargetInfo.Init(entity, actorComp, grabParams.MainTargetStartLocation);
		grabTargetInfo.DisableCollision();
		grabTargetInfo.BeginWhirlpool(entity.GetComponent<CharacterMoveComponent>());
		grabParams.TargetInfos.Add(grabTargetInfo);
	}

	private bool RefreshTarget(GrabMoveParams grabParams)
	{
		if (grabParams.MatchedBulletHit)
		{
			Entity? targetEntity = grabParams.TargetEntity;
			if (targetEntity != null && ((ObjectBase)targetEntity).Valid)
			{
				return grabParams.TargetActorComp != null;
			}
			return false;
		}
		WorldEntity worldEntity = grabParams.SkillComp?.GetSkillTargetForAns()?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid || (object)worldEntity == grabParams.OwnerEntity)
		{
			ClearTargetCache(grabParams);
			return false;
		}
		return SetTarget(grabParams, (Entity)(object)worldEntity, isSkillTarget: true);
	}

	private bool SetTarget(GrabMoveParams grabParams, Entity targetEntity, bool isSkillTarget)
	{
		if (grabParams.TargetEntity == targetEntity)
		{
			BaseActorComponent? targetActorComp = grabParams.TargetActorComp;
			if (targetActorComp != null && ((EntityComponent)targetActorComp).Valid)
			{
				grabParams.HasSkillTargetCache |= isSkillTarget;
				return true;
			}
		}
		BaseActorComponent component = targetEntity.GetComponent<BaseActorComponent>();
		BaseTagComponent component2 = targetEntity.GetComponent<BaseTagComponent>();
		if (component == null || component2 == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("TargetEntity", ((ObjectBase)targetEntity).Id);
			buffer[1] = ("HasActorComp", component != null);
			buffer[2] = ("HasTagComp", component2 != null);
			buffer[3] = ("IsSkillTarget", isSkillTarget);
			instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] 设置目标失败：组件缺失", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		grabParams.TargetEntity = targetEntity;
		grabParams.TargetActorComp = component;
		grabParams.HasSkillTargetCache = isSkillTarget;
		return true;
	}

	private void ClearTargetCache(GrabMoveParams grabParams)
	{
		grabParams.TargetEntity = null;
		grabParams.TargetActorComp = null;
		grabParams.HasSkillTargetCache = false;
	}

	private void UpdatePullDuration(GrabMoveParams grabParams, float groupSupplementTime)
	{
		float val = Math.Max(目标拉取期望时间, 0.001f);
		float val2 = Math.Max(目标拉取最长时间, 0.001f);
		float val3 = Math.Max(0f, groupSupplementTime);
		grabParams.PullDuration = Math.Min(Math.Max(val, val3), val2);
	}

	private void UpdateMoveSelfDuration(GrabMoveParams grabParams)
	{
		float val = Math.Max(自身靠近期望时间, 0.001f);
		float val2 = Math.Max(自身靠近最长时间, 0.001f);
		grabParams.MoveSelfDuration = Math.Min(val, val2);
	}

	private void GetTargetAimLocation(GrabMoveParams grabParams, GrabTargetInfo targetInfo, Vector @out)
	{
		@out.DeepCopy(grabParams.OwnerActorComp.ActorLocationProxy);
		float targetStayDistance = GetTargetStayDistance(grabParams, targetInfo);
		grabParams.PullDirection.Multiply((double)targetStayDistance, TmpVector4);
		@out.AdditionEqual(TmpVector4);
		ApplyTargetPullHeight(grabParams, targetInfo, @out);
		if (群体抓取 && 群体保持相对布局 && targetInfo.Entity != grabParams.TargetEntity)
		{
			TmpVector4.DeepCopy(targetInfo.RelativeOffset);
			ClampMoveOffset(TmpVector4, 群体最大散布半径);
			@out.AdditionEqual(TmpVector4);
		}
	}

	private void ApplyTargetPullHeight(GrabMoveParams grabParams, GrabTargetInfo targetInfo, Vector @out)
	{
		GetGravityUp(grabParams.OwnerMoveComp, TmpVector4);
		if (!TmpVector4.Normalize(9.99999993922529E-09))
		{
			TmpVector4.DeepCopy(Vector.UpVectorProxy);
		}
		Vector val = ((群体抓取 && 群体保持相对布局 && targetInfo.Entity != grabParams.TargetEntity) ? grabParams.MainTargetStartLocation : targetInfo.StartLocation);
		double num = Vector.DotProduct(@out, TmpVector4);
		double num2 = Vector.DotProduct(val, TmpVector4);
		TmpVector4.MultiplyEqual(num2 - num);
		@out.AdditionEqual(TmpVector4);
	}

	private void GetSelfAimLocation(GrabMoveParams grabParams, Vector @out)
	{
		GetSkillTargetSocketAimLocation(grabParams, @out);
	}

	private void GetSkillTargetSocketAimLocation(GrabMoveParams grabParams, Vector @out)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (grabParams.TargetActorComp?.Owner is TsBaseCharacter tsBaseCharacter)
		{
			USkeletalMeshComponent mesh = ((ACharacter)tsBaseCharacter).Mesh;
			if (mesh != null && ((UnrealObject)mesh).IsValid())
			{
				string skillSocketName = (((object)grabParams.SkillComp?.SkillTarget?.Entity != grabParams.TargetEntity) ? "" : grabParams.SkillComp?.SkillTargetSocket);
				Nullable validSelfAimSocket = GetValidSelfAimSocket(((ACharacter)tsBaseCharacter).Mesh, skillSocketName);
				if (validSelfAimSocket.HasValue)
				{
					FVectorDouble val = ((USceneComponent)((ACharacter)tsBaseCharacter).Mesh).D_GetSocketLocation(validSelfAimSocket.Value);
					@out.FromUeVector(ref val);
					ApplySelfLockPointStayDistance(grabParams, @out);
					ApplySelfAimHeight(grabParams, @out);
					return;
				}
			}
		}
		@out.DeepCopy(grabParams.TargetActorComp.ActorLocationProxy);
		ApplySelfLockPointStayDistance(grabParams, @out);
		ApplySelfAimHeight(grabParams, @out);
	}

	private Nullable GetValidSelfAimSocket(USkeletalMeshComponent mesh, string? skillSocketName)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicFName = FNameUtil.GetDynamicFName(skillSocketName);
		if (dynamicFName.HasValue && ((USceneComponent)mesh).DoesSocketExist(dynamicFName.Value))
		{
			return dynamicFName.Value;
		}
		if (((USceneComponent)mesh).DoesSocketExist(HIT_CASE_SOCKET_NAME))
		{
			return HIT_CASE_SOCKET_NAME;
		}
		return null;
	}

	private void ApplySelfLockPointStayDistance(GrabMoveParams grabParams, Vector @out)
	{
		float selfStayDistance = GetSelfStayDistance(grabParams);
		if (!((double)selfStayDistance <= 0.0001))
		{
			GetPlanarDirection(grabParams.SelfStartLocation, @out, grabParams.OwnerActorComp, TmpVector4);
			TmpVector4.MultiplyEqual((double)(0f - selfStayDistance));
			@out.AdditionEqual(TmpVector4);
		}
	}

	private void ApplySelfAimHeight(GrabMoveParams grabParams, Vector @out)
	{
		if (grabParams.TargetActorComp != null)
		{
			GetGravityUp(grabParams.OwnerMoveComp, TmpVector4);
			if (!TmpVector4.Normalize(9.99999993922529E-09))
			{
				TmpVector4.DeepCopy(Vector.UpVectorProxy);
			}
			double num = Vector.DotProduct(@out, TmpVector4);
			double val = GetTargetFloorHeight(grabParams.TargetActorComp, TmpVector4) + (double)Math.Max(0f, 自身最低落点高度);
			double num2 = Math.Max(num + (double)自身高度偏移, val);
			TmpVector4.MultiplyEqual(num2 - num);
			@out.AdditionEqual(TmpVector4);
		}
	}

	private void ApplySelfAirMoveHeight(GrabMoveParams grabParams, float timeRate, Vector @out)
	{
		if (IsSelfAirMoveEnabled())
		{
			GetGravityUp(grabParams.OwnerMoveComp, TmpVector4);
			if (!TmpVector4.Normalize(9.99999993922529E-09))
			{
				TmpVector4.DeepCopy(Vector.UpVectorProxy);
			}
			TmpVector4.MultiplyEqual((double)(GetSelfAirMoveRate(timeRate) * 空中运动高度));
			@out.AdditionEqual(TmpVector4);
		}
	}

	private bool IsSelfAirMoveEnabled()
	{
		if (启用空中运动曲线)
		{
			return (double)Math.Abs(空中运动高度) > 0.0001;
		}
		return false;
	}

	private float GetSelfAirMoveRate(float timeRate)
	{
		UCurveFloat? val = 空中运动曲线;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			return 空中运动曲线.GetFloatValue(timeRate);
		}
		return (float)Math.Sin(Math.PI * (double)timeRate);
	}

	private float GetTargetStayDistance(GrabMoveParams grabParams, GrabTargetInfo targetInfo)
	{
		if (抓取忽略双方半径)
		{
			return 目标停留距离;
		}
		return 目标停留距离 + (grabParams.OwnerActorComp?.ScaledRadius ?? 0f) + (targetInfo.ActorComp?.ScaledRadius ?? 0f);
	}

	private float GetSelfStayDistance(GrabMoveParams grabParams)
	{
		float num = Math.Max(0f, 锁点前保留距离);
		if (自身靠近忽略双方半径)
		{
			return num;
		}
		return num + (grabParams.OwnerActorComp?.ScaledRadius ?? 0f) + (grabParams.TargetActorComp?.ScaledRadius ?? 0f);
	}

	private double GetTargetFloorHeight(BaseActorComponent actorComp, Vector gravityUp)
	{
		if (actorComp is CharacterActorComponent characterActorComponent)
		{
			return Vector.DotProduct(characterActorComponent.FloorLocation, gravityUp);
		}
		return Vector.DotProduct(actorComp.ActorLocationProxy, gravityUp) - (double)GetTargetScaledHalfHeight(actorComp);
	}

	private float GetTargetScaledHalfHeight(BaseActorComponent actorComp)
	{
		if ((double)actorComp.ScaledHalfHeight > 0.0001)
		{
			return actorComp.ScaledHalfHeight;
		}
		UCapsuleComponent val = ((actorComp is CharacterActorComponent characterActorComponent) ? ((ACharacter)characterActorComponent.Actor).CapsuleComponent : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return 0f;
		}
		return val.GetScaledCapsuleHalfHeight();
	}

	private void FaceTarget(GrabMoveParams grabParams, string reason)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent? targetActorComp = grabParams.TargetActorComp;
		if (targetActorComp != null && ((EntityComponent)targetActorComp).Valid)
		{
			grabParams.TargetActorComp.ActorLocationProxy.Subtraction(grabParams.OwnerActorComp.ActorLocationProxy, TmpVector);
			if (!(TmpVector.SizeSquared() <= 1E-08))
			{
				MathUtils.Instance.LookRotationUpFirst(TmpVector, grabParams.OwnerMoveComp?.GravityUp ?? Vector.UpVectorProxy, (object)TmpQuat);
				TmpQuat.Rotator(TmpRotator);
				grabParams.OwnerActorComp.SetActorRotation(TmpRotator.ToUeRotator(), reason, sweep: false);
			}
		}
	}

	private void MoveActor(BaseActorComponent actorComp, Vector offset, float deltaTime, string reason)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		BaseMoveComponent moveComp = actorComp.MoveComp;
		if (moveComp != null)
		{
			moveComp.MoveCharacter(offset, deltaTime, reason);
			return;
		}
		TmpVector.DeepCopy(actorComp.ActorLocationProxy);
		TmpVector.AdditionEqual(offset);
		actorComp.SetActorLocation(TmpVector.ToUeVector(false), reason);
	}

	private void CalcCurveLocation(Vector start, Vector target, float rate, Vector @out)
	{
		target.Subtraction(start, @out);
		@out.MultiplyEqual((double)rate);
		@out.AdditionEqual(start);
	}

	private void CalcSelfMoveLocation(GrabMoveParams grabParams, Vector target, float planarRate, float timeRate, Vector @out)
	{
		GetGravityUp(grabParams.OwnerMoveComp, TmpVector4);
		if (!TmpVector4.Normalize(9.99999993922529E-09))
		{
			TmpVector4.DeepCopy(Vector.UpVectorProxy);
		}
		float val = ((timeRate >= 1f) ? 1f : Math.Min(Math.Max(planarRate, 0f), 1f));
		grabParams.SelfBaseHeightRate = Math.Max(grabParams.SelfBaseHeightRate, val);
		target.Subtraction(grabParams.SelfStartLocation, @out);
		TmpVector4.Multiply(Vector.DotProduct(@out, TmpVector4), TmpVector3);
		@out.SubtractionEqual(TmpVector3);
		@out.MultiplyEqual((double)planarRate);
		@out.AdditionEqual(grabParams.SelfStartLocation);
		TmpVector3.MultiplyEqual((double)grabParams.SelfBaseHeightRate);
		@out.AdditionEqual(TmpVector3);
	}

	private void GetPlanarDirection(Vector from, Vector to, BaseActorComponent? actorComp, Vector @out)
	{
		to.Subtraction(from, @out);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(actorComp, @out);
		if (!@out.Normalize(9.99999993922529E-09))
		{
			@out.DeepCopy(actorComp?.ActorForwardProxy ?? Vector.ForwardVectorProxy);
			GravityUtils.Instance.ConvertToPlanarVectorForActor(actorComp, @out);
			if (!@out.Normalize(9.99999993922529E-09))
			{
				@out.DeepCopy(Vector.ForwardVectorProxy);
			}
		}
	}

	private void GetGravityUp(BaseMoveComponent? moveComp, Vector @out)
	{
		@out.DeepCopy(moveComp?.GravityUp ?? Vector.UpVectorProxy);
	}

	private void ClampMoveOffset(Vector offset, float maxSize)
	{
		if (maxSize <= 0f)
		{
			offset.Reset();
			return;
		}
		double num = offset.Size();
		if (num > (double)maxSize && num > 0.0001)
		{
			offset.MultiplyEqual((double)maxSize / num);
		}
	}

	private float GetTimeRate(float nowTime, float totalTime)
	{
		if (totalTime <= 0.001f)
		{
			return 1f;
		}
		return Math.Min(Math.Max(nowTime / totalTime, 0f), 1f);
	}

	private float GetCurveRate(UCurveFloat? curve, float timeRate)
	{
		if (curve == null || !((UnrealObject)curve).IsValid())
		{
			return timeRate;
		}
		return curve.GetFloatValue(timeRate);
	}

	private bool CheckTargetGrabbable(Entity? entity, string? stage = null)
	{
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			if (stage != null)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] 可抓取判定失败：目标无效", new ReadOnlySpan<(string, object)>(("Stage", (object)stage)));
			}
			return false;
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			if (stage != null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Stage", stage);
				buffer[1] = ("TargetEntity", ((ObjectBase)entity).Id);
				instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] 可抓取判定失败：目标没有Tag组件", (ReadOnlySpan<(string, object)>)buffer);
			}
			return false;
		}
		if (可抓取Tag.GameplayTags.Num() <= 0)
		{
			if (stage != null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("Stage", stage);
				buffer2[1] = ("TargetEntity", ((ObjectBase)entity).Id);
				buffer2[2] = ("启用自身靠近", 启用自身靠近);
				instance2.Error((ELogModule)35, (ELogAuthor)115, "[GrabMove] 可抓取Tag为空，无法判定目标可抓取", (ReadOnlySpan<(string, object)>)buffer2);
			}
			return false;
		}
		return component.HasAnyTagContainer(可抓取Tag);
	}

	private bool IsMatchedHit(GrabMoveParams grabParams, HitInformation hitData, HitContext hitContext)
	{
		if (grabParams.State != EGrabMoveState.Waiting || grabParams.MatchedBulletHit)
		{
			return false;
		}
		if (hitContext.Attacker != grabParams.OwnerEntity)
		{
			return false;
		}
		if (!((ObjectBase)hitContext.Target).Valid)
		{
			return false;
		}
		if (hitContext.Target == grabParams.OwnerEntity)
		{
			return false;
		}
		if (grabParams.HasSkillTargetCache && hitContext.Target != grabParams.TargetEntity)
		{
			return false;
		}
		if (grabParams.BulletIdSet.Count <= 0)
		{
			return true;
		}
		string item = hitContext.BulletId.ToString();
		if (!grabParams.BulletIdSet.Contains(hitData.BulletRowName))
		{
			return grabParams.BulletIdSet.Contains(item);
		}
		return true;
	}

	private void InitBulletIdSet(GrabMoveParams grabParams)
	{
		TArray<string> val = 监听子弹Id列表;
		int num = val?.Num() ?? 0;
		for (int i = 0; i < num; i++)
		{
			string text = val.Get(i);
			if (!string.IsNullOrEmpty(text))
			{
				grabParams.BulletIdSet.Add(text);
			}
		}
	}

	private void BindOwnerHitEvent(GrabMoveParams grabParams)
	{
		grabParams.OnOwnerHit = (HitInformation hitData, HitContext hitContext) =>
		{
			if (IsMatchedHit(grabParams, hitData, hitContext))
			{
				if (!AcceptHitTarget(grabParams, hitContext.Target))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("OwnerEntity", ((ObjectBase)(grabParams.OwnerEntity?)).Id);
					buffer[1] = ("HitTarget", ((ObjectBase)hitContext.Target).Id);
					instance.Info((ELogModule)35, (ELogAuthor)115, "[GrabMove] 命中目标未能被接受", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					grabParams.MatchedBulletHit = true;
					BindTargetMoveStateEvent(grabParams);
					if (CheckTargetGrabbable(grabParams.TargetEntity, "命中后即时判定"))
					{
						StartPullTargets(grabParams);
					}
					else
					{
						float hitConfirmTime = GetHitConfirmTime();
						if (hitConfirmTime <= 0f)
						{
							StartMoveSelf(grabParams);
						}
						else
						{
							grabParams.HitConfirmTime = hitConfirmTime;
						}
					}
				}
			}
		};
		EventSystem.Instance.AddWithTarget(grabParams.OwnerEntity, EEventName.CharHitLocal, grabParams.OnOwnerHit);
	}

	private bool AcceptHitTarget(GrabMoveParams grabParams, Entity hitTarget)
	{
		if (grabParams.HasSkillTargetCache)
		{
			if (hitTarget == grabParams.TargetEntity)
			{
				return SetTarget(grabParams, hitTarget, isSkillTarget: true);
			}
			return false;
		}
		return SetTarget(grabParams, hitTarget, isSkillTarget: false);
	}

	private void BindTargetMoveStateEvent(GrabMoveParams grabParams)
	{
		grabParams.OnTargetMoveStateChanged = (ECharMoveState _oldMoveState, ECharMoveState newMoveState) =>
		{
			if (grabParams.State == EGrabMoveState.Waiting && grabParams.MatchedBulletHit && (newMoveState == ECharMoveState.KnockUp || newMoveState == ECharMoveState.Captured) && CheckTargetGrabbable(grabParams.TargetEntity, "MoveState变化后判定"))
			{
				StartPullTargets(grabParams);
			}
		};
		if (grabParams.TargetEntity != null)
		{
			grabParams.MoveStateEventTarget = grabParams.TargetEntity;
			EventSystem.Instance.AddWithTarget(grabParams.TargetEntity, EEventName.CharOnUnifiedMoveStateChanged, grabParams.OnTargetMoveStateChanged);
		}
	}

	private float GetHitConfirmTime()
	{
		return Math.Min(Math.Max(命中后状态确认时间, 0f), 0.08f);
	}

	private string GetStateName(EGrabMoveState state)
	{
		return state switch
		{
			EGrabMoveState.Waiting => "Waiting", 
			EGrabMoveState.PullTargets => "PullTargets", 
			EGrabMoveState.MoveSelf => "MoveSelf", 
			EGrabMoveState.Finished => "Finished", 
			_ => $"Unknown({state})", 
		};
	}

	private string? GetInvalidParamReason(GrabMoveParams grabParams, bool? requireTarget = null)
	{
		bool flag = requireTarget ?? grabParams.MatchedBulletHit;
		Entity? ownerEntity = grabParams.OwnerEntity;
		if (ownerEntity == null || !((ObjectBase)ownerEntity).Valid)
		{
			return "OwnerEntityInvalid";
		}
		CharacterActorComponent? ownerActorComp = grabParams.OwnerActorComp;
		if (ownerActorComp == null || !((EntityComponent)ownerActorComp).Valid)
		{
			return "OwnerActorCompInvalid";
		}
		BaseMoveComponent? ownerMoveComp = grabParams.OwnerMoveComp;
		if (ownerMoveComp == null || !((EntityComponent)ownerMoveComp).Valid)
		{
			return "OwnerMoveCompInvalid";
		}
		if (flag)
		{
			Entity? targetEntity = grabParams.TargetEntity;
			if (targetEntity == null || !((ObjectBase)targetEntity).Valid)
			{
				return "TargetEntityInvalid";
			}
		}
		if (flag)
		{
			BaseActorComponent? targetActorComp = grabParams.TargetActorComp;
			if (targetActorComp == null || !((EntityComponent)targetActorComp).Valid)
			{
				return "TargetActorCompInvalid";
			}
		}
		return null;
	}

	private GrabMoveParams AllocParam()
	{
		List<GrabMoveParams> paramPool = ParamPool;
		if (paramPool.Count <= 0)
		{
			return new GrabMoveParams();
		}
		int index = paramPool.Count - 1;
		GrabMoveParams result = paramPool[index];
		paramPool.RemoveAt(index);
		return result;
	}

	private void ReleaseParam(GrabMoveParams grabParams)
	{
		foreach (GrabTargetInfo targetInfo in grabParams.TargetInfos)
		{
			targetInfo.Clear();
			TargetInfoPool.Add(targetInfo);
		}
		grabParams.TargetInfos.Clear();
		grabParams.Clear();
		ParamPool.Add(grabParams);
	}

	private GrabTargetInfo AllocTargetInfo()
	{
		List<GrabTargetInfo> targetInfoPool = TargetInfoPool;
		if (targetInfoPool.Count <= 0)
		{
			return new GrabTargetInfo();
		}
		int index = targetInfoPool.Count - 1;
		GrabTargetInfo result = targetInfoPool[index];
		targetInfoPool.RemoveAt(index);
		return result;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateGrabMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "抓取表现移动";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateGrabMove.TsAnimNotifyStateGrabMove_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateGrabMove()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateGrabMove(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateGrabMove(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
