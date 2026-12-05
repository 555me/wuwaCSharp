using System;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GongduolaInputComponent : VehicleInputComponent
{
	private const int SKILL_ID_RIDER_SHARING = 100034;

	public float TurningForceInputFactor;

	public float TurnForwardInputMinX;

	public float TurnBackwardInputMaxX;

	public float MaxForwardThreshold = 1f;

	public float MaxRightThreshold = 1f;

	protected Vector LastInput = Vector.Create();

	protected Vector TmpVector1 = Vector.Create();

	protected Vector TmpVector2 = Vector.Create();

	protected ITagTask? TagEventChangeRoll1;

	protected ITagTask? TagEventChangeRoll2;

	protected ITagTask? TagEventChangeRoll3;

	protected ITagTask? TagEventSprint;

	protected new GongduolaPerformComponent? PerformComp => base.PerformComp as GongduolaPerformComponent;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override void UpdateVehicleInputDirectAndFacing()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UpdateMoveCache();
		InputAdjusted(TmpVector1);
		ActorComp.Value.Switch((Action<CharacterActorComponent>)((CharacterActorComponent t1) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			t1.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector1), clearGravityDirect: true, EInputDirectSpace.Relative);
		}), (Action<VehicleActorComponent>)((VehicleActorComponent t2) =>
		{
			t2.SetInputDirect((IVector)(object)TmpVector1, clearGravityDirect: true, EInputDirectSpace.Relative);
		}));
		SetInputFacingFromInputDirect();
	}

	protected override void SetInputFacingFromInputDirect(bool clearWhenNoInput = true)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		if (MoveDirectionCache.X < 0.0)
		{
			MoveDirectionCache.UnaryNegation(TempVector);
			Rotator val = ActorComp.Value.Match<Rotator>((Func<CharacterActorComponent, Rotator>)((CharacterActorComponent t1) => t1.ActorRotationProxy), (Func<VehicleActorComponent, Rotator>)((VehicleActorComponent t2) => t2.ActorRotationProxy));
			TempRotator.DeepCopy(val);
			GravityUtils.Instance.GetQuatFromRotatorAndGravityForActor((BaseActorComponent)ActorComp.Value.GetValue(), TempRotator, TempQuat);
			TempQuat.RotateVector(TempVector, TmpVector1);
			ActorComp.Value.Switch((Action<CharacterActorComponent>)((CharacterActorComponent t1) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				t1.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TmpVector1));
			}), (Action<VehicleActorComponent>)((VehicleActorComponent t2) =>
			{
				t2.SetInputFacing(TmpVector1);
			}));
			return;
		}
		Vector vector = ActorComp.Value.Match<Vector>((Func<CharacterActorComponent, Vector>)((CharacterActorComponent t1) => t1.InputDirectProxy), (Func<VehicleActorComponent, Vector>)((VehicleActorComponent t2) => t2.InputDirectProxy));
		if (GravityUtils.Instance.GetPlanarSizeSquared2dForActor((BaseActorComponent)ActorComp.Value.GetValue(), vector) > 1E-08)
		{
			ActorComp.Value.Switch((Action<CharacterActorComponent>)((CharacterActorComponent t1) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				t1.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)GetWorldMoveDirectionCache()));
			}), (Action<VehicleActorComponent>)((VehicleActorComponent t2) =>
			{
				t2.SetInputFacing(GetWorldMoveDirectionCache());
			}));
		}
		else if (clearWhenNoInput)
		{
			ActorComp.Value.Switch((Action<CharacterActorComponent>)((CharacterActorComponent t1) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				t1.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)t1.ActorForwardProxy));
			}), (Action<VehicleActorComponent>)((VehicleActorComponent t2) =>
			{
				t2.SetInputFacing(t2.ActorForwardProxy);
			}));
		}
	}

	protected void InputAdjusted(Vector output)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		output.DeepCopy(MoveVectorCache);
		double num = Math.Abs(MoveVectorCache.X);
		int num2 = ((!(MoveVectorCache.X < 0.0)) ? 1 : (-1));
		double num3 = Math.Abs(MoveVectorCache.Y);
		int num4 = ((!(MoveVectorCache.Y < 0.0)) ? 1 : (-1));
		int num5;
		float num6;
		if (TurningForceInputFactor != 0f && num3 != 0.0)
		{
			Vector val = ActorComp.Value.Match<Vector>((Func<CharacterActorComponent, Vector>)((CharacterActorComponent t1) => t1.ActorVelocityProxy), (Func<VehicleActorComponent, Vector>)((VehicleActorComponent t2) => t2.ActorVelocityProxy));
			Vector val2 = ActorComp.Value.Match<Vector>((Func<CharacterActorComponent, Vector>)((CharacterActorComponent t1) => t1.ActorForwardProxy), (Func<VehicleActorComponent, Vector>)((VehicleActorComponent t2) => t2.ActorForwardProxy));
			GongduolaPerformComponent? performComp = PerformComp;
			if (performComp == null || !performComp.IsBeingImpacted)
			{
				num5 = ((Vector.DotProduct(val, val2) >= 0.0) ? 1 : 0);
				if (num5 == 0)
				{
					num6 = TurnBackwardInputMaxX;
					goto IL_0169;
				}
			}
			else
			{
				num5 = 1;
			}
			num6 = 1f;
			goto IL_0169;
		}
		goto IL_01c5;
		IL_01c5:
		if (num >= (double)MaxForwardThreshold)
		{
			output.X = num2;
		}
		if (num3 >= (double)MaxRightThreshold)
		{
			output.Y = num4;
		}
		if (Info.Instance.IsInGamepad() && output.Y * LastInput.Y < 0.0)
		{
			output.Y = 0.0;
		}
		LastInput.DeepCopy(output);
		return;
		IL_0169:
		float num7 = num6;
		float num8 = ((num5 != 0) ? TurnForwardInputMinX : (-1f));
		float num9 = ((num5 != 0) ? 1 : (-1));
		if (output.X < (double)num8)
		{
			num9 = -1f;
		}
		else if (output.X > (double)num7)
		{
			num9 = 1f;
		}
		output.X = (double)num9 * Math.Max(num, num3 * (double)TurningForceInputFactor);
		goto IL_01c5;
	}

	protected override void ExecuteSprint(SInputCommand command)
	{
		((EntityComponent)this).Entity.GetComponent<GongduolaPerformComponent>()?.TryEnterSprint();
	}

	protected override void ExecuteSkill(SInputCommand command)
	{
		switch (command.IntValue)
		{
		case 210012:
			PhotographController.Instance.PhotographFastScreenShot();
			break;
		case 100034:
		{
			GongduolaPerformComponent component = ((EntityComponent)this).Entity.GetComponent<GongduolaPerformComponent>();
			if (component == null || !component.CheckIfCanRiderSharing())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Text_GongDuoLaCarpoolingForbid_Text");
				break;
			}
			VehicleMoveComponent component2 = ((EntityComponent)this).Entity.GetComponent<VehicleMoveComponent>();
			if (component2 != null && component2.IsMoving)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ShipTogetherViewCanNotOpenWhenMoving");
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.ShipTogetherView);
			}
			break;
		}
		}
	}

	protected override void AddBlockEvents()
	{
		base.AddBlockEvents();
		TagEventSprint = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.禁止冲刺"], EInputAction.闪避);
		TagEventChangeRoll1 = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止切换角色1"], EInputAction.切换角色1);
		TagEventChangeRoll2 = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止切换角色2"], EInputAction.切换角色2);
		TagEventChangeRoll3 = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止切换角色3"], EInputAction.切换角色3);
	}

	protected override void RemoveBlockActionEvents()
	{
		base.RemoveBlockActionEvents();
		TagEventSprint?.EndTask();
		TagEventChangeRoll1.EndTask();
		TagEventChangeRoll2.EndTask();
		TagEventChangeRoll3.EndTask();
	}

	protected override void InitPassengerInputForbidTagInfo()
	{
		base.InitPassengerInputForbidTagInfo();
		PassengerInputForbidTagArray.Add(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止切换角色1"]);
		PassengerInputForbidTagArray.Add(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止切换角色2"]);
		PassengerInputForbidTagArray.Add(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止切换角色3"]);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		GongduolaInputComponent gongduolaInputComponent = (GongduolaInputComponent)(object)componentTemplate;
		TurningForceInputFactor = gongduolaInputComponent.TurningForceInputFactor;
		TurnForwardInputMinX = gongduolaInputComponent.TurnForwardInputMinX;
		TurnBackwardInputMaxX = gongduolaInputComponent.TurnBackwardInputMaxX;
		MaxForwardThreshold = gongduolaInputComponent.MaxForwardThreshold;
		MaxRightThreshold = gongduolaInputComponent.MaxRightThreshold;
		if (gongduolaInputComponent.LastInput == null)
		{
			LastInput = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastInput), "LastInput"))
		{
			return false;
		}
		if (gongduolaInputComponent.TmpVector1 == null)
		{
			TmpVector1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector1), "TmpVector1"))
		{
			return false;
		}
		if (gongduolaInputComponent.TmpVector2 == null)
		{
			TmpVector2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector2), "TmpVector2"))
		{
			return false;
		}
		if (gongduolaInputComponent.TagEventChangeRoll1 == null)
		{
			TagEventChangeRoll1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventChangeRoll1), "TagEventChangeRoll1"))
		{
			return false;
		}
		if (gongduolaInputComponent.TagEventChangeRoll2 == null)
		{
			TagEventChangeRoll2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventChangeRoll2), "TagEventChangeRoll2"))
		{
			return false;
		}
		if (gongduolaInputComponent.TagEventChangeRoll3 == null)
		{
			TagEventChangeRoll3 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventChangeRoll3), "TagEventChangeRoll3"))
		{
			return false;
		}
		if (gongduolaInputComponent.TagEventSprint == null)
		{
			TagEventSprint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventSprint), "TagEventSprint"))
		{
			return false;
		}
		return true;
	}
}
