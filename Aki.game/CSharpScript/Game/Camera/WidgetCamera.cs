using System;
using CSharpScript.Game.World.Define;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class WidgetCamera : Entity
{
	public WidgetCameraBlendComponent? BlendComponent { get; private set; }

	public WidgetCameraDisplayComponent? DisplayComponent { get; private set; }

	public WidgetCamera(int id, int index)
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
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "Invalid CameraModelInstance on Create WidgetCamera", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		IEntityArgs val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<WidgetCameraBlendComponent>((int?)null, val))
		{
			return false;
		}
		val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<WidgetCameraDisplayComponent>((int?)null, val))
		{
			return false;
		}
		((Entity)this).RegisterToGameBudgetController((AActor)null);
		return true;
	}

	protected override bool OnStart()
	{
		BlendComponent = ((Entity)this).GetComponent<WidgetCameraBlendComponent>();
		DisplayComponent = ((Entity)this).GetComponent<WidgetCameraDisplayComponent>();
		return true;
	}

	protected override bool OnClear()
	{
		BlendComponent = null;
		DisplayComponent = null;
		return true;
	}
}
