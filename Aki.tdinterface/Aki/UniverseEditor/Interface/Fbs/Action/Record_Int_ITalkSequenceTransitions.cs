using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct Record_Int_ITalkSequenceTransitions : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Key
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ValuesLength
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

	public static Record_Int_ITalkSequenceTransitions GetRootAsRecord_Int_ITalkSequenceTransitions(ByteBuffer _bb)
	{
		return GetRootAsRecord_Int_ITalkSequenceTransitions(_bb, default);
	}

	public static Record_Int_ITalkSequenceTransitions GetRootAsRecord_Int_ITalkSequenceTransitions(ByteBuffer _bb, Record_Int_ITalkSequenceTransitions obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_Int_ITalkSequenceTransitions __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITalkSequenceTransition? Values(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ITalkSequenceTransition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
