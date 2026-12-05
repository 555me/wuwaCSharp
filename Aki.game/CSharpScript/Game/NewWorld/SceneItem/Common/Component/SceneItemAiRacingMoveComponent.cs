using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.AIGearStrategy.AIRaceStrategy;
using CSharpScript.Game.LevelGamePlay.Common;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public class SceneItemAiRacingMoveComponent : EntityComponent
{
	private const string AI_RACING_DEBUG_KEY = "AI_RACING_DEBUG";

	private BP_AIRaceStrategy_C? AiInfo;

	private USplineComponent? SplineComp;

	private TsGameSplineActor? SplineActor;

	private bool EnableAiRace;

	private int? DisableHandle;

	private SceneItemMoveComponent? MoveComp;

	private AiRacingPerceptionData? AiPerceptionData;

	private SceneItemMoveComponent.SceneItemSplineMoveAtDynamicSpeedParam? TargetStartMoveParam;

	private SceneItemMoveComponent.SceneItemSplineMoveAtDynamicSpeedEditableParam? LastEditableParam;

	private SceneItemMoveComponent.SceneItemSplineMoveAtDynamicSpeedEditableParam? TargetEditableParam;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		MoveComp = ((EntityComponent)this).Entity.GetComponent<SceneItemMoveComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		ToggleTick(EnableAiRace, "OnActivate时检查EnableAiRace并开关Tick");
	}

	protected override void OnTick(float delta)
	{
		if (!EnableAiRace)
		{
			ToggleTick(enable: false, "OnTick中检查EnableAiRace并保底关闭");
			return;
		}
		if (MoveComp != null && SplineComp != null && AiInfo != null)
		{
			CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
			if (component == null || !component.GetRemoveState())
			{
				UpdateAiPerceptionData(delta);
				CalcTargetMoveData();
				ApplyTargetMoveData();
				return;
			}
		}
		AiPerceptionData = null;
	}

	private void UpdateAiPerceptionData(float delta)
	{
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		if (AiPerceptionData == null)
		{
			AiPerceptionData = new AiRacingPerceptionData();
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
			obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		TsBaseCharacter? baseCharacter2 = Global.BaseCharacter;
		object obj2;
		if (baseCharacter2 == null)
		{
			obj2 = null;
		}
		else
		{
			Entity? entityNoBlueprint2 = baseCharacter2.GetEntityNoBlueprint();
			obj2 = ((entityNoBlueprint2 != null) ? entityNoBlueprint2.GetComponent<RoleDriveVehicleComponent>() : null);
		}
		RoleDriveVehicleComponent roleDriveVehicleComponent = (RoleDriveVehicleComponent)obj2;
		BaseActorComponent component = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		if (!AiPerceptionData.SelfLocation.IsZero() && component?.ActorLocationProxy != null)
		{
			component.ActorLocationProxy.Subtraction(AiPerceptionData.SelfLocation, AiPerceptionData.SelfEstimationVelocity);
			AiPerceptionData.SelfEstimationVelocity.MultiplyEqual((double)(1f / (delta * 0.001f)));
		}
		AiPerceptionData.PlayerLocation.DeepCopy(characterActorComponent?.ActorLocationProxy ?? Vector.ZeroVectorProxy);
		AiPerceptionData.SelfLocation.DeepCopy(component?.ActorLocationProxy ?? Vector.ZeroVectorProxy);
		bool flag = true;
		if (!AiPerceptionData.SelfEstimationVelocity.IsZero() && !AiPerceptionData.PlayerLocation.IsZero() && !AiPerceptionData.SelfLocation.IsZero())
		{
			AiPerceptionData.SelfLocation.Subtraction(AiPerceptionData.PlayerLocation, MathUtils.Instance.CommonTempVector);
			flag = MathUtils.Instance.CommonTempVector.DotProduct(AiPerceptionData.SelfEstimationVelocity) > 0.0;
		}
		AiPerceptionData.DistanceBetween = (float)(Vector.Dist(AiPerceptionData.PlayerLocation, AiPerceptionData.SelfLocation) * (double)(flag ? 1f : (-1f)));
		object obj3;
		if (roleDriveVehicleComponent == null || !roleDriveVehicleComponent.IsOnVehicle)
		{
			obj3 = characterActorComponent?.SafeActorVelocityProxy;
		}
		else
		{
			Entity? vehicleEntity = roleDriveVehicleComponent.VehicleEntity;
			obj3 = ((vehicleEntity == null) ? null : vehicleEntity.GetComponent<BaseActorComponent>()?.SafeActorVelocityProxy);
		}
		Vector val = (Vector)obj3;
		AiPerceptionData.PlayerVelocity.DeepCopy(val ?? Vector.ZeroVectorProxy);
		AiPerceptionData.PlayerAbsSpeed = (float)AiPerceptionData.PlayerVelocity.Size();
		AiPerceptionData.SelfSplineMoveData = MoveComp?.GetSplineMoveDynamicSpeedData();
		AiPerceptionData.SelfAbsSpeed = AiPerceptionData.SelfSplineMoveData?.CurrentSpeed ?? 0f;
		AiPerceptionData.DeltaAbsSpeed = (float)((double)AiPerceptionData.SelfAbsSpeed - AiPerceptionData.PlayerVelocity.Size());
		SceneItemMoveComponent? moveComp = MoveComp;
		if (moveComp != null && moveComp.IsMoving)
		{
			AiPerceptionData.SelfKeepMovingTime += delta * 0.001f;
		}
		else
		{
			AiPerceptionData.SelfKeepMovingTime = 0f;
		}
		SundryModel.Instance.GetModuleDebugLevel("AI_RACING_DEBUG");
		_ = 0;
	}

	private void CalcTargetMoveData()
	{
		if (SplineComp == null || AiInfo == null)
		{
			return;
		}
		if (TargetStartMoveParam == null)
		{
			TargetStartMoveParam = new SceneItemMoveComponent.SceneItemSplineMoveAtDynamicSpeedParam(SplineComp)
			{
				InitSpeed = AiInfo.DefaultSpeed,
				TargetSpeed = AiInfo.DefaultSpeed,
				IsCycle = true,
				Acceleration = 0f,
				MaxMoveTimes = -1,
				IsKeepLookAt = true
			};
		}
		if (AiPerceptionData == null)
		{
			return;
		}
		if (TargetEditableParam == null)
		{
			TargetEditableParam = new SceneItemMoveComponent.SceneItemSplineMoveAtDynamicSpeedEditableParam();
		}
		if (LastEditableParam == null)
		{
			LastEditableParam = new SceneItemMoveComponent.SceneItemSplineMoveAtDynamicSpeedEditableParam();
		}
		SceneItemMoveComponent.SceneItemSplineMoveAtDynamicSpeedEditableParam targetEditableParam = TargetEditableParam;
		SceneItemMoveComponent.SceneItemSplineMoveAtDynamicSpeedEditableParam lastEditableParam = LastEditableParam;
		LastEditableParam = targetEditableParam;
		TargetEditableParam = lastEditableParam;
		TargetEditableParam.Clear();
		List<float> list = new List<float>();
		list.Add(AiInfo.DefaultSpeed);
		if (AiInfo.CorrectionByDistanceConfig.Enable)
		{
			TArray<SAiRaceStrategyOneParamFunction> calcTargetSpeedByDistanceBetweenConfig = AiInfo.CorrectionByDistanceConfig.CalcTargetSpeedByDistanceBetweenConfig;
			for (int i = 0; i < calcTargetSpeedByDistanceBetweenConfig.Num(); i++)
			{
				SAiRaceStrategyOneParamFunction func = calcTargetSpeedByDistanceBetweenConfig.Get(i);
				float? num = CalcAiRaceStrategyOneParamFunction(func, AiPerceptionData.DistanceBetween);
				if (num.HasValue)
				{
					list.Add(num.Value);
					break;
				}
			}
		}
		if (AiInfo.CorrectionBySpeedConfig.Enable)
		{
			TArray<SAiRaceStrategyOneParamFunction> calcTargetSpeedByDeltaAbsSpeedConfig = AiInfo.CorrectionBySpeedConfig.CalcTargetSpeedByDeltaAbsSpeedConfig;
			for (int j = 0; j < calcTargetSpeedByDeltaAbsSpeedConfig.Num(); j++)
			{
				SAiRaceStrategyOneParamFunction func2 = calcTargetSpeedByDeltaAbsSpeedConfig.Get(j);
				float? num2 = CalcAiRaceStrategyOneParamFunction(func2, AiPerceptionData.DeltaAbsSpeed);
				if (num2.HasValue)
				{
					list.Add(num2.Value);
					break;
				}
			}
			TArray<SAiRaceStrategyOneParamFunction> calcTargetSpeedByRivalAbsSpeedConfig = AiInfo.CorrectionBySpeedConfig.CalcTargetSpeedByRivalAbsSpeedConfig;
			for (int k = 0; k < calcTargetSpeedByRivalAbsSpeedConfig.Num(); k++)
			{
				SAiRaceStrategyOneParamFunction func3 = calcTargetSpeedByRivalAbsSpeedConfig.Get(k);
				float? num3 = CalcAiRaceStrategyOneParamFunction(func3, AiPerceptionData.PlayerAbsSpeed);
				if (num3.HasValue)
				{
					list.Add(num3.Value);
					break;
				}
			}
		}
		if (AiInfo.CorrectionByTimeConfig.Enable)
		{
			TArray<SAiRaceStrategyOneParamFunction> calcTargetSpeedByRunningTimeConfig = AiInfo.CorrectionByTimeConfig.CalcTargetSpeedByRunningTimeConfig;
			for (int l = 0; l < calcTargetSpeedByRunningTimeConfig.Num(); l++)
			{
				SAiRaceStrategyOneParamFunction func4 = calcTargetSpeedByRunningTimeConfig.Get(l);
				float? num4 = CalcAiRaceStrategyOneParamFunction(func4, AiPerceptionData.SelfKeepMovingTime);
				if (num4.HasValue)
				{
					list.Add(num4.Value);
					break;
				}
			}
		}
		float? num5 = CalcAiRaceStrategyMultiParamFunction(AiInfo.CalcTargetSpeedConfig, list);
		TargetEditableParam.TargetSpeed = num5 ?? AiInfo.DefaultSpeed;
		if (AiPerceptionData.SelfAbsSpeed < TargetEditableParam.TargetSpeed)
		{
			TargetEditableParam.Acceleration = AiInfo.DefaultAcceleration;
		}
		else if (AiPerceptionData.SelfAbsSpeed > TargetEditableParam.TargetSpeed)
		{
			TargetEditableParam.Acceleration = 0f - AiInfo.DefaultDeceleration;
		}
		else
		{
			TargetEditableParam.Acceleration = 0f;
		}
		TargetEditableParam.CurrentSpeed = null;
	}

	private void ApplyTargetMoveData(bool force = false)
	{
		if (MoveComp != null && TargetStartMoveParam != null)
		{
			if (!MoveComp.IsSplineMoving())
			{
				MoveComp.StartSplineMoveAtDynamicSpeedImplement(TargetStartMoveParam);
				SundryModel.Instance.GetModuleDebugLevel("AI_RACING_DEBUG");
				_ = 0;
			}
			if (TargetEditableParam != null && (force || !TargetEditableParam.Equals(LastEditableParam)))
			{
				MoveComp.UpdatePatrolAtDynamicSpeedEditableParam(TargetEditableParam);
			}
		}
	}

	private float? CalcAiRaceStrategyOneParamFunction(SAiRaceStrategyOneParamFunction func, float param)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		FFloatRangeBound lowerBound = func.ParamRange.LowerBound;
		if ((lowerBound.Type == TEnumAsByte<ERangeBoundTypes>.op_Implicit((ERangeBoundTypes)1) && param < lowerBound.Value) || (lowerBound.Type == TEnumAsByte<ERangeBoundTypes>.op_Implicit((ERangeBoundTypes)0) && param <= lowerBound.Value))
		{
			return null;
		}
		FFloatRangeBound upperBound = func.ParamRange.UpperBound;
		if ((upperBound.Type == TEnumAsByte<ERangeBoundTypes>.op_Implicit((ERangeBoundTypes)1) && param > upperBound.Value) || (upperBound.Type == TEnumAsByte<ERangeBoundTypes>.op_Implicit((ERangeBoundTypes)0) && param >= upperBound.Value))
		{
			return null;
		}
		TArray<float> coefficientList = func.CoefficientList;
		int num = coefficientList.Num();
		float? result = null;
		switch (TEnumAsByte<EAiRaceStrategyOneParamFuncType>.op_Implicit(func.FunctionType))
		{
		case EAiRaceStrategyOneParamFuncType.Constant:
			return (num < 1) ? ((float?)null) : new float?(coefficientList.Get(0));
		case EAiRaceStrategyOneParamFuncType.Linear:
			return (num < 2) ? ((float?)null) : new float?(coefficientList.Get(0) * param + coefficientList.Get(1));
		case EAiRaceStrategyOneParamFuncType.Quadratic:
			return (num < 3) ? ((float?)null) : new float?(coefficientList.Get(0) * param * param + coefficientList.Get(1) * param + coefficientList.Get(2));
		case EAiRaceStrategyOneParamFuncType.Comparison:
			if (num >= 4)
			{
				float num2 = coefficientList.Get(0);
				if (param > num2)
				{
					result = coefficientList.Get(1);
				}
				else
				{
					result = ((!(Math.Abs(param - num2) < 1.1754944E-38f)) ? new float?(coefficientList.Get(3)) : new float?(coefficientList.Get(2)));
				}
			}
			break;
		}
		return result;
	}

	private float? CalcAiRaceStrategyMultiParamFunction(SAiRaceStrategyMultiParamFunction func, IList<float> parameters)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (parameters.Count <= 0)
		{
			return null;
		}
		float? num = null;
		switch (TEnumAsByte<EAiRaceStrategyMultiParamFuncType>.op_Implicit(func.FunctionType))
		{
		case EAiRaceStrategyMultiParamFuncType.Min:
			num = float.MaxValue;
			foreach (float parameter in parameters)
			{
				if (parameter < num)
				{
					num = parameter;
				}
			}
			break;
		case EAiRaceStrategyMultiParamFuncType.Max:
			num = float.MinValue;
			foreach (float parameter2 in parameters)
			{
				if (parameter2 > num)
				{
					num = parameter2;
				}
			}
			break;
		case EAiRaceStrategyMultiParamFuncType.Avg:
			num = 0f;
			foreach (float parameter3 in parameters)
			{
				num += parameter3;
			}
			num /= (float)parameters.Count;
			break;
		case EAiRaceStrategyMultiParamFuncType.Sum:
			num = 0f;
			foreach (float parameter4 in parameters)
			{
				num += parameter4;
			}
			break;
		}
		return num;
	}

	public void RegisterAiInfo(BP_AIRaceStrategy_C? config, int splineId)
	{
		AiInfo = config;
		SplineComp = GameSplineModel.Instance.LoadAndGetSplineComponent(splineId, ((ObjectBase)((EntityComponent)this).Entity).Id, EIdType.EntityId);
		SplineActor = GameSplineModel.Instance.GetSplineActorBySplineId(splineId);
		USplineComponent? splineComp = SplineComp;
		if (splineComp != null && ((UnrealObject)splineComp).IsValid())
		{
			TsGameSplineActor? splineActor = SplineActor;
			if (splineActor != null && ((UnrealObject)splineActor).IsValid())
			{
				return;
			}
		}
		Log.Instance.Error((ELogModule)33, (ELogAuthor)40, "[AiRacingMove] Spline获取失败", new ReadOnlySpan<(string, object)>(("SplineEntityId", (object)splineId)));
	}

	public void RefreshAiEnable(bool enable)
	{
		if (AiInfo != null && EnableAiRace != enable)
		{
			EnableAiRace = enable;
			ToggleTick(enable, "RefreshAiEnable");
		}
	}

	public void ToggleTick(bool enable, string reason)
	{
		if (enable && DisableHandle.HasValue)
		{
			((EntityComponent)this).Enable((int?)DisableHandle.Value, reason);
			AiPerceptionData = null;
		}
		else if (!enable && !DisableHandle.HasValue)
		{
			DisableHandle = ((EntityComponent)this).Disable(reason);
			AiPerceptionData = null;
		}
	}

	public string GetDebugString()
	{
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		if (AiPerceptionData != null)
		{
			text += "AiPerceptionData:\n";
			text += $"\t距离: {AiPerceptionData.DistanceBetween:F2}\n";
			text += $"\t玩家速度: {AiPerceptionData.PlayerVelocity.Size():F2}\n";
			text += $"\t速度差值: {AiPerceptionData.DeltaAbsSpeed:F2}\n";
			text += $"\t运动时长: {AiPerceptionData.SelfKeepMovingTime:F2}\n";
			if (AiPerceptionData.SelfSplineMoveData.HasValue)
			{
				text += "\tSplineMoveData:\n";
				text += $"\t\t当前速度: {AiPerceptionData.SelfSplineMoveData.Value.CurrentSpeed:F2}\n";
				text += $"\t\t目标速度: {AiPerceptionData.SelfSplineMoveData.Value.TargetSpeed:F2}\n";
				text += $"\t\t当前加速度: {AiPerceptionData.SelfSplineMoveData.Value.Acceleration:F2}\n";
			}
		}
		return text;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemAiRacingMoveComponent sceneItemAiRacingMoveComponent = (SceneItemAiRacingMoveComponent)(object)componentTemplate;
		if (sceneItemAiRacingMoveComponent.AiInfo == null)
		{
			AiInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AiInfo), "AiInfo"))
		{
			return false;
		}
		if (sceneItemAiRacingMoveComponent.SplineComp == null)
		{
			SplineComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineComp), "SplineComp"))
		{
			return false;
		}
		if (sceneItemAiRacingMoveComponent.SplineActor == null)
		{
			SplineActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineActor), "SplineActor"))
		{
			return false;
		}
		EnableAiRace = sceneItemAiRacingMoveComponent.EnableAiRace;
		DisableHandle = sceneItemAiRacingMoveComponent.DisableHandle;
		if (sceneItemAiRacingMoveComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (sceneItemAiRacingMoveComponent.AiPerceptionData == null)
		{
			AiPerceptionData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AiPerceptionData), "AiPerceptionData"))
		{
			return false;
		}
		if (sceneItemAiRacingMoveComponent.TargetStartMoveParam == null)
		{
			TargetStartMoveParam = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetStartMoveParam), "TargetStartMoveParam"))
		{
			return false;
		}
		if (sceneItemAiRacingMoveComponent.LastEditableParam == null)
		{
			LastEditableParam = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastEditableParam), "LastEditableParam"))
		{
			return false;
		}
		if (sceneItemAiRacingMoveComponent.TargetEditableParam == null)
		{
			TargetEditableParam = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetEditableParam), "TargetEditableParam"))
		{
			return false;
		}
		return true;
	}
}
