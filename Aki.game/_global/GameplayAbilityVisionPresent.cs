using CSharpScript.Game.Common.Event;

public class GameplayAbilityVisionPresent(CharacterVisionComponent visionComponent) : GameplayAbilityVisionMorph(visionComponent)
{
	private readonly Vector DangoOriginalPosition = Vector.Create();

	private readonly Rotator DangoOriginalRotation = Rotator.Create();

	private bool NeedResetLocation;

	protected override void SetVisionEnable(bool enable, EntityHandle? visionEntity = null)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (visionEntity == null)
		{
			visionEntity = VisionEntity;
		}
		if (enable)
		{
			NeedResetLocation = true;
			DangoOriginalPosition.DeepCopy(VisionActorComponent.ActorLocationProxy);
			DangoOriginalRotation.DeepCopy(VisionActorComponent.ActorRotationProxy);
			CreatureController.Instance.SetEntityEnable((Entity?)(object)visionEntity.Entity, enable, "GameplayAbilityVisionPresent.SetVisionEnable", sync: true);
		}
		else
		{
			VisionSkillComponent.StopGroup1Skill("驻场声骸技能结束");
			if (NeedResetLocation)
			{
				VisionActorComponent.SetActorLocationAndRotation(DangoOriginalPosition.ToUeVector(false), DangoOriginalRotation.ToUeRotator(), "驻场声骸消失时恢复原来的位置");
			}
			NeedResetLocation = true;
			VisionBuffComponent.AddBuff(1900000017L, new AddBuffParam
			{
				InstigatorId = VisionBuffComponent.CreatureDataId,
				Reason = "驻场声骸归位时的材质和粒子"
			});
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomEnableStateChange, enable);
	}

	protected override bool NeedNoAi()
	{
		return false;
	}

	protected override bool NeedNoActive()
	{
		return false;
	}

	protected override void OnTeleportStart()
	{
		NeedResetLocation = false;
	}
}
