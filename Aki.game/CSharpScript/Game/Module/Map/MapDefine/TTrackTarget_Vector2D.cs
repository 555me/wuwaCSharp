namespace CSharpScript.Game.Module.Map.MapDefine;

public class TTrackTarget_Vector2D(Vector2D Value) : TTrackTarget
{
	public Vector2D Value = Value;

	public static implicit operator Vector2D(TTrackTarget_Vector2D target)
	{
		return target.Value;
	}

	public static implicit operator TTrackTarget_Vector2D(Vector2D value)
	{
		return new TTrackTarget_Vector2D(value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is TTrackTarget_Vector2D tTrackTarget_Vector2D)
		{
			return Value.Equals(tTrackTarget_Vector2D.Value, 9.999999747378752E-05);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((object)Value).GetHashCode();
	}
}
