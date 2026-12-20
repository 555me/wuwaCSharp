using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IListenEntityThroughPortal : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity CheckTargetType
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

	public int PortalEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IListenEntityThroughPortal GetRootAsIListenEntityThroughPortal(ByteBuffer _bb)
	{
		return GetRootAsIListenEntityThroughPortal(_bb, default);
	}

	public static IListenEntityThroughPortal GetRootAsIListenEntityThroughPortal(ByteBuffer _bb, IListenEntityThroughPortal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IListenEntityThroughPortal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CheckTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity CheckTargetAsIPlayerEntity()
	{
		return this.CheckTarget<IPlayerEntity>().Value;
	}

	public ISelfEntity CheckTargetAsISelfEntity()
	{
		return this.CheckTarget<ISelfEntity>().Value;
	}

	public ITargetEntity CheckTargetAsITargetEntity()
	{
		return this.CheckTarget<ITargetEntity>().Value;
	}

	public ITriggeredEntity CheckTargetAsITriggeredEntity()
	{
		return this.CheckTarget<ITriggeredEntity>().Value;
	}
}
