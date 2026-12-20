using System;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.Audio;

internal sealed class PlayerAudioEnvironment : IStaticVariableResetter
{
	private const int TICK_INTERVAL = 250;

	private const int LOCATION_TOLERANCE = 32;

	private const string ROLE_INTERACT_SHR = "play_amb_role_interact_shr";

	private CharacterActorComponent? ActorComponent;

	private static Vector LocationCache;

	private static double LastLocationTime;

	private double LastTime;

	private bool LastSetDynamicTrace;

	private bool UpdateDynamicTrace;

	private bool ForceUpdateDynamicTrace;

	static PlayerAudioEnvironment()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LastLocationTime = 0.0;
		LocationCache = Vector.Create();
	}

	public static void ResetStaticDefaultValue()
	{
		LastLocationTime = 0.0;
		LocationCache = null;
	}

	public void Bind(EntityHandle entity)
	{
		WorldEntity? entity2 = entity.Entity;
		ActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null);
	}

	public void Tick()
	{
		if (UpdateDynamicTrace)
		{
			UpdateAudioDynamicTrace();
			LastTime = Time.Instance.Now;
		}
		else if (Global.BaseCharacter != null && ActorComponent != null && GameModeModel.Instance.WorldDone && !GameModeModel.Instance.IsTeleport)
		{
			BaseMoveComponent? moveComp = ActorComponent.MoveComp;
			int num = ((moveComp != null && moveComp.IsMoving) ? 50 : 500);
			if (!(Time.Instance.Now - LastTime < (double)num))
			{
				LastTime = Time.Instance.Now;
				SetUpdateAudioDynamicTrace();
			}
		}
	}

	public void UpdatePlayerLocation(CharacterAudioComponent audioComponent, CharacterActorComponent? actorComponent)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (((ObjectBase)((EntityComponent)audioComponent).Entity).Id != Global.BaseCharacter?.EntityId || Time.Instance.Now - LastLocationTime <= 250.0)
		{
			return;
		}
		LastLocationTime = Time.Instance.Now;
		if (actorComponent == null || !((EntityComponent)actorComponent).Valid)
		{
			return;
		}
		Vector actorLocationProxy = actorComponent.ActorLocationProxy;
		if (actorLocationProxy.Equals(LocationCache, 32.0))
		{
			return;
		}
		LocationCache.DeepCopy(actorLocationProxy);
		GameAudioController.Instance.UpdatePlayerLocation(actorLocationProxy);
		FVectorDouble actorLocation = actorComponent.ActorLocation;
		if (audioComponent.GetInAudioShr())
		{
			FName audioShrubTag = audioComponent.GetAudioShrubTag();
			if (audioShrubTag != FNameUtil.NONE)
			{
				AudioSystem.Instance.PostEvent(((object)audioShrubTag/*cast due to constrained. prefix*/).ToString(), (Nullable)new FTransformDouble(ref actorLocation), (Nullable)null);
			}
			else
			{
				AudioSystem.Instance.PostEvent("play_amb_role_interact_shr", (Nullable)new FTransformDouble(ref actorLocation), (Nullable)null);
			}
		}
	}

	public void SetUpdateAudioDynamicTrace(bool force = false)
	{
		ForceUpdateDynamicTrace = force;
		if (!UpdateDynamicTrace)
		{
			UpdateDynamicTrace = true;
			LastSetDynamicTrace = false;
		}
	}

	private void UpdateAudioDynamicTrace()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		UKuroAudioEnvironmentSubsystem audioEnvironmentSubsystem = UKuroAudioStatics.GetAudioEnvironmentSubsystem(Info.Instance.World);
		if (audioEnvironmentSubsystem == null)
		{
			LastSetDynamicTrace = false;
			UpdateDynamicTrace = false;
		}
		else if (!LastSetDynamicTrace)
		{
			if (ActorComponent != null)
			{
				FVectorDouble actorLocation = ActorComponent.ActorLocation;
				audioEnvironmentSubsystem.D_DynamicReverbTrace(ref actorLocation, ForceUpdateDynamicTrace);
				ForceUpdateDynamicTrace = false;
				LastSetDynamicTrace = true;
			}
			else
			{
				UpdateDynamicTrace = false;
			}
		}
		else
		{
			audioEnvironmentSubsystem.DynamicReverbApply();
			LastSetDynamicTrace = false;
			UpdateDynamicTrace = false;
			if (ForceUpdateDynamicTrace)
			{
				SetUpdateAudioDynamicTrace(force: true);
			}
		}
	}

	public void Clear()
	{
		ActorComponent = null;
		LastTime = 0.0;
		LastSetDynamicTrace = false;
		UpdateDynamicTrace = false;
		ForceUpdateDynamicTrace = false;
	}
}
