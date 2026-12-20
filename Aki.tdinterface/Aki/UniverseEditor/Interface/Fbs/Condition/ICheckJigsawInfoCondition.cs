using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckJigsawInfoCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCheckJigsawInfo JigsawConditionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCheckJigsawInfo.NONE;
			}
			return (TCheckJigsawInfo)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckJigsawInfoCondition GetRootAsICheckJigsawInfoCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckJigsawInfoCondition(_bb, default);
	}

	public static ICheckJigsawInfoCondition GetRootAsICheckJigsawInfoCondition(ByteBuffer _bb, ICheckJigsawInfoCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckJigsawInfoCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? JigsawCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckJigsawItemMove JigsawConditionAsICheckJigsawItemMove()
	{
		return this.JigsawCondition<ICheckJigsawItemMove>().Value;
	}

	public ICheckJigsawItemPlaceIndex JigsawConditionAsICheckJigsawItemPlaceIndex()
	{
		return this.JigsawCondition<ICheckJigsawItemPlaceIndex>().Value;
	}
}
