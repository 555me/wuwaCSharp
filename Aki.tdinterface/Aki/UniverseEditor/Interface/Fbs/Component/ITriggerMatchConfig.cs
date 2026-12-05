using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITriggerMatchConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TEntityMatch EntityMatchType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TEntityMatch.NONE;
			}
			return (TEntityMatch)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityMatchCount
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ITriggerMatchConfig GetRootAsITriggerMatchConfig(ByteBuffer _bb)
	{
		return GetRootAsITriggerMatchConfig(_bb, default);
	}

	public static ITriggerMatchConfig GetRootAsITriggerMatchConfig(ByteBuffer _bb, ITriggerMatchConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerMatchConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EntityMatch<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEntityMatchAllCharacter EntityMatchAsIEntityMatchAllCharacter()
	{
		return this.EntityMatch<IEntityMatchAllCharacter>().Value;
	}

	public IEntityMatchDynamic EntityMatchAsIEntityMatchDynamic()
	{
		return this.EntityMatch<IEntityMatchDynamic>().Value;
	}

	public IEntityMatchPlayer EntityMatchAsIEntityMatchPlayer()
	{
		return this.EntityMatch<IEntityMatchPlayer>().Value;
	}

	public IEntityMatchSpecificBp EntityMatchAsIEntityMatchSpecificBp()
	{
		return this.EntityMatch<IEntityMatchSpecificBp>().Value;
	}

	public static Offset<ITriggerMatchConfig> CreateITriggerMatchConfig(FlatBufferBuilder builder, TEntityMatch EntityMatch_type = TEntityMatch.NONE, int EntityMatchOffset = 0, int EntityMatchCount = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEntityMatchCount(builder, EntityMatchCount);
		AddEntityMatch(builder, EntityMatchOffset);
		AddNullMask(builder, NullMask);
		AddEntityMatchType(builder, EntityMatch_type);
		return EndITriggerMatchConfig(builder);
	}

	public static void StartITriggerMatchConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddEntityMatchType(FlatBufferBuilder builder, TEntityMatch entityMatchType)
	{
		builder.AddByte(0, (byte)entityMatchType, (byte)0);
	}

	public static void AddEntityMatch(FlatBufferBuilder builder, int entityMatchOffset)
	{
		builder.AddOffset(1, entityMatchOffset, 0);
	}

	public static void AddEntityMatchCount(FlatBufferBuilder builder, int entityMatchCount)
	{
		builder.AddInt(2, entityMatchCount, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITriggerMatchConfig> EndITriggerMatchConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerMatchConfig>(builder.EndTable());
	}

	public ITriggerMatchConfigT UnPack()
	{
		ITriggerMatchConfigT triggerMatchConfigT = new ITriggerMatchConfigT();
		UnPackTo(triggerMatchConfigT);
		return triggerMatchConfigT;
	}

	public void UnPackTo(ITriggerMatchConfigT _o)
	{
		_o.EntityMatch = new TEntityMatchUnion();
		_o.EntityMatch.Type = EntityMatchType;
		switch (EntityMatchType)
		{
		case TEntityMatch.IEntityMatchAllCharacter:
			_o.EntityMatch.Value = (this.EntityMatch<IEntityMatchAllCharacter>().HasValue ? this.EntityMatch<IEntityMatchAllCharacter>().Value.UnPack() : null);
			break;
		case TEntityMatch.IEntityMatchDynamic:
			_o.EntityMatch.Value = (this.EntityMatch<IEntityMatchDynamic>().HasValue ? this.EntityMatch<IEntityMatchDynamic>().Value.UnPack() : null);
			break;
		case TEntityMatch.IEntityMatchPlayer:
			_o.EntityMatch.Value = (this.EntityMatch<IEntityMatchPlayer>().HasValue ? this.EntityMatch<IEntityMatchPlayer>().Value.UnPack() : null);
			break;
		case TEntityMatch.IEntityMatchSpecificBp:
			_o.EntityMatch.Value = (this.EntityMatch<IEntityMatchSpecificBp>().HasValue ? this.EntityMatch<IEntityMatchSpecificBp>().Value.UnPack() : null);
			break;
		}
		_o.EntityMatchCount = EntityMatchCount;
		_o.NullMask = NullMask;
	}

	public static Offset<ITriggerMatchConfig> Pack(FlatBufferBuilder builder, ITriggerMatchConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TEntityMatch entityMatch_type = ((_o.EntityMatch != null) ? _o.EntityMatch.Type : TEntityMatch.NONE);
		int entityMatchOffset = ((_o.EntityMatch != null) ? TEntityMatchUnion.Pack(builder, _o.EntityMatch) : 0);
		return CreateITriggerMatchConfig(builder, entityMatch_type, entityMatchOffset, _o.EntityMatchCount, _o.NullMask);
	}
}
