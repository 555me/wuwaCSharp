namespace CSharpScript.Game.Module.Map.MapDefine;

public class TTrackTarget_Int(int Value) : TTrackTarget
{
	public int Value = Value;

	public static implicit operator int(TTrackTarget_Int target)
	{
		return target.Value;
	}

	public static implicit operator TTrackTarget_Int(int value)
	{
		return new TTrackTarget_Int(value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is TTrackTarget_Int tTrackTarget_Int)
		{
			return Value == tTrackTarget_Int.Value;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}
}
