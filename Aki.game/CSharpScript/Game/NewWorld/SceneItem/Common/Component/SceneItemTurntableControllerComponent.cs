using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Common.Component;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public class SceneItemTurntableControllerComponent : EntityComponent
{
	private class RotatingRing
	{
		public int Index;

		public AActor? ControllerRingActor;

		public Rotator? RingRotator;

		public float CurSpeed;

		public float AccumulateAngle;

		public bool IsSelected;

		public bool IsAtTarget;

		public bool IsRotating;
	}

	private ITurntableControlType? ControllerConfig;

	private List<RotatingRing>? RotatingRings;

	private int? DisableHandle;

	private LevelTagComponent? TagComponent;

	private CreatureDataComponent? CreatureDataComponent;

	private bool IsInitComplete;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = ((args != null) ? args.GetP1<CreateEntityData>() : null).GetParam<SceneItemTurntableControllerComponent>();
		TurntableControlComponent val = (TurntableControlComponent)((param is TurntableControlComponent) ? param : null);
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return false;
		}
		if (val == null)
		{
			return true;
		}
		int? num = null;
		ITurntableControlType config = val.Config;
		IFixedAngleTurntable val2 = (IFixedAngleTurntable)(object)((config is IFixedAngleTurntable) ? config : null);
		if (val2 != null)
		{
			num = val2.ItemConfig.Count;
		}
		else
		{
			ITurntableControlType config2 = val.Config;
			IFreeAngleTurntable val3 = (IFreeAngleTurntable)(object)((config2 is IFreeAngleTurntable) ? config2 : null);
			if (val3 != null)
			{
				num = val3.ItemConfig.Count;
			}
		}
		if (!num.HasValue || num <= 0)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)40, "稷廷开门机关组件创建错误，圈数不对", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		CreatureDataComponent = component;
		ControllerConfig = val.Config;
		RotatingRings = new List<RotatingRing>();
		for (int i = 0; i < num; i++)
		{
			RotatingRing item = new RotatingRing
			{
				Index = i,
				IsAtTarget = false,
				IsSelected = false,
				IsRotating = false,
				CurSpeed = 0f,
				AccumulateAngle = 0f
			};
			RotatingRings.Add(item);
		}
		IsInitComplete = false;
		return true;
	}

	protected override bool OnStart()
	{
		TagComponent = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		if (TagComponent == null)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)40, "稷廷开门机关组件初始化错误，找不到LevelTagComponent", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (ControllerConfig == null)
		{
			return true;
		}
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, OnSceneInteractionLoadCompleted);
		return true;
	}

	protected override void OnActivate()
	{
		SetAllowRotate(allow: false);
		if (EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(HandleUpdateState)))
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			instance.Error((ELogModule)74, (ELogAuthor)40, "SceneItemTurntableControllerComponent.OnActivate，重复添加事件", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(HandleUpdateState));
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (IsInitComplete)
		{
			if ((int)GetControlType() == 1)
			{
				TickFixedAngleRotate(delta);
			}
			else
			{
				TickFreeAngleRotate(delta);
			}
			TickAngleCorrectionRotate(delta);
		}
	}

	protected override bool OnEnd()
	{
		if (EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(HandleUpdateState)))
		{
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(HandleUpdateState));
		}
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, OnSceneInteractionLoadCompleted))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, OnSceneInteractionLoadCompleted);
		}
		return true;
	}

	private void OnSceneInteractionLoadCompleted()
	{
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, OnSceneInteractionLoadCompleted);
		if (!InitRingActorArray())
		{
			return;
		}
		InitRingActorAngle();
		IsInitComplete = true;
		if (UpdateAllRingsAtTarget(updateEffect: true))
		{
			LevelTagComponent? tagComponent = TagComponent;
			if (tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.状态.完成"]))
			{
				RequestTurntableComplete();
			}
		}
	}

	private bool InitRingActorArray()
	{
		SceneItemActorComponent component = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)40, "稷廷开门机关组件初始化错误，SceneItemActorComponent组件获取失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			string text = $"Ring{rotatingRing.Index}";
			AActor actorInSceneInteraction = component.GetActorInSceneInteraction(text);
			if (actorInSceneInteraction == null || !((UnrealObject)actorInSceneInteraction).IsValid())
			{
				Log.Instance.Error((ELogModule)74, (ELogAuthor)40, "稷廷开门机关组件初始化错误，对应Actor无效", new ReadOnlySpan<(string, object)>(("key", (object)text)));
				return false;
			}
			rotatingRing.ControllerRingActor = actorInSceneInteraction;
		}
		return true;
	}

	private void InitRingActorAngle()
	{
		bool flag = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.状态.完成"]) ?? false;
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			ITurntableControlType controllerConfig = ControllerConfig;
			IFixedAngleTurntable val = (IFixedAngleTurntable)(object)((controllerConfig is IFixedAngleTurntable) ? controllerConfig : null);
			if (val == null)
			{
				IFreeAngleTurntable val2 = (IFreeAngleTurntable)(object)((controllerConfig is IFreeAngleTurntable) ? controllerConfig : null);
				if (val2 != null)
				{
					int initAngle = val2.ItemConfig[rotatingRing.Index].InitAngle;
					int targetAngle = val2.ItemConfig[rotatingRing.Index].TargetAngle;
					SetRingAngle(rotatingRing, flag ? targetAngle : initAngle);
				}
			}
			else
			{
				int initAngle2 = val.ItemConfig[rotatingRing.Index].InitAngle;
				int targetAngle2 = val.ItemConfig[rotatingRing.Index].TargetAngle;
				SetRingAngle(rotatingRing, flag ? targetAngle2 : initAngle2);
			}
		}
	}

	public void DeselectAllRings(bool updateEffect)
	{
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			rotatingRing.IsSelected = false;
		}
		if (updateEffect)
		{
			UpdateAllRingsSelectedEffect();
		}
	}

	public void SelectRingByIndex(int index, bool updateEffect)
	{
		RotatingRing rotatingRing = default;
		if (ListExtensions.TryGetValue<RotatingRing>((IReadOnlyList<RotatingRing>)RotatingRings, index, ref rotatingRing))
		{
			rotatingRing.IsSelected = true;
			if (updateEffect)
			{
				UpdateRingSelectedEffectByIndex(rotatingRing.Index);
			}
		}
	}

	public void DeselectRingByIndex(int index, bool updateEffect)
	{
		RotatingRing rotatingRing = default;
		if (ListExtensions.TryGetValue<RotatingRing>((IReadOnlyList<RotatingRing>)RotatingRings, index, ref rotatingRing))
		{
			rotatingRing.IsSelected = false;
			if (updateEffect)
			{
				UpdateRingSelectedEffectByIndex(rotatingRing.Index);
			}
		}
	}

	private int GetSelectedTagByIndex(int index)
	{
		return index switch
		{
			0 => GameplayTagDefine.EGameplayTagId["关卡.转盘机关主控.圆环选中.环0"], 
			1 => GameplayTagDefine.EGameplayTagId["关卡.转盘机关主控.圆环选中.环1"], 
			2 => GameplayTagDefine.EGameplayTagId["关卡.转盘机关主控.圆环选中.环2"], 
			_ => 0, 
		};
	}

	private int GetAtTargetTagByIndex(int index)
	{
		return index switch
		{
			0 => GameplayTagDefine.EGameplayTagId["关卡.转盘机关主控.圆环到位.环0"], 
			1 => GameplayTagDefine.EGameplayTagId["关卡.转盘机关主控.圆环到位.环1"], 
			2 => GameplayTagDefine.EGameplayTagId["关卡.转盘机关主控.圆环到位.环2"], 
			_ => 0, 
		};
	}

	private void StartRingRotateByIndex(int index, bool clockwise)
	{
		RotatingRing rotatingRing = default;
		if (ListExtensions.TryGetValue<RotatingRing>((IReadOnlyList<RotatingRing>)RotatingRings, index, ref rotatingRing) && IsInitComplete && GetRotateAllowed() && !IsBusyRotating())
		{
			rotatingRing.AccumulateAngle = 0f;
			rotatingRing.CurSpeed = (float)Math.Abs(ControllerConfig.RotationSpeed) * (clockwise ? 1f : (-1f)) / 1000f;
			rotatingRing.IsRotating = true;
		}
	}

	private void StopRingsRotateByIndex(int index)
	{
		RotatingRing rotatingRing = default;
		if (ListExtensions.TryGetValue<RotatingRing>((IReadOnlyList<RotatingRing>)RotatingRings, index, ref rotatingRing) && IsInitComplete && GetRotateAllowed())
		{
			rotatingRing.AccumulateAngle = 0f;
			rotatingRing.CurSpeed = 0f;
			rotatingRing.IsRotating = false;
		}
	}

	public void TriggerStartSelectedRingsRotate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)ControllerConfig.Type == 1)
		{
			TriggerStartSelectedFixedAngleRingsRotate();
		}
		else
		{
			TriggerStartSelectedFreeAngleRingsRotate();
		}
	}

	private void TriggerStartSelectedFixedAngleRingsRotate()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (!IsInitComplete || !GetRotateAllowed() || (int)ControllerConfig.Type != 1)
		{
			return;
		}
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			if (rotatingRing.IsSelected)
			{
				bool clockwise = ControllerConfig.RotationSpeed > 0;
				StartRingRotateByIndex(rotatingRing.Index, clockwise);
			}
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnTurntableControllerBusyStateChange, p1: true, p2: false);
	}

	private void TriggerStartSelectedFreeAngleRingsRotate()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitComplete || !GetRotateAllowed() || (int)ControllerConfig.Type != 0)
		{
			return;
		}
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			if (rotatingRing.IsSelected)
			{
				bool clockwise = ControllerConfig.RotationSpeed > 0;
				StartRingRotateByIndex(rotatingRing.Index, clockwise);
			}
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnTurntableControllerBusyStateChange, p1: true, p2: false);
	}

	public void TriggerStopAllRingsRotate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)ControllerConfig.Type == 1)
		{
			TriggerStopAllFixedAngleRingsRotate();
		}
		else
		{
			TriggerStopAllFreeAngleRingsRotate();
		}
	}

	private void TriggerStopAllFixedAngleRingsRotate()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if (!IsInitComplete || !GetRotateAllowed() || !IsBusyRotating() || (int)ControllerConfig.Type != 1)
		{
			return;
		}
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			if (rotatingRing.IsRotating)
			{
				AddRingAngle(rotatingRing, 0f - rotatingRing.AccumulateAngle);
			}
			StopRingsRotateByIndex(rotatingRing.Index);
		}
		if (UpdateAllRingsAtTarget(updateEffect: true))
		{
			RequestTurntableComplete();
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnTurntableControllerBusyStateChange, p1: false, IsAllRingsAtTarget());
	}

	private void TriggerStopAllFreeAngleRingsRotate()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitComplete || !GetRotateAllowed() || !IsBusyRotating() || (int)ControllerConfig.Type != 0)
		{
			return;
		}
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			StopRingsRotateByIndex(rotatingRing.Index);
		}
		if (UpdateAllRingsAtTarget(updateEffect: true))
		{
			RequestTurntableComplete();
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnTurntableControllerBusyStateChange, p1: false, IsAllRingsAtTarget());
	}

	public void TriggerResetAllRingsToInitAngle(bool bForceReset = false)
	{
		if (!IsInitComplete || !GetRotateAllowed() || IsBusyRotating() || (IsAllRingsAtTarget() && !bForceReset))
		{
			return;
		}
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			ITurntableControlType controllerConfig = ControllerConfig;
			IFixedAngleTurntable val = (IFixedAngleTurntable)(object)((controllerConfig is IFixedAngleTurntable) ? controllerConfig : null);
			if (val == null)
			{
				IFreeAngleTurntable val2 = (IFreeAngleTurntable)(object)((controllerConfig is IFreeAngleTurntable) ? controllerConfig : null);
				if (val2 != null)
				{
					int initAngle = val2.ItemConfig[rotatingRing.Index].InitAngle;
					SetRingAngle(rotatingRing, initAngle);
				}
			}
			else
			{
				int initAngle2 = val.ItemConfig[rotatingRing.Index].InitAngle;
				SetRingAngle(rotatingRing, initAngle2);
			}
		}
		UpdateAllRingsAtTarget(updateEffect: true);
	}

	private void TickFixedAngleRotate(float delta)
	{
		if (!IsInitComplete)
		{
			return;
		}
		ITurntableControlType? controllerConfig = ControllerConfig;
		IFixedAngleTurntable val = (IFixedAngleTurntable)(object)((controllerConfig is IFixedAngleTurntable) ? controllerConfig : null);
		if (val == null)
		{
			return;
		}
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			if (!rotatingRing.IsRotating)
			{
				continue;
			}
			float num = rotatingRing.CurSpeed * delta;
			float num2 = rotatingRing.AccumulateAngle + num;
			int rotateAngle = val.ItemConfig[rotatingRing.Index].RotateAngle;
			if (Math.Abs(num2) >= (float)Math.Abs(rotateAngle))
			{
				bool flag = rotatingRing.CurSpeed > 0f;
				num -= num2 - (float)(Math.Abs(rotateAngle) * (flag ? 1 : (-1)));
				AddRingAngle(rotatingRing, num);
				rotatingRing.AccumulateAngle += num;
				StopRingsRotateByIndex(rotatingRing.Index);
				if (IsBusyRotating())
				{
					UpdateRingAtTarget(rotatingRing.Index, updateEffect: true);
					continue;
				}
				if (UpdateAllRingsAtTarget(updateEffect: true))
				{
					RequestTurntableComplete();
				}
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnTurntableControllerBusyStateChange, p1: false, IsAllRingsAtTarget());
			}
			else
			{
				AddRingAngle(rotatingRing, num);
				rotatingRing.AccumulateAngle += num;
				if (rotatingRing.IsAtTarget)
				{
					UpdateRingAtTarget(rotatingRing.Index, updateEffect: true);
				}
			}
		}
	}

	private void TickFreeAngleRotate(float delta)
	{
		if (!IsInitComplete)
		{
			return;
		}
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			if (rotatingRing.IsRotating)
			{
				float deltaAngle = rotatingRing.CurSpeed * delta;
				AddRingAngle(rotatingRing, deltaAngle);
				if (rotatingRing.IsAtTarget)
				{
					UpdateRingAtTarget(rotatingRing.Index, updateEffect: true);
				}
			}
		}
	}

	private void TickAngleCorrectionRotate(float delta)
	{
		if (!IsInitComplete)
		{
			return;
		}
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			if (rotatingRing.IsRotating || !rotatingRing.IsAtTarget)
			{
				continue;
			}
			ITurntableControlType? controllerConfig = ControllerConfig;
			IFixedAngleTurntable val = (IFixedAngleTurntable)(object)((controllerConfig is IFixedAngleTurntable) ? controllerConfig : null);
			int targetAngle;
			if (val != null)
			{
				targetAngle = val.ItemConfig[rotatingRing.Index].TargetAngle;
			}
			else
			{
				ITurntableControlType? controllerConfig2 = ControllerConfig;
				IFreeAngleTurntable val2 = (IFreeAngleTurntable)(object)((controllerConfig2 is IFreeAngleTurntable) ? controllerConfig2 : null);
				if (val2 == null)
				{
					continue;
				}
				targetAngle = val2.ItemConfig[rotatingRing.Index].TargetAngle;
			}
			float num = AngleDiff(GetRingAngle(rotatingRing).Value, targetAngle);
			if (!MathUtils.Instance.IsNearlyZero((double)num, (double?)null))
			{
				bool flag = num > 0f;
				int num2 = ControllerConfig.RotationSpeed / 1000;
				float deltaAngle = Math.Min(Math.Abs(num), Math.Abs((float)num2 * delta)) * (float)(flag ? 1 : (-1));
				AddRingAngle(rotatingRing, deltaAngle);
			}
		}
	}

	private float? GetRingAngle(RotatingRing ring)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		AActor? controllerRingActor = ring.ControllerRingActor;
		if (controllerRingActor != null && ((UnrealObject)controllerRingActor).IsValid())
		{
			if (ring.RingRotator == null)
			{
				FTransformDouble val = ring.ControllerRingActor.RootComponent.D_GetRelativeTransform();
				ring.RingRotator = Rotator.Create((IRotator)(object)val.Rotator());
			}
			return 0f - ring.RingRotator.Pitch;
		}
		return null;
	}

	private void SetRingAngle(RotatingRing ring, float angle)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		AActor? controllerRingActor = ring.ControllerRingActor;
		if (controllerRingActor != null && ((UnrealObject)controllerRingActor).IsValid())
		{
			if (ring.RingRotator == null)
			{
				ring.RingRotator = Rotator.Create();
			}
			ring.RingRotator.Pitch = 0f - angle;
			ring.ControllerRingActor.RootComponent.K2_SetRelativeRotation(ring.RingRotator.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
		}
	}

	private void AddRingAngle(RotatingRing ring, float deltaAngle)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		AActor? controllerRingActor = ring.ControllerRingActor;
		if (controllerRingActor != null && ((UnrealObject)controllerRingActor).IsValid())
		{
			if (ring.RingRotator == null)
			{
				ring.RingRotator = Rotator.Create();
			}
			Rotator? ringRotator = ring.RingRotator;
			ringRotator.Pitch -= deltaAngle;
			ring.ControllerRingActor.RootComponent.K2_SetRelativeRotation(ring.RingRotator.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
		}
	}

	public bool UpdateAllRingsAtTarget(bool updateEffect)
	{
		bool result = true;
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			if (!UpdateRingAtTarget(rotatingRing.Index, updateEffect: false))
			{
				result = false;
			}
		}
		if (updateEffect)
		{
			UpdateAllRingsAtTargetEffect();
		}
		return result;
	}

	public bool UpdateRingAtTarget(int index, bool updateEffect)
	{
		RotatingRing rotatingRing = default;
		if (!ListExtensions.TryGetValue<RotatingRing>((IReadOnlyList<RotatingRing>)RotatingRings, index, ref rotatingRing))
		{
			return false;
		}
		if (!IsInitComplete)
		{
			return false;
		}
		if (rotatingRing.RingRotator != null)
		{
			float value = GetRingAngle(rotatingRing).Value;
			ITurntableControlType? controllerConfig = ControllerConfig;
			IFixedAngleTurntable val = (IFixedAngleTurntable)(object)((controllerConfig is IFixedAngleTurntable) ? controllerConfig : null);
			int targetAngle;
			int num;
			if (val != null)
			{
				targetAngle = val.ItemConfig[rotatingRing.Index].TargetAngle;
				num = 1;
			}
			else
			{
				ITurntableControlType? controllerConfig2 = ControllerConfig;
				IFreeAngleTurntable val2 = (IFreeAngleTurntable)(object)((controllerConfig2 is IFreeAngleTurntable) ? controllerConfig2 : null);
				if (val2 == null)
				{
					return false;
				}
				targetAngle = val2.ItemConfig[rotatingRing.Index].TargetAngle;
				num = val2.IntervalAngle;
			}
			if (Math.Abs(AngleDiff(value, targetAngle)) <= (float)num)
			{
				rotatingRing.IsAtTarget = true;
			}
			else
			{
				rotatingRing.IsAtTarget = false;
			}
			if (updateEffect)
			{
				UpdateRingAtTargetEffectByIndex(rotatingRing.Index);
			}
			return rotatingRing.IsAtTarget;
		}
		return false;
	}

	public bool IsBusyRotating()
	{
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			if (rotatingRing.IsRotating)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsRingRotatingByIndex(int index)
	{
		RotatingRing rotatingRing = default;
		if (!ListExtensions.TryGetValue<RotatingRing>((IReadOnlyList<RotatingRing>)RotatingRings, index, ref rotatingRing))
		{
			return false;
		}
		if (!IsInitComplete)
		{
			return false;
		}
		return rotatingRing.IsRotating;
	}

	public int? GetRingsNum()
	{
		return RotatingRings?.Count;
	}

	public EControllerType GetControlType()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ControllerConfig.Type;
	}

	public bool IsAllRingsAtTarget()
	{
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			if (!rotatingRing.IsAtTarget)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsRingAtTargetByIndex(int index)
	{
		RotatingRing rotatingRing = default;
		if (!ListExtensions.TryGetValue<RotatingRing>((IReadOnlyList<RotatingRing>)RotatingRings, index, ref rotatingRing))
		{
			return false;
		}
		if (!IsInitComplete)
		{
			return false;
		}
		return rotatingRing.IsAtTarget;
	}

	public bool IsRingSelectedByIndex(int index)
	{
		RotatingRing rotatingRing = default;
		if (!ListExtensions.TryGetValue<RotatingRing>((IReadOnlyList<RotatingRing>)RotatingRings, index, ref rotatingRing))
		{
			return false;
		}
		if (!IsInitComplete)
		{
			return false;
		}
		return rotatingRing.IsSelected;
	}

	public void UpdateAllRingsAtTargetEffect()
	{
		if (TagComponent == null)
		{
			return;
		}
		TagComponent.NotifyLock++;
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			if (rotatingRing.IsAtTarget)
			{
				int atTargetTagByIndex = GetAtTargetTagByIndex(rotatingRing.Index);
				if (!TagComponent.HasTag(atTargetTagByIndex))
				{
					TagComponent.AddTag(atTargetTagByIndex);
				}
			}
			else
			{
				int atTargetTagByIndex2 = GetAtTargetTagByIndex(rotatingRing.Index);
				if (TagComponent.HasTag(atTargetTagByIndex2))
				{
					TagComponent.RemoveTag(atTargetTagByIndex2);
				}
			}
		}
		TagComponent.NotifyLock--;
	}

	public void UpdateRingAtTargetEffectByIndex(int index)
	{
		RotatingRing rotatingRing = default;
		if (!ListExtensions.TryGetValue<RotatingRing>((IReadOnlyList<RotatingRing>)RotatingRings, index, ref rotatingRing) || !IsInitComplete)
		{
			return;
		}
		if (rotatingRing.IsAtTarget)
		{
			int atTargetTagByIndex = GetAtTargetTagByIndex(rotatingRing.Index);
			LevelTagComponent? tagComponent = TagComponent;
			if (tagComponent == null || !tagComponent.HasTag(atTargetTagByIndex))
			{
				TagComponent?.AddTag(atTargetTagByIndex);
			}
		}
		else
		{
			int atTargetTagByIndex2 = GetAtTargetTagByIndex(rotatingRing.Index);
			LevelTagComponent? tagComponent2 = TagComponent;
			if (tagComponent2 != null && tagComponent2.HasTag(atTargetTagByIndex2))
			{
				TagComponent?.RemoveTag(atTargetTagByIndex2);
			}
		}
	}

	public void UpdateAllRingsSelectedEffect()
	{
		if (TagComponent == null)
		{
			return;
		}
		TagComponent.NotifyLock++;
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			if (rotatingRing.IsSelected)
			{
				int selectedTagByIndex = GetSelectedTagByIndex(rotatingRing.Index);
				if (!TagComponent.HasTag(selectedTagByIndex))
				{
					TagComponent.AddTag(selectedTagByIndex);
				}
			}
			else
			{
				int selectedTagByIndex2 = GetSelectedTagByIndex(rotatingRing.Index);
				if (TagComponent.HasTag(selectedTagByIndex2))
				{
					TagComponent.RemoveTag(selectedTagByIndex2);
				}
			}
		}
		TagComponent.NotifyLock--;
	}

	public void UpdateRingSelectedEffectByIndex(int index)
	{
		RotatingRing rotatingRing = default;
		if (!ListExtensions.TryGetValue<RotatingRing>((IReadOnlyList<RotatingRing>)RotatingRings, index, ref rotatingRing) || !IsInitComplete)
		{
			return;
		}
		if (rotatingRing.IsSelected)
		{
			int selectedTagByIndex = GetSelectedTagByIndex(rotatingRing.Index);
			if (!TagComponent.HasTag(selectedTagByIndex))
			{
				TagComponent.AddTag(selectedTagByIndex);
			}
		}
		else
		{
			int selectedTagByIndex2 = GetSelectedTagByIndex(rotatingRing.Index);
			if (TagComponent.HasTag(selectedTagByIndex2))
			{
				TagComponent.RemoveTag(selectedTagByIndex2);
			}
		}
	}

	public void SetAllowRotate(bool allow)
	{
		if (allow && !GetRotateAllowed())
		{
			((EntityComponent)this).Enable(DisableHandle, "SceneItemTurntableControllerComponent.SetAllowRotate");
			DisableHandle = null;
		}
		else if (!allow && GetRotateAllowed())
		{
			DisableHandle = ((EntityComponent)this).Disable("稷廷开门主控机关: 旋转被禁止，禁用组件");
		}
	}

	public bool GetRotateAllowed()
	{
		return !DisableHandle.HasValue;
	}

	private void HandleUpdateState(int stateId, bool isReady)
	{
		if (!IsInitComplete || stateId != GameplayTagDefine.EGameplayTagId["关卡.Common.状态.完成"])
		{
			return;
		}
		SetAllowRotate(allow: false);
		foreach (RotatingRing rotatingRing in RotatingRings)
		{
			ITurntableControlType? controllerConfig = ControllerConfig;
			IFreeAngleTurntable val = (IFreeAngleTurntable)(object)((controllerConfig is IFreeAngleTurntable) ? controllerConfig : null);
			int? num;
			if (val != null)
			{
				num = val.ItemConfig[rotatingRing.Index].TargetAngle;
			}
			else
			{
				ITurntableControlType? controllerConfig2 = ControllerConfig;
				IFixedAngleTurntable val2 = (IFixedAngleTurntable)(object)((controllerConfig2 is IFixedAngleTurntable) ? controllerConfig2 : null);
				if (val2 == null)
				{
					continue;
				}
				num = val2.ItemConfig[rotatingRing.Index].TargetAngle;
			}
			if (!rotatingRing.IsAtTarget)
			{
				SetRingAngle(rotatingRing, num.Value);
				UpdateRingAtTarget(rotatingRing.Index, updateEffect: false);
			}
		}
		UpdateAllRingsAtTargetEffect();
		if (isReady)
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnTurntableControllerBusyStateChange, p1: false, p2: false);
		}
	}

	private void RequestTurntableComplete()
	{
		if (CreatureDataComponent == null)
		{
			return;
		}
		TurntableCompleteRequest val = TurntableCompleteRequest.Create();
		val.EntityId = CreatureDataComponent.GetCreatureDataId();
		Net.Instance.Call((ERequestMessageId)20102, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Invalid comparison between Unknown and I4
			TurntableCompleteResponse val2 = (TurntableCompleteResponse)msg;
			if ((val2 == null || (int)val2.ErrCode > 0) && (val2 == null || (int)val2.ErrCode != 1000019))
			{
				if (IsInitComplete && GetRotateAllowed() && IsBusyRotating())
				{
					TriggerStopAllRingsRotate();
				}
				TriggerResetAllRingsToInitAngle(bForceReset: true);
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnTurntableControllerBusyStateChange, p1: false, p2: false);
			}
		}), 0);
	}

	private float AngleDiff(float angle1, float angle2)
	{
		return AngleClamp(angle2 - angle1, -180f, 180f);
	}

	private float AngleClamp(float angle, float min, float max)
	{
		float num;
		for (num = angle; num < min; num += 360f)
		{
		}
		while (num >= max)
		{
			num -= 360f;
		}
		return num;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemTurntableControllerComponent sceneItemTurntableControllerComponent = (SceneItemTurntableControllerComponent)(object)componentTemplate;
		if (sceneItemTurntableControllerComponent.ControllerConfig == null)
		{
			ControllerConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ControllerConfig), "ControllerConfig"))
		{
			return false;
		}
		if (sceneItemTurntableControllerComponent.RotatingRings == null)
		{
			RotatingRings = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RotatingRings), "RotatingRings"))
		{
			return false;
		}
		DisableHandle = sceneItemTurntableControllerComponent.DisableHandle;
		if (sceneItemTurntableControllerComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (sceneItemTurntableControllerComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		IsInitComplete = sceneItemTurntableControllerComponent.IsInitComplete;
		return true;
	}
}
