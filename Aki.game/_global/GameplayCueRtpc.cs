using System;

public class GameplayCueRtpc : GameplayCueMagnitude
{
	private bool DisableByTeammate;

	private BaseActorComponent? ActorComp;

	private string? RtpcKey;

	private bool SendZeroOnDestroy;

	protected override void OnInit()
	{
		base.OnInit();
		RtpcKey = ((CueConfig.ParametersLength > 0) ? CueConfig.Parameters(0) : string.Empty);
		SendZeroOnDestroy = CueConfig.ParametersLength > 1 && CueConfig.Parameters(1) == "1";
		WorldEntity? entity = EntityHandle.Entity;
		CreatureDataComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		DisableByTeammate = CreatureModel.Instance.GetPlayerId() != obj?.GetPlayerId();
		if (!DisableByTeammate)
		{
			WorldEntity? entity2 = EntityHandle.Entity;
			ActorComp = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
		}
	}

	protected override bool UseMagnitude()
	{
		if (DisableByTeammate)
		{
			return false;
		}
		return base.UseMagnitude();
	}

	protected override void OnDestroy()
	{
		if (SendZeroOnDestroy)
		{
			SetRtpcValue(0f);
		}
		ActorComp = null;
		base.OnDestroy();
	}

	protected override void OnSetMagnitude(float normalizedValue)
	{
		SetRtpcValue(normalizedValue);
	}

	protected override float Normalize()
	{
		return Value;
	}

	private void SetRtpcValue(float value)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null)
		{
			AudioSystem.Instance.SetRtpcValue(RtpcKey, value, (Nullable)new SetRtpcValueArgs
			{
				Actor = ActorComp.Owner
			});
		}
	}
}
