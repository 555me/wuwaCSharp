using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IQuestAllRefOccupations : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int QuestId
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

	public int QuestActiveOccupationsLength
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

	public int QuestAcceptOccupationsLength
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

	public int NodeOccupationsLength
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

	public static IQuestAllRefOccupations GetRootAsIQuestAllRefOccupations(ByteBuffer _bb)
	{
		return GetRootAsIQuestAllRefOccupations(_bb, default);
	}

	public static IQuestAllRefOccupations GetRootAsIQuestAllRefOccupations(ByteBuffer _bb, IQuestAllRefOccupations obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestAllRefOccupations __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INodeRefOccupationData? QuestActiveOccupations(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INodeRefOccupationData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public INodeRefOccupationData? QuestAcceptOccupations(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(INodeRefOccupationData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public INodeRefOccupations? NodeOccupations(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(INodeRefOccupations).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
