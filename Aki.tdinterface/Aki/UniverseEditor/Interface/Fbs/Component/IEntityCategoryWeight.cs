using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityCategoryWeight : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IStaticEntitiyMatch? EntitiyMatch
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IStaticEntitiyMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Weight
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IEntityCategoryWeight GetRootAsIEntityCategoryWeight(ByteBuffer _bb)
	{
		return GetRootAsIEntityCategoryWeight(_bb, default);
	}

	public static IEntityCategoryWeight GetRootAsIEntityCategoryWeight(ByteBuffer _bb, IEntityCategoryWeight obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityCategoryWeight __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
