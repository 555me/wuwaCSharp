using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISlideRailEnd : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSlideRailEnd EndTargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSlideRailEnd.NONE;
			}
			return (TSlideRailEnd)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISlideRailEnd GetRootAsISlideRailEnd(ByteBuffer _bb)
	{
		return GetRootAsISlideRailEnd(_bb, default);
	}

	public static ISlideRailEnd GetRootAsISlideRailEnd(ByteBuffer _bb, ISlideRailEnd obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlideRailEnd __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EndTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAiFollowerSlideRailEnd EndTargetAsIAiFollowerSlideRailEnd()
	{
		return this.EndTarget<IAiFollowerSlideRailEnd>().Value;
	}

	public IPlayerSlideRailEnd EndTargetAsIPlayerSlideRailEnd()
	{
		return this.EndTarget<IPlayerSlideRailEnd>().Value;
	}
}
