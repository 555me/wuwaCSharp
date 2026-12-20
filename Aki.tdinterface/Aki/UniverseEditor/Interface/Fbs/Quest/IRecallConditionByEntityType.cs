using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRecallConditionByEntityType : IFlatbufferObject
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

	public int EntityTypesLength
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

	public int AreaIdsLength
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

	public static IRecallConditionByEntityType GetRootAsIRecallConditionByEntityType(ByteBuffer _bb)
	{
		return GetRootAsIRecallConditionByEntityType(_bb, default);
	}

	public static IRecallConditionByEntityType GetRootAsIRecallConditionByEntityType(ByteBuffer _bb, IRecallConditionByEntityType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecallConditionByEntityType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string EntityTypes(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int AreaIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
