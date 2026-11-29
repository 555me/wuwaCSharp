using UnrealEngine;

public static class ActorPoolGuard
{
	public static bool CleanActorBeforeEnPool(AActor actor, TClearFunction? clearFunc = null)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (clearFunc != null)
		{
			clearFunc(actor);
		}
		else
		{
			ALevelSequenceActor val = (ALevelSequenceActor)(object)((actor is ALevelSequenceActor) ? actor : null);
			if (val != null)
			{
				ClearSequenceActor(val);
			}
			else
			{
				actor.D_K2_SetActorTransform(new FTransformDouble(), bSweep: false, null, bTeleport: true);
				UKuroActorManager.ClearAcquiredComponents(actor);
				UKuroActorManager.ResetDelegates(actor);
				actor.K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
				actor.SetActorHiddenInGame(true);
				TArray<UActorComponent> val2 = actor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UActorComponent.StaticClass()));
				for (int i = 0; i < val2.Num(); i++)
				{
					if (!((UnrealObject)val2.Get(i)).IsValid())
					{
						Log.Instance.Error((ELogModule)6, (ELogAuthor)94, "ActorPoolGuard.CleanActorBeforeEnPool: component is invalid", ("actor", (object)((UnrealUObject)actor).GetName()));
					}
					else
					{
						UKuroActorManager.UnregisterComponent(val2.Get(i));
					}
				}
				actor.SetActorTickEnabled(false);
				actor.SetActorEnableCollision(false);
			}
		}
		return true;
	}

	public static bool PrepareActorBeforeDePool(AActor actor)
	{
		if (!UKuroActorManager.ResetActorToDefault(actor))
		{
			return false;
		}
		actor.SetActorEnableCollision(true);
		UKuroActorManager.ResetUberGraph((UObject)(object)actor);
		return true;
	}

	public static void ClearSequenceActor(ALevelSequenceActor actor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		actor.PlaybackSettings = new FMovieSceneSequencePlaybackSettings();
		actor.ResetBindings();
		((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)actor.SequencePlayer).OnFinished).Clear();
		((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)actor.SequencePlayer).OnPlay).Clear();
		((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)actor.SequencePlayer).OnStop).Clear();
		((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)actor.SequencePlayer).OnPause).Clear();
		((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)actor.SequencePlayer).OnPlayReverse).Clear();
		((FMulticastScriptDelegate)actor.SequencePlayer.OnCameraCut).Clear();
		actor.bOverrideInstanceData = false;
		UObject defaultInstanceData = actor.DefaultInstanceData;
		UDefaultLevelSequenceInstanceData val = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
		if (val != null)
		{
			val.TransformOrigin = new FTransform();
			val.TransformOriginActor = null;
		}
		actor.SetSequence(UKuroActorManager.GetDummySequence());
	}
}
