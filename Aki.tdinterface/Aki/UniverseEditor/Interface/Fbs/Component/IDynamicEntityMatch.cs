using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicEntityMatch : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IEntityCategory? Category
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityCategory).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EEntityCategory CategoryType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EEntityCategory.MonsterMatchType;
			}
			return (EEntityCategory)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityIdsLength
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

	public IEntityState? State
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int HasPropertyLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NoPropertyLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDynamicEntityMatch GetRootAsIDynamicEntityMatch(ByteBuffer _bb)
	{
		return GetRootAsIDynamicEntityMatch(_bb, default);
	}

	public static IDynamicEntityMatch GetRootAsIDynamicEntityMatch(ByteBuffer _bb, IDynamicEntityMatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicEntityMatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public EEntityPropertyType HasProperty(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return EEntityPropertyType.Lock;
		}
		return (EEntityPropertyType)__p.bb.Get(__p.__vector(num) + j);
	}

	public EEntityPropertyType NoProperty(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return EEntityPropertyType.Lock;
		}
		return (EEntityPropertyType)__p.bb.Get(__p.__vector(num) + j);
	}
}
