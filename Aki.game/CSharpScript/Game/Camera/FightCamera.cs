using System;
using CSharpScript.Game.World.Define;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class FightCamera : Entity
{
	public FightCameraLogicComponent? LogicComponent { get; private set; }

	public FightCameraDisplayComponent? DisplayComponent { get; private set; }

	public FightCamera(int id, int index)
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
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "Invalid CameraModelInstance on Create FightCamera", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		IEntityArgs val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<FightCameraLogicComponent>((int?)null, val))
		{
			return false;
		}
		val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<FightCameraDisplayComponent>((int?)null, val))
		{
			return false;
		}
		((Entity)this).RegisterToGameBudgetController((AActor)null);
		return true;
	}

	protected override bool OnStart()
	{
		LogicComponent = ((Entity)this).GetComponent<FightCameraLogicComponent>();
		DisplayComponent = ((Entity)this).GetComponent<FightCameraDisplayComponent>();
		return true;
	}

	protected override bool OnClear()
	{
		LogicComponent = null;
		DisplayComponent = null;
		return true;
	}

	public override void Tick(float delta)
	{
		StatDefine.battleStat.TryGetValue("FightCameraTick", out Stat _);
		((Entity)this).Tick(delta);
		StatDefine.battleStat.TryGetValue("FightCameraTick", out Stat _);
	}
}
