using UnrealEngine;

namespace CSharpScript.Game.Module.Map.MapDefine;

public abstract class TTrackTarget
{
	public static implicit operator TTrackTarget(AActor value)
	{
		return new TTrackTarget_AActor(value);
	}

	public static implicit operator TTrackTarget(Vector value)
	{
		return new TTrackTarget_Vector(value);
	}

	public static implicit operator TTrackTarget(Vector2D value)
	{
		return new TTrackTarget_Vector2D(value);
	}

	public static implicit operator TTrackTarget(int value)
	{
		return new TTrackTarget_Int(value);
	}

	public static implicit operator TTrackTarget(float value)
	{
		return new TTrackTarget_Int((int)value);
	}

	public static implicit operator TEntityIdOrPos?(TTrackTarget? value)
	{
		if (value is TTrackTarget_Vector tTrackTarget_Vector)
		{
			return new TEntityIdOrPos_Vector(tTrackTarget_Vector);
		}
		if (value is TTrackTarget_Int tTrackTarget_Int)
		{
			return new TEntityIdOrPos_Int(tTrackTarget_Int);
		}
		return null;
	}
}
