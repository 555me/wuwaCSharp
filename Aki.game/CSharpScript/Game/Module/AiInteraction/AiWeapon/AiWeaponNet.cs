using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.NewWorld.SceneItem;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.AiInteraction.AiWeapon;

public class AiWeaponNet
{
	private const int MAX_SPEED_SIZE = 600;

	public void RegisterNet()
	{
		Net.Instance.Register((ENotifyMessageId)15700, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			HoldWeaponNotify response = (HoldWeaponNotify)msg;
			OnHoldWeaponNotify(response);
		}));
	}

	public void UnRegisterNet()
	{
		Net.Instance.UnRegister((ENotifyMessageId)15700);
	}

	private void OnHoldWeaponNotify(HoldWeaponNotify response)
	{
		long creatureDataId = MathUtils.Instance.LongToNumber(response.EntityId);
		EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
		if (entity == null)
		{
			return;
		}
		WorldEntity? entity2 = entity.Entity;
		CharacterWeaponComponent characterWeaponComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterWeaponComponent>() : null);
		if (characterWeaponComponent != null)
		{
			if (response.WeaponConfId != 0)
			{
				characterWeaponComponent.RegisterCharacterDropWeaponEvent(response.WeaponConfId);
				characterWeaponComponent.ChangeWeaponByWeaponByConfigId(response.WeaponConfId);
			}
			else
			{
				characterWeaponComponent.ClearWeaponForAi();
			}
		}
	}

	public bool SendHoldWeaponPushOnSafe(int entityId, int itemEntityId)
	{
		Entity val = EntitySystem.Instance.Get(itemEntityId);
		if (val == null)
		{
			return false;
		}
		if (val.GetComponent<SceneItemAiInteractionComponent>().CanBeUsed())
		{
			return SendHoldWeaponPush(entityId, itemEntityId);
		}
		return false;
	}

	public bool SendHoldWeaponPush(int entityId, int itemEntityId)
	{
		HoldWeaponPush val = HoldWeaponPush.Create();
		val.EntityId = GetCreateDataId(entityId);
		val.WeaponEntityId = GetCreateDataId(itemEntityId);
		Net.Instance.Send((EPushMessageId)24879, (IMessage)(object)val);
		return true;
	}

	public bool SendDiscardWeaponPush(CharacterWeaponComponent weaponComp)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		if (weaponComp.AiWeaponConfigId == 0)
		{
			return false;
		}
		SWeaponSocketItem weaponConfigByConfigId = AiWeaponModel.Instance.GetWeaponConfigByConfigId(weaponComp.AiWeaponConfigId, ((EntityComponent)weaponComp).Entity);
		if ((UnrealScriptStructProxy)(object)weaponConfigByConfigId == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		DiscardWeaponRequest val = DiscardWeaponRequest.Create();
		MovementInformation val2 = MovementInformation.Create();
		val.EntityId = GetCreateDataId(((ObjectBase)((EntityComponent)weaponComp).Entity).Id);
		CharacterActorComponent component = ((EntityComponent)weaponComp).Entity.GetComponent<CharacterActorComponent>();
		CharacterHitComponent component2 = ((EntityComponent)weaponComp).Entity.GetComponent<CharacterHitComponent>();
		Vector val3 = null;
		if (component2.GetHitData() != null)
		{
			val3 = Vector.Create((IVector)(object)component2.GetHitData().HitPosition);
		}
		else
		{
			val3 = Vector.Create((IVector)(object)component.ActorLocation);
			Vector val4 = val3;
			val4.Z -= 50.0;
		}
		Vector val5 = Vector.Create((IVector)(object)component.ActorLocation);
		val5.SubtractionEqual(val3);
		val5.X *= 100.0;
		val5.Y *= 100.0;
		val5.Z *= 5.0;
		val5.X = CalculateWeight(val5.X);
		val5.Y = CalculateWeight(val5.Y);
		val5.Z = Math.Abs(CalculateWeight(val5.Z));
		FVectorDouble val6 = ((USceneComponent)((ACharacter)component.Actor).Mesh).D_GetSocketLocation(weaponConfigByConfigId.DropSocket);
		Rotator val7 = Rotator.Create();
		val5.Rotation((IRotator)(object)val7);
		val2.Location = Vector.Create();
		val2.Location.X = (float)val6.X;
		val2.Location.Y = (float)val6.Y;
		val2.Location.Z = (float)val6.Z;
		val2.Rotation = Rotator.Create();
		val2.Rotation.Roll = val7.Roll;
		val2.Rotation.Pitch = val7.Pitch;
		val2.Rotation.Yaw = val7.Yaw;
		val2.LinearVelocity = Vector.Create();
		val2.LinearVelocity.X = (float)val5.X;
		val2.LinearVelocity.Y = (float)val5.Y;
		val2.LinearVelocity.Z = (float)val5.Z;
		val.MovementInformation = val2;
		Net.Instance.Call((ERequestMessageId)18527, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? _, CallbackStatus? _) =>
		{
		}), 0);
		return true;
	}

	private long GetCreateDataId(int entityId)
	{
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId);
		return MathUtils.Instance.NumberToLong(creatureDataId);
	}

	public double CalculateWeight(double size)
	{
		double num = Math.Abs(size);
		int num2 = ((size > 0.0) ? 1 : (-1));
		int num3 = 600;
		num = MathUtils.Instance.Clamp(num, 0.0, (double)num3);
		return ((double)num3 - num) * (double)num2;
	}
}
