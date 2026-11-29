using System;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace Aki.Game.LevelGamePlay.SceneInteractHook;

public static class HookSectorAngleCheck
{
	public static bool Passes(HookSharedConfig config, EHookInteractorForm form, GrapplingHookPointComponent? backend, Vector roleLocation)
	{
		if (form != EHookInteractorForm.Mecha)
		{
			return true;
		}
		HookSectorAngleRange? mechSectorAngleRange = config.MechSectorAngleRange;
		SceneItemActorComponent sceneItemActorComponent = backend?.ActorComp;
		if (!mechSectorAngleRange.HasValue || backend == null || !((EntityComponent)backend).Valid || sceneItemActorComponent == null)
		{
			return true;
		}
		float angle = ComputeSignedAngle(backend.HookLocation, sceneItemActorComponent.ActorForwardProxy, sceneItemActorComponent.ActorGravityDirectProxy, roleLocation);
		return mechSectorAngleRange.Value.Contains(angle);
	}

	private static float ComputeSignedAngle(Vector center, Vector forward, Vector gravity, Vector roleLocation)
	{
		Vector val = Vector.Create();
		val.DeepCopy(gravity);
		if (!val.Normalize(9.99999993922529E-09))
		{
			val.DeepCopy(Vector.DownVectorProxy);
		}
		Vector val2 = Vector.Create();
		val2.DeepCopy(forward);
		ProjectOntoPlane(val2, val);
		if (!val2.Normalize(9.99999993922529E-09))
		{
			return 0f;
		}
		Vector val3 = Vector.Create();
		roleLocation.Subtraction(center, val3);
		ProjectOntoPlane(val3, val);
		if (!val3.Normalize(9.99999993922529E-09))
		{
			return 0f;
		}
		Vector val4 = Vector.Create();
		val.UnaryNegation(val4);
		Vector val5 = Vector.Create();
		Vector.CrossProduct(val4, val2, val5);
		double x = Vector.DotProduct(val3, val2);
		return (float)(Math.Atan2(Vector.DotProduct(val3, val5), x) * 57.295780181884766);
	}

	private static void ProjectOntoPlane(Vector vector, Vector gravityDir)
	{
		double num = Vector.DotProduct(vector, gravityDir);
		Vector val = Vector.Create();
		gravityDir.Multiply(num, val);
		vector.SubtractionEqual(val);
	}
}
