using System;
using CSharpScript.Game.World.Define;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class OrbitalCamera : Entity
{
	public SequenceCameraDisplayComponent? DisplayComponent { get; private set; }

	public OrbitalCameraPlayerComponent? PlayerComponent { get; private set; }

	public OrbitalCamera(int id, int index)
		: base(id, index)
	{
	}

	protected override TsGameBudgetGroupConfig StaticGameBudgetConfig()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		return new TsGameBudgetGroupConfig(GameBudgetAllocatorConfigCreator.Instance.TsAlwaysTick2Config);
	}

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		if (((args != null) ? args.GetP1<CameraModelInstance>() : null) == null)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "Invalid CameraModelInstance on Create OrbitalCamera", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		IEntityArgs val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<SequenceCameraDisplayComponent>((int?)null, val))
		{
			return false;
		}
		val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<OrbitalCameraPlayerComponent>((int?)null, val))
		{
			return false;
		}
		((Entity)this).RegisterToGameBudgetController((AActor)null);
		return true;
	}

	protected override bool OnStart()
	{
		DisplayComponent = ((Entity)this).GetComponent<SequenceCameraDisplayComponent>();
		PlayerComponent = ((Entity)this).GetComponent<OrbitalCameraPlayerComponent>();
		return true;
	}

	protected override bool OnClear()
	{
		DisplayComponent = null;
		PlayerComponent = null;
		return true;
	}
}
