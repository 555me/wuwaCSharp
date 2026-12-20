using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRotatorEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTargetEntity EntityType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRotatorEntity GetRootAsIRotatorEntity(ByteBuffer _bb)
	{
		return GetRootAsIRotatorEntity(_bb, default);
	}

	public static IRotatorEntity GetRootAsIRotatorEntity(ByteBuffer _bb, IRotatorEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRotatorEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Entity<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity EntityAsIPlayerEntity()
	{
		return this.Entity<IPlayerEntity>().Value;
	}

	public ISelfEntity EntityAsISelfEntity()
	{
		return this.Entity<ISelfEntity>().Value;
	}

	public ITargetEntity EntityAsITargetEntity()
	{
		return this.Entity<ITargetEntity>().Value;
	}

	public ITriggeredEntity EntityAsITriggeredEntity()
	{
		return this.Entity<ITriggeredEntity>().Value;
	}

	public IVehicleEntity EntityAsIVehicleEntity()
	{
		return this.Entity<IVehicleEntity>().Value;
	}
}
