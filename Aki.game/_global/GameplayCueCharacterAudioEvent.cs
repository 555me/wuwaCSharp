using System;

public class GameplayCueCharacterAudioEvent : GameplayCueBase
{
	private enum EAudioIndex
	{
		StartAtActive = 1,
		StartAtInactive,
		StopAtActive,
		StopAtInactive,
		Enable,
		Disable,
		EnableAtFirstActive
	}

	private bool HasStartAtActive;

	private bool IsForbidTeammate;

	private bool DisableByTeammate;

	protected override void OnCreate()
	{
		IsForbidTeammate = CueConfig.ParametersLength > 0 && CueConfig.Parameters(0) == "1";
		if (IsForbidTeammate)
		{
			WorldEntity? entity = EntityHandle.Entity;
			CreatureDataComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
			DisableByTeammate = CreatureModel.Instance.GetPlayerId() != obj?.GetPlayerId();
		}
		else
		{
			DisableByTeammate = false;
		}
		if (!DisableByTeammate)
		{
			WorldEntity? entity2 = EntityHandle.Entity;
			if (entity2 != null && ((Entity)entity2).Active)
			{
				PlayAudio(EAudioIndex.StartAtActive);
				HasStartAtActive = true;
			}
			else
			{
				PlayAudio(EAudioIndex.StartAtInactive);
			}
		}
	}

	public override void OnEnable()
	{
		if (DisableByTeammate)
		{
			return;
		}
		if (!HasStartAtActive)
		{
			HasStartAtActive = true;
			if (PlayAudio(EAudioIndex.EnableAtFirstActive))
			{
				return;
			}
		}
		PlayAudio(EAudioIndex.Enable);
	}

	public override void OnDisable()
	{
		if (!DisableByTeammate)
		{
			PlayAudio(EAudioIndex.Disable);
		}
	}

	protected override void OnDestroy()
	{
		if (!DisableByTeammate)
		{
			WorldEntity? entity = EntityHandle.Entity;
			PlayAudio((entity != null && ((Entity)entity).Active) ? EAudioIndex.StopAtActive : EAudioIndex.StopAtInactive);
		}
	}

	private bool PlayAudio(EAudioIndex index)
	{
		string text = (((int)index < CueConfig.ParametersLength) ? CueConfig.Parameters((int)index) : null);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (IsForbidTeammate)
		{
			AudioSystem.Instance.PostEvent(text);
		}
		else
		{
			WorldEntity? entity = EntityHandle.Entity;
			CharacterAudioComponent characterAudioComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAudioComponent>() : null);
			if (characterAudioComponent == null)
			{
				return false;
			}
			AudioSystem.Instance.PostEvent(text, characterAudioComponent.GetAkComponent(), (Nullable)null);
		}
		return true;
	}
}
