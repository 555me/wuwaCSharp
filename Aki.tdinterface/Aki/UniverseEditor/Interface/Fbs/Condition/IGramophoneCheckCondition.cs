using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IGramophoneCheckCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonMatchType CheckType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonMatchType.MatchAll;
			}
			return (ECommonMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PlayListLength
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

	public static IGramophoneCheckCondition GetRootAsIGramophoneCheckCondition(ByteBuffer _bb)
	{
		return GetRootAsIGramophoneCheckCondition(_bb, default);
	}

	public static IGramophoneCheckCondition GetRootAsIGramophoneCheckCondition(ByteBuffer _bb, IGramophoneCheckCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGramophoneCheckCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PlayList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
