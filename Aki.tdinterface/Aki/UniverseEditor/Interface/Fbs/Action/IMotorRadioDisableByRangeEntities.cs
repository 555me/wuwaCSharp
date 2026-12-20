using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorRadioDisableByRangeEntities : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorRadioDisableRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorRadioDisableRangeType.ByAreaId;
			}
			return (EMotorRadioDisableRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RangeEntitiesLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IMotorRadioDisableByRangeEntities GetRootAsIMotorRadioDisableByRangeEntities(ByteBuffer _bb)
	{
		return GetRootAsIMotorRadioDisableByRangeEntities(_bb, default);
	}

	public static IMotorRadioDisableByRangeEntities GetRootAsIMotorRadioDisableByRangeEntities(ByteBuffer _bb, IMotorRadioDisableByRangeEntities obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorRadioDisableByRangeEntities __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RangeEntities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
