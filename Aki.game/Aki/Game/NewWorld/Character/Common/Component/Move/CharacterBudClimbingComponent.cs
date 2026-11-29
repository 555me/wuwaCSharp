using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Move;

public class CharacterBudClimbingComponent : EntityComponent, IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	private static readonly Type[] DisabledComponents;

	private readonly Dictionary<Type, int> disableHandles = new Dictionary<Type, int>();

	private CharacterActorComponent? actorComp;

	private CharacterMoveComponent? moveComp;

	private BaseTagComponent? tagComp;

	public UKuroCustomMovementBudClimbing? BudClimbingExtension;

	private int? selfDisableHandle;

	private SceneItemRoleMotionInteractComponent? currentPoint;

	private SceneItemRoleMotionInteractComponent? nextPoint;

	private bool debug = true;

	private int? flightSplineId;

	private readonly Vector floatingForward = Vector.Create();

	public Vector FloatingForward => floatingForward;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterBudClimbingComponent()
	{
		DisabledComponents = new Type[5]
		{
			typeof(CharacterSwimComponent),
			typeof(CharacterWalkOnWaterComponent),
			typeof(CharacterClimbComponent),
			typeof(CharacterGlideComponent),
			typeof(CharacterSlideComponent)
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
	}

	protected override bool OnStart()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		actorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		moveComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterMoveComponent>();
		tagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		CharacterMoveComponent? characterMoveComponent = moveComp;
		object obj;
		if (characterMoveComponent == null)
		{
			obj = null;
		}
		else
		{
			UCharacterMovementComponent? characterMovement = characterMoveComponent.CharacterMovement;
			obj = ((characterMovement != null) ? characterMovement.KuroRegisterCustomMovementExtension((byte)20, TSubclassOf<UKuroCustomMovementExtension>.op_Implicit(UKuroCustomMovementBudClimbing.StaticClass()), false) : null);
		}
		BudClimbingExtension = (UKuroCustomMovementBudClimbing?)((obj is UKuroCustomMovementBudClimbing) ? obj : null);
		RefreshSelfEnable();
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, (Delegate)new Action<int, EMovementMode, EMovementMode, byte, byte>(OnMovementModeChanged));
		return true;
	}

	protected override void OnActivate()
	{
		CharacterConfigComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterConfigComponent>();
		if (component != null && BudClimbingExtension != null)
		{
			string customMovementDataTablePath = GetCustomMovementDataTablePath();
			if (customMovementDataTablePath == null)
			{
				Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "[CharacterBudClimbingComponent] CustomMovementDataTable 无效，跳过配置注册", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				component.RegisterConfig(BudClimbingExtension.BudClimbingConfigHelper, (UObject?)(object)BudClimbingExtension, customMovementDataTablePath);
			}
		}
	}

	protected override void OnEnable()
	{
		DisableRelatedComponents();
	}

	protected override void OnDisable(string reason)
	{
		EnableRelatedComponents();
	}

	private string? GetCustomMovementDataTablePath()
	{
		TSoftObjectPtr<UDataTable> obj = moveComp?.DefaultMovementDataReadonly?.CustomMovementDTMap.GetValueOrDefault((EKuroCustomMovementMode)20);
		if (obj == null)
		{
			return null;
		}
		return ((FSoftObjectPtr)obj).ToAssetPathName();
	}

	public bool EnterBudClimbing(SceneItemRoleMotionInteractComponent? firstPoint)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (BudClimbingExtension == null || firstPoint == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "[CharacterBudClimbingComponent] 进入花苞抓握失败：扩展或首个抓握点为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		actorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 20,
			Context = "[CharacterBudClimbingComponent.EnterBudClimbing]"
		});
		tagComp.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.地区运动状态.花苞抓握"]);
		currentPoint = firstPoint;
		nextPoint = firstPoint;
		UKuroCustomMovementBudClimbing? budClimbingExtension = BudClimbingExtension;
		FTransformDouble grabTargetTransform = GetGrabTargetTransform(currentPoint);
		budClimbingExtension.SetGrabTarget(ref grabTargetTransform, GetGrabTargetHandType(currentPoint), true);
		BudClimbingExtension.SnapToGrabTarget(false);
		SetPhase((EKuroBudClimbingPhase)1);
		return true;
	}

	public void ExitBudClimbing(string reason)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		NotifyLeftOnce();
		StopFlightSpline();
		currentPoint = null;
		nextPoint = null;
		UKuroCustomMovementBudClimbing? budClimbingExtension = BudClimbingExtension;
		if (budClimbingExtension != null)
		{
			budClimbingExtension.SetPhase((EKuroBudClimbingPhase)1);
		}
		UCharacterMovementComponent val = moveComp?.CharacterMovement;
		if (val != null && val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6) && val.CustomMovementMode == 20)
		{
			val.SetMovementMode((EMovementMode)3, (byte)0);
		}
		tagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.地区运动状态.花苞抓握"]);
		Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[CharacterBudClimbingComponent] 退出花苞抓握", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
	}

	private void NotifyGrabOnce()
	{
		if (currentPoint != null)
		{
			currentPoint.NotifyPetalGrabbed();
		}
	}

	private void NotifyLeftOnce()
	{
		if (currentPoint != null)
		{
			currentPoint.NotifyPetalGrabLeft();
		}
	}

	private static EKuroBudClimbingHandType GetNativeHandType(EPetalGrabHandType handType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if ((int)handType != 0)
		{
			if ((int)handType == 1)
			{
				return (EKuroBudClimbingHandType)1;
			}
			return (EKuroBudClimbingHandType)2;
		}
		return (EKuroBudClimbingHandType)0;
	}

	private bool CheckValid()
	{
		if (IsOwnMode() && BudClimbingExtension != null)
		{
			return currentPoint != null;
		}
		return false;
	}

	private void SetPhase(EKuroBudClimbingPhase phase)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected I4, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (BudClimbingExtension == null || BudClimbingExtension.GetPhase() == phase)
		{
			return;
		}
		switch (phase - 1)
		{
		case 0:
		{
			BudClimbingExtension.SetPhase((EKuroBudClimbingPhase)1);
			currentPoint = nextPoint;
			nextPoint = currentPoint?.GetNextPetalGrabPoint();
			NotifyGrabOnce();
			SceneItemRoleMotionInteractComponent? sceneItemRoleMotionInteractComponent = nextPoint;
			if (sceneItemRoleMotionInteractComponent != null && ((EntityComponent)sceneItemRoleMotionInteractComponent).Valid)
			{
				UKuroCustomMovementBudClimbing? budClimbingExtension = BudClimbingExtension;
				FTransformDouble grabTargetTransform = GetGrabTargetTransform(nextPoint);
				budClimbingExtension.SetGrabTarget(ref grabTargetTransform, GetGrabTargetHandType(nextPoint), false);
			}
			else
			{
				SetPhase((EKuroBudClimbingPhase)5);
			}
			break;
		}
		case 1:
			NotifyLeftOnce();
			BudClimbingExtension.SetPhase(phase);
			break;
		case 2:
			BudClimbingExtension.SetPhase(phase);
			break;
		case 3:
			BudClimbingExtension.SetPhase(phase);
			break;
		case 4:
			BudClimbingExtension.SetPhase(phase);
			break;
		case 5:
			BudClimbingExtension.SetPhase(phase);
			break;
		case 6:
			NotifyLeftOnce();
			BudClimbingExtension.SetPhase(phase);
			InitializeFloatingControl();
			StartFlightSpline();
			break;
		}
	}

	public void OnAnimNotifyPhase(EKuroBudClimbingPhase phase)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		EKuroBudClimbingPhase val;
		if ((int)phase == 1)
		{
			val = (EKuroBudClimbingPhase)4;
		}
		else if ((int)phase == 3)
		{
			val = (EKuroBudClimbingPhase)2;
		}
		else
		{
			val = (((int)phase != 6) ? ((EKuroBudClimbingPhase)0) : ((EKuroBudClimbingPhase)5));
		}
		EKuroBudClimbingPhase val2 = val;
		if ((int)val2 == 0)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "[CharacterBudClimbingComponent] 动画通知不支持切到该阶段", new ReadOnlySpan<(string, object)>(("Phase", (object)phase)));
			return;
		}
		UKuroCustomMovementBudClimbing? budClimbingExtension = BudClimbingExtension;
		if (budClimbingExtension != null && budClimbingExtension.GetPhase() == val2)
		{
			SetPhase(phase);
		}
	}

	private void StartFlightSpline()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (flightSplineId.HasValue || !GetGrabTargetFlightSpline(currentPoint, out int splineId, out ISplineMovePattern pattern))
		{
			return;
		}
		if (pattern == null || (int)pattern.Type != 6)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SplineId", splineId);
			buffer[1] = ("Pattern", (pattern != null) ? new Nullable(pattern.Type) : ((Nullable)null));
			instance.Error((ELogModule)85, (ELogAuthor)58, "[CharacterBudClimbingComponent] 飞行路径样条未配置花苞二阶段移动模式，按无样条飞行", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			CharacterSplineMoveComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterSplineMoveComponent>();
			if (component == null)
			{
				Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "[CharacterBudClimbingComponent] 缺少样条移动组件，按无样条引导飞行", default(ReadOnlySpan<(string, object)>));
				return;
			}
			component.StartSplineMove(splineId, pattern);
			flightSplineId = splineId;
		}
	}

	private void StopFlightSpline()
	{
		if (flightSplineId.HasValue)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterSplineMoveComponent>()?.EndSplineMove(flightSplineId.Value);
			flightSplineId = null;
		}
	}

	private void InitializeFloatingControl()
	{
		if (actorComp == null || moveComp == null)
		{
			return;
		}
		Vector.VectorPlaneProject(actorComp.ActorForwardProxy, moveComp.GravityUp, floatingForward);
		if (!floatingForward.Normalize(9.99999993922529E-09))
		{
			Vector.VectorPlaneProject(Vector.ForwardVectorProxy, moveComp.GravityUp, floatingForward);
			if (!floatingForward.Normalize(9.99999993922529E-09))
			{
				Vector.VectorPlaneProject(Vector.RightVectorProxy, moveComp.GravityUp, floatingForward);
				floatingForward.Normalize(9.99999993922529E-09);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		UKuroCustomMovementBudClimbing budClimbingExtension = BudClimbingExtension;
		if (IsOwnMode() && budClimbingExtension != null && (int)budClimbingExtension.GetPhase() == 7)
		{
			CharacterSplineMoveComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterSplineMoveComponent>();
			if (component == null || !component.IsFlightTrackActive())
			{
				float valueOrDefault = (((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>()?.QueryInputAxis(EInputAxis.MoveRight)).GetValueOrDefault();
				budClimbingExtension.SetFloatingInput(valueOrDefault, Math.Abs(valueOrDefault) > budClimbingExtension.FloatingParams.InputDeadZone);
			}
		}
	}

	public void OnJump()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		if (CheckValid() && ((int)BudClimbingExtension.GetPhase() == 1 || (int)BudClimbingExtension.GetPhase() == 6))
		{
			SceneItemRoleMotionInteractComponent? sceneItemRoleMotionInteractComponent = currentPoint?.GetNextPetalGrabPoint();
			if (sceneItemRoleMotionInteractComponent != null && ((EntityComponent)sceneItemRoleMotionInteractComponent).Valid)
			{
				SetPhase((EKuroBudClimbingPhase)2);
			}
			else
			{
				SetPhase((EKuroBudClimbingPhase)7);
			}
		}
	}

	private FTransformDouble GetGrabTargetTransform(SceneItemRoleMotionInteractComponent? grabPoint)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (grabPoint == null || !grabPoint.TryGetPetalGrabPointData(out var pointData))
		{
			return FTransformDouble.Identity;
		}
		Quat val = new Quat();
		pointData.GrabRotation.Quaternion(val);
		FQuat val2 = val.ToUeQuat();
		FVectorDouble val3 = pointData.GrabLocation.ToUeVector(false);
		FVector val4 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		return new FTransformDouble(ref val2, ref val3, ref val4);
	}

	private EKuroBudClimbingHandType GetGrabTargetHandType(SceneItemRoleMotionInteractComponent? grabPoint)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (grabPoint == null || !grabPoint.TryGetPetalGrabPointData(out var pointData))
		{
			return (EKuroBudClimbingHandType)2;
		}
		return GetNativeHandType(pointData.HandType);
	}

	private bool GetGrabTargetFlightSpline(SceneItemRoleMotionInteractComponent? grabPoint, out int splineId, out ISplineMovePattern? pattern)
	{
		splineId = -1;
		pattern = null;
		if (grabPoint == null || !grabPoint.TryGetPetalGrabPointData(out var pointData))
		{
			return false;
		}
		splineId = pointData.FlightSplineId;
		pattern = pointData.FlightSplineMovePattern;
		return splineId > 0;
	}

	private bool IsOwnMode()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = moveComp?.CharacterMovement;
		if (val == null)
		{
			return false;
		}
		if (val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6))
		{
			return val.CustomMovementMode == 20;
		}
		return false;
	}

	private void OnMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)prevMovementMode == 6 && prevCustomMode == 20 && !IsOwnMode())
		{
			ExitBudClimbing("移动模式被切走");
		}
		RefreshSelfEnable();
	}

	private void RefreshSelfEnable(string reason = "")
	{
		bool flag = IsOwnMode();
		bool hasValue = selfDisableHandle.HasValue;
		if (flag & hasValue)
		{
			((EntityComponent)this).Enable(selfDisableHandle, "[花苞抓握] 自身进入花苞抓握模式");
			selfDisableHandle = null;
			_ = debug;
		}
		else if (!flag && !hasValue)
		{
			selfDisableHandle = ((EntityComponent)this).Disable("[花苞抓握] 自身离开花苞抓握模式");
			_ = debug;
		}
	}

	private void DisableRelatedComponents()
	{
		Type[] disabledComponents = DisabledComponents;
		foreach (Type type in disabledComponents)
		{
			if (!disableHandles.ContainsKey(type))
			{
				EntityComponent component = ((EntityComponent)this).Entity.GetComponent(type);
				int? num = ((component != null) ? new int?(component.Disable("CharacterBudClimbingComponent")) : ((int?)null));
				if (num.HasValue)
				{
					disableHandles[type] = num.Value;
				}
			}
		}
	}

	private void EnableRelatedComponents()
	{
		foreach (var (type2, value) in disableHandles)
		{
			EntityComponent component = ((EntityComponent)this).Entity.GetComponent(type2);
			if (component != null)
			{
				component.Enable((int?)value, "CharacterBudClimbingComponent");
			}
		}
		disableHandles.Clear();
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, (Delegate)new Action<int, EMovementMode, EMovementMode, byte, byte>(OnMovementModeChanged));
		if (currentPoint != null)
		{
			tagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.地区运动状态.花苞抓握"]);
		}
		NotifyLeftOnce();
		StopFlightSpline();
		EnableRelatedComponents();
		currentPoint = null;
		nextPoint = null;
		actorComp = null;
		moveComp = null;
		tagComp = null;
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterBudClimbingComponent characterBudClimbingComponent = (CharacterBudClimbingComponent)(object)componentTemplate;
		if (characterBudClimbingComponent.disableHandles != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)disableHandles), "disableHandles"))
		{
			return false;
		}
		if (characterBudClimbingComponent.actorComp == null)
		{
			actorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)actorComp), "actorComp"))
		{
			return false;
		}
		if (characterBudClimbingComponent.moveComp == null)
		{
			moveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)moveComp), "moveComp"))
		{
			return false;
		}
		if (characterBudClimbingComponent.tagComp == null)
		{
			tagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)tagComp), "tagComp"))
		{
			return false;
		}
		if (characterBudClimbingComponent.BudClimbingExtension == null)
		{
			BudClimbingExtension = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BudClimbingExtension), "BudClimbingExtension"))
		{
			return false;
		}
		selfDisableHandle = characterBudClimbingComponent.selfDisableHandle;
		if (characterBudClimbingComponent.currentPoint == null)
		{
			currentPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)currentPoint), "currentPoint"))
		{
			return false;
		}
		if (characterBudClimbingComponent.nextPoint == null)
		{
			nextPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)nextPoint), "nextPoint"))
		{
			return false;
		}
		debug = characterBudClimbingComponent.debug;
		flightSplineId = characterBudClimbingComponent.flightSplineId;
		if (characterBudClimbingComponent.floatingForward != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)floatingForward), "floatingForward"))
		{
			return false;
		}
		return true;
	}
}
