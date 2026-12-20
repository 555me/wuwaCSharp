using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRecallConditionByGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERecallConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERecallConditionType.ByEntityType;
			}
			return (ERecallConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERecallOperation Operation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ERecallOperation.Include;
			}
			return (ERecallOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int GroupIdsLength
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

	public static IRecallConditionByGroup GetRootAsIRecallConditionByGroup(ByteBuffer _bb)
	{
		return GetRootAsIRecallConditionByGroup(_bb, default);
	}

	public static IRecallConditionByGroup GetRootAsIRecallConditionByGroup(ByteBuffer _bb, IRecallConditionByGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecallConditionByGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int GroupIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
