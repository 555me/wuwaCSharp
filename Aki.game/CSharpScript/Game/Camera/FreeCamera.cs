using System;
using CSharpScript.Game.World.Define;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class FreeCamera : Entity
{
	public FreeCameraLogicComponent? LogicComponent { get; private set; }

	public FreeCameraDisplayComponent? DisplayComponent { get; private set; }

	public FreeCameraInputComponent? InputComponent { get; private set; }

	public FreeCamera(int id, int index)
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
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "Invalid CameraModelInstance on Create FreeCamera", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		IEntityArgs val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<FreeCameraLogicComponent>((int?)null, val))
		{
			return false;
		}
		val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<FreeCameraDisplayComponent>((int?)null, val))
		{
			return false;
		}
		val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<FreeCameraInputComponent>((int?)null, val))
		{
			return false;
		}
		((Entity)this).RegisterToGameBudgetController((AActor)null);
		return true;
	}

	protected override bool OnStart()
	{
		LogicComponent = ((Entity)this).GetComponent<FreeCameraLogicComponent>();
		DisplayComponent = ((Entity)this).GetComponent<FreeCameraDisplayComponent>();
		InputComponent = ((Entity)this).GetComponent<FreeCameraInputComponent>();
		return true;
	}

	protected override bool OnClear()
	{
		LogicComponent = null;
		DisplayComponent = null;
		InputComponent = null;
		return true;
	}
}
