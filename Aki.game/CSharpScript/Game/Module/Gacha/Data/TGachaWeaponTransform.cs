using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.GaCha.Struct;

namespace CSharpScript.Game.Module.Gacha.Data;

public class TGachaWeaponTransform
{
	private readonly object? _value;

	public bool ShowScabbard
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (_value is GachaWeaponTransform val)
			{
				return val.ShowScabbard;
			}
			if (_value is SGachaWeaponTransform sGachaWeaponTransform)
			{
				return sGachaWeaponTransform.ShowScabbard;
			}
			return false;
		}
	}

	public float Size
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (_value is GachaWeaponTransform val)
			{
				return val.Size;
			}
			if (_value is SGachaWeaponTransform sGachaWeaponTransform)
			{
				return sGachaWeaponTransform.Size;
			}
			return 0f;
		}
	}

	public float RotateTime
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (_value is GachaWeaponTransform val)
			{
				return val.RotateTime;
			}
			if (_value is SGachaWeaponTransform sGachaWeaponTransform)
			{
				return sGachaWeaponTransform.RotateTime;
			}
			return 0f;
		}
	}

	public Vector Rotation
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			Vector val = Vector.Create();
			if (_value is GachaWeaponTransform val2)
			{
				Nullable rotation = val2.Rotation;
				if (rotation.HasValue)
				{
					Vector value = rotation.Value;
					double num = value.X;
					value = rotation.Value;
					double num2 = value.Y;
					value = rotation.Value;
					val.Set(num, num2, (double)value.Z);
				}
			}
			else if (_value is SGachaWeaponTransform { Rotation: var rotation2 })
			{
				val.Set((double)rotation2.X, (double)rotation2.Y, (double)rotation2.Z);
			}
			return val;
		}
	}

	public Vector Location
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			Vector val = Vector.Create();
			if (_value is GachaWeaponTransform val2)
			{
				Nullable location = val2.Location;
				if (location.HasValue)
				{
					Vector value = location.Value;
					double num = value.X;
					value = location.Value;
					double num2 = value.Y;
					value = location.Value;
					val.Set(num, num2, (double)value.Z);
				}
			}
			else if (_value is SGachaWeaponTransform { Location: var location2 })
			{
				val.Set((double)location2.X, (double)location2.Y, (double)location2.Z);
			}
			return val;
		}
	}

	public Vector AxisRotate
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			Vector val = Vector.Create();
			if (_value is GachaWeaponTransform val2)
			{
				Nullable axisRotate = val2.AxisRotate;
				if (axisRotate.HasValue)
				{
					Vector value = axisRotate.Value;
					double num = value.X;
					value = axisRotate.Value;
					double num2 = value.Y;
					value = axisRotate.Value;
					val.Set(num, num2, (double)value.Z);
				}
			}
			else if (_value is SGachaWeaponTransform { AxisRotate: var axisRotate2 })
			{
				val.Set((double)axisRotate2.X, (double)axisRotate2.Y, (double)axisRotate2.Z);
			}
			return val;
		}
	}

	public Vector ScabbardOffset
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			Vector val = Vector.Create();
			if (_value is GachaWeaponTransform val2)
			{
				Nullable scabbardOffset = val2.ScabbardOffset;
				if (scabbardOffset.HasValue)
				{
					Vector value = scabbardOffset.Value;
					double num = value.X;
					value = scabbardOffset.Value;
					double num2 = value.Y;
					value = scabbardOffset.Value;
					val.Set(num, num2, (double)value.Z);
				}
			}
			else if (_value is SGachaWeaponTransform { ScabbardOffset: var scabbardOffset2 })
			{
				val.Set((double)scabbardOffset2.X, (double)scabbardOffset2.Y, (double)scabbardOffset2.Z);
			}
			return val;
		}
	}

	private TGachaWeaponTransform(object? value)
	{
		_value = value;
	}

	public static implicit operator TGachaWeaponTransform(Nullable value)
	{
		return new TGachaWeaponTransform(value);
	}

	public static implicit operator TGachaWeaponTransform(SGachaWeaponTransform? value)
	{
		return new TGachaWeaponTransform(value);
	}

	public bool Is<T>()
	{
		return _value is T;
	}

	public T? As<T>() where T : struct
	{
		object value = _value;
		if (!(value is T))
		{
			return null;
		}
		return (T)value;
	}

	public T? AsClass<T>() where T : class
	{
		return _value as T;
	}
}
