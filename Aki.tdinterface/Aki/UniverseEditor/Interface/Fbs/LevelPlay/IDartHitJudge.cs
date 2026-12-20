using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartHitJudge : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDartPreciseJudge? Precise
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDartPreciseJudge).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDartScatterJudge? Scatter
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDartScatterJudge).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDartMissJudge? Miss
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDartMissJudge).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IDartHitJudge GetRootAsIDartHitJudge(ByteBuffer _bb)
	{
		return GetRootAsIDartHitJudge(_bb, default);
	}

	public static IDartHitJudge GetRootAsIDartHitJudge(ByteBuffer _bb, IDartHitJudge obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartHitJudge __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
