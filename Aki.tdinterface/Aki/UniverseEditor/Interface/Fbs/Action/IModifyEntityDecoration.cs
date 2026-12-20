using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyEntityDecoration : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public TEntityDecorationConfig ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TEntityDecorationConfig.NONE;
			}
			return (TEntityDecorationConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IModifyEntityDecoration GetRootAsIModifyEntityDecoration(ByteBuffer _bb)
	{
		return GetRootAsIModifyEntityDecoration(_bb, default);
	}

	public static IModifyEntityDecoration GetRootAsIModifyEntityDecoration(ByteBuffer _bb, IModifyEntityDecoration obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyEntityDecoration __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAddEntityDecoration ConfigAsIAddEntityDecoration()
	{
		return this.Config<IAddEntityDecoration>().Value;
	}

	public IRemoveEntityDecoration ConfigAsIRemoveEntityDecoration()
	{
		return this.Config<IRemoveEntityDecoration>().Value;
	}
}
