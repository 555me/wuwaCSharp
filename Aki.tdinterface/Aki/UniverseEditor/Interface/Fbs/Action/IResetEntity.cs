using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TResetEntityConfig ResetEntityConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TResetEntityConfig.NONE;
			}
			return (TResetEntityConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IResetEntity GetRootAsIResetEntity(ByteBuffer _bb)
	{
		return GetRootAsIResetEntity(_bb, default);
	}

	public static IResetEntity GetRootAsIResetEntity(ByteBuffer _bb, IResetEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ResetEntityConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IJigsawItemEntity ResetEntityConfigAsIJigsawItemEntity()
	{
		return this.ResetEntityConfig<IJigsawItemEntity>().Value;
	}

	public IResetTeleControlEntity ResetEntityConfigAsIResetTeleControlEntity()
	{
		return this.ResetEntityConfig<IResetTeleControlEntity>().Value;
	}
}
