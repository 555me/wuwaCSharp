using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetMotorSpeedTargetSpeed : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorSpeedType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorSpeedType.TargetSpeed;
			}
			return (EMotorSpeedType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float TargetSpeed
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float TransitionTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TEaseCurveType ChangeSpeedCurveType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TEaseCurveType.NONE;
			}
			return (TEaseCurveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool NotAllowSpeedAdjustmentIfExceed
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool NotAllowSpeedAdjustmentIfBelow
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetMotorSpeedTargetSpeed GetRootAsISetMotorSpeedTargetSpeed(ByteBuffer _bb)
	{
		return GetRootAsISetMotorSpeedTargetSpeed(_bb, default);
	}

	public static ISetMotorSpeedTargetSpeed GetRootAsISetMotorSpeedTargetSpeed(ByteBuffer _bb, ISetMotorSpeedTargetSpeed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetMotorSpeedTargetSpeed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ChangeSpeedCurve<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEaseCurveCustom ChangeSpeedCurveAsIEaseCurveCustom()
	{
		return this.ChangeSpeedCurve<IEaseCurveCustom>().Value;
	}

	public IEaseCurvePreset ChangeSpeedCurveAsIEaseCurvePreset()
	{
		return this.ChangeSpeedCurve<IEaseCurvePreset>().Value;
	}
}
