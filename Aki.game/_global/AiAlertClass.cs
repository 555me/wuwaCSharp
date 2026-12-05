using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using UnrealEngine;

public class AiAlertClass
{
	public const float MAX_ALERT = 100f;

	private const float ALERT_THRESHOLD = 1f;

	private const int SHOW_UI_FRAMES = 5;

	private Nullable AiAlertInternal;

	private float CurrentValue;

	private float CosLimit;

	private float SquaredDistLimit;

	public UKuroBooleanEventBinder? CallbackEvent;

	private readonly Vector TmpVector = Vector.Create();

	private int ShowUiFrameCount = 5;

	private bool IsAlertState;

	private bool IsFullAlert;

	private bool InAlertRange;

	private CharacterActorComponent? ActorComp;

	private readonly AiController AiController;

	public Nullable AiAlertConfig
	{
		get
		{
			return AiAlertInternal;
		}
		set
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			AiAlertInternal = value;
			if (!value.HasValue)
			{
				return;
			}
			AiAlert value2 = value.Value;
			if (value2.ForwardAngle >= 180f)
			{
				CosLimit = 1f;
			}
			else
			{
				value2 = value.Value;
				CosLimit = (float)Math.Cos(value2.ForwardAngle * ((float)Math.PI / 180f));
			}
			value2 = value.Value;
			if (value2.DecreaseByDist > 0f)
			{
				MathUtils instance = MathUtils.Instance;
				value2 = value.Value;
				float baseIncrease = value2.BaseIncrease;
				value2 = value.Value;
				SquaredDistLimit = (float)instance.Square((double)(baseIncrease / value2.DecreaseByDist));
			}
			else
			{
				SquaredDistLimit = 0f;
				value2 = value.Value;
				if (value2.MaxDist > 0f)
				{
					value2 = value.Value;
					if (value2.AlertnessType == 3)
					{
						MathUtils instance2 = MathUtils.Instance;
						value2 = value.Value;
						SquaredDistLimit = (float)instance2.Square((double)value2.MaxDist);
					}
				}
			}
			value2 = value.Value;
			if (value2.AlertnessType != 2)
			{
				value2 = value.Value;
				if (value2.AlertnessType != 3)
				{
					return;
				}
			}
			if (!AlertMarkModel.Instance.AlertMarkInit)
			{
				AlertMarkModel instance3 = AlertMarkModel.Instance;
				int id = ((ObjectBase)((EntityComponent)ActorComp).Entity).Id;
				AActor? owner = ActorComp.Owner;
				value2 = value.Value;
				int alertnessType = value2.AlertnessType;
				value2 = value.Value;
				instance3.AddPendingMarkInfo(id, owner, (EAlertnessType)alertnessType, value2.ShowDist);
				return;
			}
			value2 = value.Value;
			if (value2.AlertnessType == 2)
			{
				EventSystem.Instance.Emit<int, AActor>(EEventName.AddStalkAlertMark, ((ObjectBase)((EntityComponent)ActorComp).Entity).Id, ActorComp.Owner);
				return;
			}
			value2 = value.Value;
			if (value2.AlertnessType == 3)
			{
				EventSystem instance4 = EventSystem.Instance;
				int id2 = ((ObjectBase)((EntityComponent)ActorComp).Entity).Id;
				AActor? owner2 = ActorComp.Owner;
				value2 = value.Value;
				instance4.Emit<int, AActor, float>(EEventName.AddEavesdropMark, id2, owner2, value2.ShowDist);
			}
		}
	}

	public float AlertValue => CurrentValue;

	public AiAlertClass(AiController aiController)
	{
		AiController = aiController;
	}

	public void Init(CharacterActorComponent actorComp)
	{
		ActorComp = actorComp;
		EventSystem.Instance.AddWithTarget<float>(((EntityComponent)ActorComp).Entity, EEventName.SmartObjectAiAlterNotify, ExtraModifyAlterValue);
	}

	public void Clear()
	{
		CurrentValue = 0f;
		InAlertRange = false;
		IsAlertState = false;
		EventSystem.Instance.Emit(EEventName.RemoveAlterMark, ((ObjectBase)((EntityComponent)AiController.CharActorComp).Entity).Id);
		Entity entity = ((EntityComponent)ActorComp).Entity;
		EventSystem.Instance.Emit(EEventName.RemoveStalkAlertMark, ((ObjectBase)entity).Id);
		EventSystem.Instance.Emit(EEventName.RemoveEavesdropMark, ((ObjectBase)entity).Id);
		EventSystem.Instance.RemoveWithTarget<float>(((EntityComponent)ActorComp).Entity, EEventName.SmartObjectAiAlterNotify, ExtraModifyAlterValue);
	}

	public void Tick(float delta)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		GameModeModel instance = GameModeModel.Instance;
		if (instance != null && instance.IsTeleport)
		{
			CurrentValue = 0f;
			InAlertRange = false;
			IsAlertState = false;
			return;
		}
		if (!AiAlertInternal.HasValue)
		{
			InAlertRange = false;
			return;
		}
		AiAlert value;
		if (CurrentValue == 100f)
		{
			if (AiController.AiHateList.GetCurrentTarget() != null)
			{
				return;
			}
			float currentValue = CurrentValue;
			value = AiAlertInternal.Value;
			CurrentValue = Math.Max(0f, currentValue - delta * value.BaseDecrease * 0.001f);
			{
				foreach (int enemy in AiController.AiPerception.Enemies)
				{
					CharacterBuffComponent component = EntitySystem.Instance.GetComponent<CharacterBuffComponent>(enemy);
					if (component != null && ((EntityComponent)component).Valid)
					{
						component.RemoveBuff(70000049L, -1, "AiAlterClass MaxValue");
					}
				}
				return;
			}
		}
		Vector actorLocationProxy = AiController.CharActorComp.ActorLocationProxy;
		Vector actorForwardProxy = AiController.CharActorComp.ActorForwardProxy;
		float num = 0f;
		if (AiController.AiPerception.Enemies.Count == 0)
		{
			InAlertRange = false;
		}
		foreach (int enemy2 in AiController.AiPerception.Enemies)
		{
			Entity val = EntitySystem.Instance.Get(enemy2);
			if ((int)val.GetComponent<CreatureDataComponent>().GetEntityType() != 0)
			{
				InAlertRange = false;
				continue;
			}
			val.GetComponent<BaseActorComponent>().ActorLocationProxy.Subtraction(actorLocationProxy, TmpVector);
			double num2 = TmpVector.SizeSquared();
			if (SquaredDistLimit > 0f && num2 > (double)SquaredDistLimit)
			{
				InAlertRange = false;
				continue;
			}
			InAlertRange = true;
			float num3 = (float)Math.Sqrt(num2);
			value = AiAlertInternal.Value;
			float baseIncrease = value.BaseIncrease;
			value = AiAlertInternal.Value;
			float num4 = baseIncrease - value.DecreaseByDist * num3;
			if (!(num4 < num))
			{
				if (TmpVector.DotProduct(actorForwardProxy) < (double)(CosLimit * num3))
				{
					float num5 = num4;
					value = AiAlertInternal.Value;
					num4 = num5 * value.BackwardRate;
				}
				if (!(num4 < num))
				{
					num = num4;
				}
			}
		}
		if (num == 0f)
		{
			float currentValue2 = CurrentValue;
			value = AiAlertInternal.Value;
			CurrentValue = Math.Max(0f, currentValue2 - delta * value.BaseDecrease * 0.001f);
		}
		else
		{
			CurrentValue += delta * num * 0.001f;
			if (CurrentValue >= 100f)
			{
				CurrentValue = 100f;
				foreach (int enemy3 in AiController.AiPerception.Enemies)
				{
					CharacterBuffComponent component2 = EntitySystem.Instance.GetComponent<CharacterBuffComponent>(enemy3);
					if (component2 != null && ((EntityComponent)component2).Valid)
					{
						component2.RemoveBuff(70000049L, -1, "AiAlterClass MaxValue");
					}
				}
				if (CallbackEvent != null)
				{
					CallbackEvent.Callback.Broadcast(true);
				}
			}
		}
		ProcessAlertness();
	}

	private void ProcessAlertness()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		AiAlert value = AiAlertConfig.Value;
		switch (value.AlertnessType)
		{
		case 1:
			JudgeAlertState();
			break;
		case 2:
			JudgeTrackingAlertness();
			break;
		case 3:
			JudgeEavesdropAlertness();
			break;
		}
	}

	private void JudgeAlertState()
	{
		if (CurrentValue > 1f && !IsAlertState)
		{
			if (ShowUiFrameCount-- <= 0)
			{
				ShowUiFrameCount = 5;
				IsAlertState = true;
				EventSystem.Instance.Emit<int, Vector, AActor>(EEventName.AddAlterMark, ((ObjectBase)((EntityComponent)AiController.CharActorComp).Entity).Id, Vector.Create(), AiController.CharActorComp.Owner);
			}
		}
		else if (CurrentValue < 1f)
		{
			if (IsAlertState)
			{
				IsAlertState = false;
				EventSystem.Instance.Emit(EEventName.RemoveAlterMark, ((ObjectBase)((EntityComponent)AiController.CharActorComp).Entity).Id);
			}
			ShowUiFrameCount = 5;
		}
	}

	private void JudgeTrackingAlertness()
	{
		Entity entity = ((EntityComponent)ActorComp).Entity;
		if (IsAlertState)
		{
			if (CurrentValue < 1f)
			{
				IsAlertState = false;
				IsFullAlert = false;
				EventSystem.Instance.EmitWithTarget(entity, EEventName.OnStalkAlertLifted);
			}
			else if (CurrentValue >= 100f && !IsFullAlert)
			{
				EventSystem.Instance.Emit(EEventName.OnStalkFound, ((ObjectBase)entity).Id);
				IsFullAlert = true;
			}
		}
		else if (CurrentValue > 1f)
		{
			IsAlertState = true;
			EventSystem.Instance.EmitWithTarget(entity, EEventName.OnStalkAlert);
		}
	}

	private void JudgeEavesdropAlertness()
	{
		if (CurrentValue >= 100f)
		{
			EventSystem.Instance.Emit(EEventName.OnEavesdropFound, ((ObjectBase)((EntityComponent)ActorComp).Entity).Id);
		}
	}

	public void ExtraModifyAlterValue(float value)
	{
		CurrentValue += value;
		CurrentValue = MathUtils.Instance.Clamp(CurrentValue, 0f, 100f);
		ProcessAlertness();
	}

	public bool CheckInAlertRange()
	{
		return InAlertRange;
	}
}
