using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritPerform;

public class SunSpiritNonePerform : SunSpiritBasePerform, ISunSpiritScenePerform
{
	private readonly Transform SavedTransform = Transform.Create();

	public SunSpiritNonePerform(SunSpiritData sunSpiritData, Transform initTransform)
		: base(sunSpiritData)
	{
		SavedTransform.Set((IVector)(object)initTransform.GetLocation(), (IQuat)(object)initTransform.GetRotation(), (IVector)(object)initTransform.GetScale3D());
	}

	public bool GetTransformData(Vector? outLocation = null, object? outRotation = null, Vector? outScale = null)
	{
		if (outLocation != null)
		{
			outLocation.DeepCopy(SavedTransform.GetLocation());
		}
		Quat val = (Quat)((outRotation is Quat) ? outRotation : null);
		if (val != null)
		{
			val.DeepCopy(SavedTransform.GetRotation());
		}
		else
		{
			Rotator val2 = (Rotator)((outRotation is Rotator) ? outRotation : null);
			if (val2 != null)
			{
				SavedTransform.GetRotation().Rotator(val2);
			}
		}
		if (outScale != null)
		{
			outScale.DeepCopy(SavedTransform.GetScale3D());
		}
		return true;
	}

	public bool GetTransform(Transform outTransform)
	{
		outTransform.Set((IVector)(object)SavedTransform.GetLocation(), (IQuat)(object)SavedTransform.GetRotation(), (IVector)(object)SavedTransform.GetScale3D());
		return true;
	}

	public bool SetTransformData(Vector? inLocation = null, object? inRotation = null, Vector? inScale = null)
	{
		if (inLocation != null)
		{
			SavedTransform.SetLocation((IVector)(object)inLocation);
		}
		Quat val = (Quat)((inRotation is Quat) ? inRotation : null);
		if (val != null)
		{
			SavedTransform.SetRotation((IQuat)(object)val);
		}
		else
		{
			Rotator val2 = (Rotator)((inRotation is Rotator) ? inRotation : null);
			if (val2 != null)
			{
				SavedTransform.SetRotation((IQuat)(object)val2.Quaternion((Quat)null));
			}
		}
		if (inScale != null)
		{
			SavedTransform.SetScale3D((IVector)(object)inScale);
		}
		return true;
	}

	public bool SetTransform(Transform inTransform)
	{
		SavedTransform.Set((IVector)(object)inTransform.GetLocation(), (IQuat)(object)inTransform.GetRotation(), (IVector)(object)inTransform.GetScale3D());
		return true;
	}
}
