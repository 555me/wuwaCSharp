using System;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class EffectModelHelper
{
	public static void VectorToRotator(FVector vector, FRotator rotator)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		rotator.Pitch = vector.Y;
		rotator.Yaw = vector.Z;
		rotator.Roll = vector.X;
	}

	public static USceneComponent? AddSceneComponent(AActor? actor, UClass componentClass, USceneComponent? parent, Nullable transform = null, bool bDeferredFinish = false, UEffectModelBase? effectModel = null)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (actor != null && componentClass != null)
		{
			USceneComponent val = null;
			val = (transform.HasValue ? UKuroEffectLibrary.AddSceneComponentWithTransform(actor, componentClass.ClassStackOnlyPtr, parent, bDeferredFinish, transform.Value) : UKuroEffectLibrary.AddSceneComponent(actor, componentClass.ClassStackOnlyPtr, parent, bDeferredFinish));
			if (val == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Actor", actor);
				buffer[1] = ("ComponentClass", componentClass);
				buffer[2] = ("EffectDataPath", effectModel);
				instance.Error((ELogModule)77, (ELogAuthor)26, "特效试图生成在不属于任何世界的actor上", (ReadOnlySpan<(string, object)>)buffer);
			}
			return val;
		}
		return null;
	}
}
