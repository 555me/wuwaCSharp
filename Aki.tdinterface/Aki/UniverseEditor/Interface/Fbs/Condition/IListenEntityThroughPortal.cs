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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IListenEntityThroughPortal> CreateIListenEntityThroughPortal(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TTargetEntity CheckTarget_type = TTargetEntity.NONE, int CheckTargetOffset = 0, int PortalEntityId = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPortalEntityId(builder, PortalEntityId);
		AddCheckTarget(builder, CheckTargetOffset);
		AddCheckTargetType(builder, CheckTarget_type);
		AddType(builder, Type);
		return EndIListenEntityThroughPortal(builder);
	}

	public static void StartIListenEntityThroughPortal(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCheckTargetType(FlatBufferBuilder builder, TTargetEntity checkTargetType)
	{
		builder.AddByte(1, (byte)checkTargetType, (byte)0);
	}

	public static void AddCheckTarget(FlatBufferBuilder builder, int checkTargetOffset)
	{
		builder.AddOffset(2, checkTargetOffset, 0);
	}

	public static void AddPortalEntityId(FlatBufferBuilder builder, int portalEntityId)
	{
		builder.AddInt(3, portalEntityId, 0);
	}

	public static Offset<IListenEntityThroughPortal> EndIListenEntityThroughPortal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IListenEntityThroughPortal>(builder.EndTable());
	}

	public IListenEntityThroughPortalT UnPack()
	{
		IListenEntityThroughPortalT listenEntityThroughPortalT = new IListenEntityThroughPortalT();
		UnPackTo(listenEntityThroughPortalT);
		return listenEntityThroughPortalT;
	}

	public void UnPackTo(IListenEntityThroughPortalT _o)
	{
		_o.Type = Type;
		_o.CheckTarget = new TTargetEntityUnion();
		_o.CheckTarget.Type = CheckTargetType;
		switch (CheckTargetType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.CheckTarget.Value = (this.CheckTarget<IPlayerEntity>().HasValue ? this.CheckTarget<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.CheckTarget.Value = (this.CheckTarget<ISelfEntity>().HasValue ? this.CheckTarget<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.CheckTarget.Value = (this.CheckTarget<ITargetEntity>().HasValue ? this.CheckTarget<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.CheckTarget.Value = (this.CheckTarget<ITriggeredEntity>().HasValue ? this.CheckTarget<ITriggeredEntity>().Value.UnPack() : null);
			break;
		}
		_o.PortalEntityId = PortalEntityId;
	}

	public static Offset<IListenEntityThroughPortal> Pack(FlatBufferBuilder builder, IListenEntityThroughPortalT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity checkTarget_type = ((_o.CheckTarget != null) ? _o.CheckTarget.Type : TTargetEntity.NONE);
		int checkTargetOffset = ((_o.CheckTarget != null) ? TTargetEntityUnion.Pack(builder, _o.CheckTarget) : 0);
		return CreateIListenEntityThroughPortal(builder, _o.Type, checkTarget_type, checkTargetOffset, _o.PortalEntityId);
	}
}
