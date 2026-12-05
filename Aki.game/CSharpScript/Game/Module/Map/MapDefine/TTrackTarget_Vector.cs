namespace CSharpScript.Game.Module.Map.MapDefine;

public class TTrackTarget_Vector(Vector Value) : TTrackTarget
{
	public Vector Value = Value;

	public static implicit operator Vector(TTrackTarget_Vector target)
	{
		return target.Value;
	}

	public static implicit operator TTrackTarget_Vector(Vector value)
	{
		return new TTrackTarget_Vector(value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is TTrackTarget_Vector tTrackTarget_Vector)
		{
			return Value.Equals(tTrackTarget_Vector.Value, 9.999999747378752E-05);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((object)Value).GetHashCode();
	}
}
