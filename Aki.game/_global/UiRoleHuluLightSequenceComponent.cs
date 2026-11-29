using System;
using UnrealEngine;

public class UiRoleHuluLightSequenceComponent : UiModelComponentBase, IUiModelVisible
{
	private UiModelActorComponent? ActorComponent;

	private ULevelSequencePlayer? LevelSequencePlayer;

	private ALevelSequenceActor? SequenceActor;

	private int HandleId = -1;

	protected override void OnInit()
	{
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
	}

	private void CreateLevelSequencePlayer()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("LevelSequence_HuluLight");
		HandleId = ResourceSystem.Instance.LoadAsync<ULevelSequence>(resourcePath, (Action<ULevelSequence, string>)((ULevelSequence? levelSequenceObject, string _) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			if (ObjectUtils.IsValid((UObject)(object)levelSequenceObject))
			{
				FMovieSceneSequencePlaybackSettings val = new FMovieSceneSequencePlaybackSettings();
				val.bRestoreState = true;
				val.bPauseAtEnd = true;
				AActor val2 = ActorSystem.Instance.Spawn(ALevelSequenceActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null);
				SequenceActor = (ALevelSequenceActor?)(object)((val2 is ALevelSequenceActor) ? val2 : null);
				SequenceActor.PlaybackSettings = val;
				SequenceActor.SetSequence(levelSequenceObject);
				LevelSequencePlayer = SequenceActor.SequencePlayer;
				if (LevelSequencePlayer != null)
				{
					PlayLightSequence();
				}
			}
		}), 100, "Ui.UiSceneModel");
	}

	public void PlayLightSequence()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (LevelSequencePlayer != null)
		{
			SequenceActor.bOverrideInstanceData = true;
			UObject defaultInstanceData = SequenceActor.DefaultInstanceData;
			UObject obj = ((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
			Vector location = Transform.Create((ITransform)(object)((USceneComponent)ActorComponent.MainMeshComponent).D_GetSocketTransform(CharacterNameDefines.Instance.GLIDEING_SOCKETNAME, (ERelativeTransformSpace)0)).GetLocation();
			Transform val = Transform.Create();
			val.SetLocation((IVector)(object)location);
			((UDefaultLevelSequenceInstanceData)obj).TransformOrigin = val.ToUeTransformOld();
			((UMovieSceneSequencePlayer)LevelSequencePlayer).Play();
		}
		else if (HandleId == -1)
		{
			CreateLevelSequencePlayer();
		}
	}

	public void StopLightSequence()
	{
		if (LevelSequencePlayer != null)
		{
			((UMovieSceneSequencePlayer)LevelSequencePlayer).Stop();
		}
		else if (HandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(HandleId);
			HandleId = -1;
		}
	}

	protected override void OnEnd()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		StopLightSequence();
		ALevelSequenceActor tmp = SequenceActor;
		TimerSystem.Instance.Next((TTimerAction)((float delta) =>
		{
			ActorSystem.Instance.Put("UiRoleHuluLightSequenceComponent.OnEnd", (AActor)(object)tmp, (TClearFunction)null);
		}), (Stat)null, (string)null);
		LevelSequencePlayer = null;
		SequenceActor = null;
	}

	public void OnModelVisibleChange(bool visible)
	{
		if (!visible)
		{
			StopLightSequence();
		}
	}
}
