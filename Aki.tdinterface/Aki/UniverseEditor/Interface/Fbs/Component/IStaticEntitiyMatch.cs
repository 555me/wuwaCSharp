using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStaticEntitiyMatch : IFlatbufferObject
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IStaticEntitiyMatch GetRootAsIStaticEntitiyMatch(ByteBuffer _bb)
	{
		return GetRootAsIStaticEntitiyMatch(_bb, default);
	}

	public static IStaticEntitiyMatch GetRootAsIStaticEntitiyMatch(ByteBuffer _bb, IStaticEntitiyMatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStaticEntitiyMatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
