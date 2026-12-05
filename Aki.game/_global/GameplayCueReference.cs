using System;
using System.Collections.Generic;

public class GameplayCueReference : GameplayCueBase
{
	private enum EOtherEntityType
	{
		None = -1,
		Vehicle
	}

	private EOtherEntityType OtherEntityType = EOtherEntityType.None;

	private readonly List<long> ReferenceCueConfigIds = new List<long>();

	private readonly List<int> ReferenceCueHandles = new List<int>();

	private WeakReference<BaseGameplayCueComponent>? OtherEntityCueComp;

	protected override void OnInit()
	{
		int parametersLength = CueConfig.ParametersLength;
		if (parametersLength > 0)
		{
			OtherEntityType = (EOtherEntityType)int.Parse(CueConfig.Parameters(0));
		}
		if (parametersLength > 1)
		{
			string[] array = CueConfig.Parameters(1).Split('#');
			foreach (string s in array)
			{
				ReferenceCueConfigIds.Add(long.Parse(s));
			}
		}
	}

	protected override void OnCreate()
	{
		if (ReferenceCueConfigIds.Count <= 0)
		{
			return;
		}
		BaseGameplayCueComponent gameplayCueComponent = GetGameplayCueComponent();
		if (gameplayCueComponent == null)
		{
			return;
		}
		OtherEntityCueComp = new WeakReference<BaseGameplayCueComponent>(gameplayCueComponent);
		foreach (long referenceCueConfigId in ReferenceCueConfigIds)
		{
			int num = gameplayCueComponent.AddCue(referenceCueConfigId, new GameplayCueParam
			{
				Instant = IsInstant
			});
			if (num != 0 && num != -1)
			{
				ReferenceCueHandles.Add(num);
			}
		}
	}

	protected override void OnDestroy()
	{
		if (ReferenceCueHandles.Count > 0 && OtherEntityCueComp != null && OtherEntityCueComp.TryGetTarget(out BaseGameplayCueComponent target))
		{
			foreach (int referenceCueHandle in ReferenceCueHandles)
			{
				target.RemoveCueByHandle(referenceCueHandle);
			}
		}
		ReferenceCueConfigIds.Clear();
		ReferenceCueHandles.Clear();
		OtherEntityCueComp = null;
	}

	private BaseGameplayCueComponent? GetGameplayCueComponent()
	{
		if (OtherEntityType == EOtherEntityType.Vehicle)
		{
			WorldEntity? entity = EntityHandle.Entity;
			if (entity == null)
			{
				return null;
			}
			CharacterDriveVehicleComponent component = ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>();
			if (component == null)
			{
				return null;
			}
			Entity? vehicleEntity = component.VehicleEntity;
			if (vehicleEntity == null)
			{
				return null;
			}
			return vehicleEntity.GetComponent<BaseGameplayCueComponent>();
		}
		return null;
	}
}
