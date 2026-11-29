using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.GaCha.Struct;

namespace CSharpScript.Game.Module.Weapon.Data;

public class TWeaponModelTransform
{
	private readonly object _value;

	private TWeaponModelTransform(object value)
	{
		_value = value;
	}

	public static implicit operator TWeaponModelTransform(WeaponModelTransform value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TWeaponModelTransform(value);
	}

	public static implicit operator TWeaponModelTransform(SGachaWeaponTransform value)
	{
		return new TWeaponModelTransform(value);
	}

	public bool ShowScabbard()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (_value is WeaponModelTransform val)
		{
			return val.ShowScabbard;
		}
		if (_value is SGachaWeaponTransform sGachaWeaponTransform)
		{
			return sGachaWeaponTransform.ShowScabbard;
		}
		return false;
	}

	public float Size()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (_value is WeaponModelTransform val)
		{
			return val.Size;
		}
		if (_value is SGachaWeaponTransform sGachaWeaponTransform)
		{
			return sGachaWeaponTransform.Size;
		}
		return 0f;
	}

	public Vector Location()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Vector val = new Vector();
		if (_value is WeaponModelTransform val2)
		{
			Nullable location = val2.Location;
			Vector value = location.Value;
			double num = value.X;
			value = location.Value;
			double num2 = value.Y;
			value = location.Value;
			val.Set(num, num2, (double)value.Z);
		}
		if (_value is SGachaWeaponTransform { Location: var location2 })
		{
			val.Set((double)location2.X, (double)location2.Y, (double)location2.Z);
		}
		return val;
	}

	public Vector ScabbardOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Vector val = new Vector();
		if (_value is WeaponModelTransform val2)
		{
			Nullable scabbardOffset = val2.ScabbardOffset;
			Vector value = scabbardOffset.Value;
			double num = value.X;
			value = scabbardOffset.Value;
			double num2 = value.Y;
			value = scabbardOffset.Value;
			val.Set(num, num2, (double)value.Z);
		}
		if (_value is SGachaWeaponTransform { ScabbardOffset: var scabbardOffset2 })
		{
			val.Set((double)scabbardOffset2.X, (double)scabbardOffset2.Y, (double)scabbardOffset2.Z);
		}
		return val;
	}

	public Vector ScabbardRotationOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Vector val = new Vector();
		if (_value is WeaponModelTransform val2)
		{
			Nullable scabbardRotationOffset = val2.ScabbardRotationOffset;
			Vector value = scabbardRotationOffset.Value;
			double num = value.X;
			value = scabbardRotationOffset.Value;
			double num2 = value.Y;
			value = scabbardRotationOffset.Value;
			val.Set(num, num2, (double)value.Z);
		}
		if (_value is SGachaWeaponTransform { ScabbardRotationOffset: var scabbardRotationOffset2 })
		{
			val.Set((double)scabbardRotationOffset2.X, (double)scabbardRotationOffset2.Y, (double)scabbardRotationOffset2.Z);
		}
		return val;
	}

	public bool HasScabbardValue()
	{
		Vector val = ScabbardRotationOffset();
		if (val.X == 0.0 && val.Y == 0.0)
		{
			return val.Z != 0.0;
		}
		return true;
	}

	public float RotateTime()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (_value is WeaponModelTransform val)
		{
			return val.RotateTime;
		}
		if (_value is SGachaWeaponTransform sGachaWeaponTransform)
		{
			return sGachaWeaponTransform.RotateTime;
		}
		return 0f;
	}

	public Vector Rotation()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Vector val = new Vector();
		if (_value is WeaponModelTransform val2)
		{
			Nullable rotation = val2.Rotation;
			Vector value = rotation.Value;
			double num = value.X;
			value = rotation.Value;
			double num2 = value.Y;
			value = rotation.Value;
			val.Set(num, num2, (double)value.Z);
		}
		if (_value is SGachaWeaponTransform { Rotation: var rotation2 })
		{
			val.Set((double)rotation2.X, (double)rotation2.Y, (double)rotation2.Z);
		}
		return val;
	}

	public Vector AxisRotate()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Vector val = new Vector();
		if (_value is WeaponModelTransform val2)
		{
			Nullable axisRotate = val2.AxisRotate;
			Vector value = axisRotate.Value;
			double num = value.X;
			value = axisRotate.Value;
			double num2 = value.Y;
			value = axisRotate.Value;
			val.Set(num, num2, (double)value.Z);
		}
		if (_value is SGachaWeaponTransform { AxisRotate: var axisRotate2 })
		{
			val.Set((double)axisRotate2.X, (double)axisRotate2.Y, (double)axisRotate2.Z);
		}
		return val;
	}
}
