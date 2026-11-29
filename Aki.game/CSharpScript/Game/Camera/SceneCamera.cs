using System;
using CSharpScript.Game.World.Define;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class SceneCamera : Entity
{
	public AActor? CameraActor => (AActor?)(object)DisplayComponent?.CineCamera;

	public SceneCameraDisplayComponent? DisplayComponent { get; private set; }

	public SceneCameraPlayerComponent? PlayerComponent { get; private set; }

	public SceneCameraInputComponent? InputComponent { get; private set; }

	public SceneCamera(int id, int index)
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
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "Invalid CameraModelInstance on Create SceneCamera", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		IEntityArgs val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<SceneCameraDisplayComponent>((int?)null, val))
		{
			return false;
		}
		val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<SceneCameraPlayerComponent>((int?)null, val))
		{
			return false;
		}
		val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<SceneCameraInputComponent>((int?)null, val))
		{
			return false;
		}
		((Entity)this).RegisterToGameBudgetController((AActor)null);
		return true;
	}

	protected override bool OnStart()
	{
		DisplayComponent = ((Entity)this).GetComponent<SceneCameraDisplayComponent>();
		PlayerComponent = ((Entity)this).GetComponent<SceneCameraPlayerComponent>();
		InputComponent = ((Entity)this).GetComponent<SceneCameraInputComponent>();
		return true;
	}

	protected override bool OnClear()
	{
		DisplayComponent = null;
		PlayerComponent = null;
		InputComponent = null;
		return true;
	}
}
