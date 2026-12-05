using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityBatchRefreshComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IConditionGroup? StartCondition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? EndCondition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TEntityBatchRefresh EntityBatchRefreshType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TEntityBatchRefresh.NONE;
			}
			return (TEntityBatchRefresh)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityBatchRefreshComponent GetRootAsIEntityBatchRefreshComponent(ByteBuffer _bb)
	{
		return GetRootAsIEntityBatchRefreshComponent(_bb, default);
	}

	public static IEntityBatchRefreshComponent GetRootAsIEntityBatchRefreshComponent(ByteBuffer _bb, IEntityBatchRefreshComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityBatchRefreshComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EntityBatchRefresh<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRandomBatchPoolRefresh EntityBatchRefreshAsIRandomBatchPoolRefresh()
	{
		return this.EntityBatchRefresh<IRandomBatchPoolRefresh>().Value;
	}

	public IRandomBatchRefresh EntityBatchRefreshAsIRandomBatchRefresh()
	{
		return this.EntityBatchRefresh<IRandomBatchRefresh>().Value;
	}

	public ISequenceBatchRefresh EntityBatchRefreshAsISequenceBatchRefresh()
	{
		return this.EntityBatchRefresh<ISequenceBatchRefresh>().Value;
	}

	public static Offset<IEntityBatchRefreshComponent> CreateIEntityBatchRefreshComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IConditionGroup> StartConditionOffset = default(Offset<IConditionGroup>), Offset<IConditionGroup> EndConditionOffset = default(Offset<IConditionGroup>), TEntityBatchRefresh EntityBatchRefresh_type = TEntityBatchRefresh.NONE, int EntityBatchRefreshOffset = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddEntityBatchRefresh(builder, EntityBatchRefreshOffset);
		AddEndCondition(builder, EndConditionOffset);
		AddStartCondition(builder, StartConditionOffset);
		AddNullMask(builder, NullMask);
		AddEntityBatchRefreshType(builder, EntityBatchRefresh_type);
		AddDisabled(builder, Disabled);
		return EndIEntityBatchRefreshComponent(builder);
	}

	public static void StartIEntityBatchRefreshComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddStartCondition(FlatBufferBuilder builder, Offset<IConditionGroup> startConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, startConditionOffset.Value, 0);
	}

	public static void AddEndCondition(FlatBufferBuilder builder, Offset<IConditionGroup> endConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, endConditionOffset.Value, 0);
	}

	public static void AddEntityBatchRefreshType(FlatBufferBuilder builder, TEntityBatchRefresh entityBatchRefreshType)
	{
		builder.AddByte(3, (byte)entityBatchRefreshType, (byte)0);
	}

	public static void AddEntityBatchRefresh(FlatBufferBuilder builder, int entityBatchRefreshOffset)
	{
		builder.AddOffset(4, entityBatchRefreshOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IEntityBatchRefreshComponent> EndIEntityBatchRefreshComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityBatchRefreshComponent>(builder.EndTable());
	}

	public IEntityBatchRefreshComponentT UnPack()
	{
		IEntityBatchRefreshComponentT entityBatchRefreshComponentT = new IEntityBatchRefreshComponentT();
		UnPackTo(entityBatchRefreshComponentT);
		return entityBatchRefreshComponentT;
	}

	public void UnPackTo(IEntityBatchRefreshComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.StartCondition = (StartCondition.HasValue ? StartCondition.Value.UnPack() : null);
		_o.EndCondition = (EndCondition.HasValue ? EndCondition.Value.UnPack() : null);
		_o.EntityBatchRefresh = new TEntityBatchRefreshUnion();
		_o.EntityBatchRefresh.Type = EntityBatchRefreshType;
		switch (EntityBatchRefreshType)
		{
		case TEntityBatchRefresh.IRandomBatchPoolRefresh:
			_o.EntityBatchRefresh.Value = (this.EntityBatchRefresh<IRandomBatchPoolRefresh>().HasValue ? this.EntityBatchRefresh<IRandomBatchPoolRefresh>().Value.UnPack() : null);
			break;
		case TEntityBatchRefresh.IRandomBatchRefresh:
			_o.EntityBatchRefresh.Value = (this.EntityBatchRefresh<IRandomBatchRefresh>().HasValue ? this.EntityBatchRefresh<IRandomBatchRefresh>().Value.UnPack() : null);
			break;
		case TEntityBatchRefresh.ISequenceBatchRefresh:
			_o.EntityBatchRefresh.Value = (this.EntityBatchRefresh<ISequenceBatchRefresh>().HasValue ? this.EntityBatchRefresh<ISequenceBatchRefresh>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityBatchRefreshComponent> Pack(FlatBufferBuilder builder, IEntityBatchRefreshComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> startConditionOffset = ((_o.StartCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.StartCondition));
		Offset<IConditionGroup> endConditionOffset = ((_o.EndCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.EndCondition));
		TEntityBatchRefresh entityBatchRefresh_type = ((_o.EntityBatchRefresh != null) ? _o.EntityBatchRefresh.Type : TEntityBatchRefresh.NONE);
		int entityBatchRefreshOffset = ((_o.EntityBatchRefresh != null) ? TEntityBatchRefreshUnion.Pack(builder, _o.EntityBatchRefresh) : 0);
		return CreateIEntityBatchRefreshComponent(builder, _o.Disabled, startConditionOffset, endConditionOffset, entityBatchRefresh_type, entityBatchRefreshOffset, _o.NullMask);
	}
}
