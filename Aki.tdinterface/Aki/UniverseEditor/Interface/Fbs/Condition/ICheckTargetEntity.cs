using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckTargetEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckEntity Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckEntity.OnlinePlayer;
			}
			return (ECheckEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity TargetEntityType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckTargetEntity GetRootAsICheckTargetEntity(ByteBuffer _bb)
	{
		return GetRootAsICheckTargetEntity(_bb, default);
	}

	public static ICheckTargetEntity GetRootAsICheckTargetEntity(ByteBuffer _bb, ICheckTargetEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTargetEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TargetEntity<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetEntityAsIPlayerEntity()
	{
		return this.TargetEntity<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetEntityAsISelfEntity()
	{
		return this.TargetEntity<ISelfEntity>().Value;
	}

	public ITargetEntity TargetEntityAsITargetEntity()
	{
		return this.TargetEntity<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetEntityAsITriggeredEntity()
	{
		return this.TargetEntity<ITriggeredEntity>().Value;
	}
}
