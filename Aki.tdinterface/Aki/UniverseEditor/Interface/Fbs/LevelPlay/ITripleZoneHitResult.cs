using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ITripleZoneHitResult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartSkillResultType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartSkillResultType.NoBust;
			}
			return (EDartSkillResultType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Probability
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ZonesTypeLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ZonesLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static ITripleZoneHitResult GetRootAsITripleZoneHitResult(ByteBuffer _bb)
	{
		return GetRootAsITripleZoneHitResult(_bb, default);
	}

	public static ITripleZoneHitResult GetRootAsITripleZoneHitResult(ByteBuffer _bb, ITripleZoneHitResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITripleZoneHitResult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TDartboardZone ZonesType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TDartboardZone.NONE;
		}
		return (TDartboardZone)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? Zones<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
