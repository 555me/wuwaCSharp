using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Audio;
using UnrealEngine;

public class HitStaticFunction
{
	public static void PlayHitAudio(ELoadEffectResult result, int handle, string? audioEvent, ERoleAudioPriorityType fromPrimaryRole)
	{
		if (result == ELoadEffectResult.Success)
		{
			PlayHitAudioByActor(EffectSystem.Instance.GetSureEffectActor(handle), audioEvent, fromPrimaryRole);
		}
	}

	public static void PlayHitAudioByActor(AActor? actor, string? audioEvent, ERoleAudioPriorityType fromPrimaryRole)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (audioEvent != null && !StringUtils.IsBlank(audioEvent) && !EffectAudioController.Instance.CheckHitEffectCooldownTime(EHitEffectType.BulletHitEffect, audioEvent))
		{
			EffectAudioController.Instance.AddPlayEffectAudio(OneOf<UEffectModelAudio, string>.op_Implicit(audioEvent), OneOf<AActor, FTransformDouble>.op_Implicit((actor != null) ? actor.D_GetTransform() : default(FTransformDouble)), EHitEffectType.BulletHitEffect, (fromPrimaryRole != ERoleAudioPriorityType.PlayerControl) ? ERoleAudioPriorityType.OtherControl : ERoleAudioPriorityType.PlayerControl, null, true);
			_ = BulletConstant.Instance.OpenHitActorLog;
		}
	}

	public static EffectContext? CreateEffectContext(Entity? attacker, bool disablePostProcess)
	{
		if (attacker == null)
		{
			return null;
		}
		CharacterAudioComponent component = attacker.GetComponent<CharacterAudioComponent>();
		BaseActorComponent component2 = attacker.GetComponent<BaseActorComponent>();
		EffectContext effectContext = null;
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			effectContext = ((component == null) ? new EffectContext() : new EffectAudioContext
			{
				FromPrimaryRole = (component.CurrentPriority == ERoleAudioPriorityType.PlayerControl)
			});
			effectContext.SourceObject = (UObject?)(object)component2.Owner;
			effectContext.EntityId = ((ObjectBase)attacker).Id;
			effectContext.DisablePostProcess = disablePostProcess;
		}
		return effectContext;
	}
}
