using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISunSpiritGearPerformScaleUp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESunSpiritGearPerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESunSpiritGearPerformType.ToGearRelativePos;
			}
			return (ESunSpiritGearPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Scale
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

	public IScaleUpSpiritPerformConfig? ScaleUpPerformConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IScaleUpSpiritPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ISunSpiritGearPerformScaleUp GetRootAsISunSpiritGearPerformScaleUp(ByteBuffer _bb)
	{
		return GetRootAsISunSpiritGearPerformScaleUp(_bb, default);
	}

	public static ISunSpiritGearPerformScaleUp GetRootAsISunSpiritGearPerformScaleUp(ByteBuffer _bb, ISunSpiritGearPerformScaleUp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISunSpiritGearPerformScaleUp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
