using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchTrailChainEffectState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESwitchEffectStateEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESwitchEffectStateEffectType.ScreenEffect;
			}
			return (ESwitchEffectStateEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Count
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

	public TPos2 PosType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TPos2.NONE;
			}
			return (TPos2)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISwitchTrailChainEffectState GetRootAsISwitchTrailChainEffectState(ByteBuffer _bb)
	{
		return GetRootAsISwitchTrailChainEffectState(_bb, default);
	}

	public static ISwitchTrailChainEffectState GetRootAsISwitchTrailChainEffectState(ByteBuffer _bb, ISwitchTrailChainEffectState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchTrailChainEffectState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Pos<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAbsolutePos2 PosAsIAbsolutePos2()
	{
		return this.Pos<IAbsolutePos2>().Value;
	}

	public IEntityPos2 PosAsIEntityPos2()
	{
		return this.Pos<IEntityPos2>().Value;
	}

	public IPlayerPos2 PosAsIPlayerPos2()
	{
		return this.Pos<IPlayerPos2>().Value;
	}

	public IEffectPlayerPos2 PosAsIEffectPlayerPos2()
	{
		return this.Pos<IEffectPlayerPos2>().Value;
	}

	public IEffectEntityPos2 PosAsIEffectEntityPos2()
	{
		return this.Pos<IEffectEntityPos2>().Value;
	}

	public static Offset<ISwitchTrailChainEffectState> CreateISwitchTrailChainEffectState(FlatBufferBuilder builder, ESwitchEffectStateEffectType Type = ESwitchEffectStateEffectType.ScreenEffect, int Count = 0, TPos2 Pos_type = TPos2.NONE, int PosOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPos(builder, PosOffset);
		AddCount(builder, Count);
		AddPosType(builder, Pos_type);
		AddType(builder, Type);
		return EndISwitchTrailChainEffectState(builder);
	}

	public static void StartISwitchTrailChainEffectState(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESwitchEffectStateEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(1, count, 0);
	}

	public static void AddPosType(FlatBufferBuilder builder, TPos2 posType)
	{
		builder.AddByte(2, (byte)posType, (byte)0);
	}

	public static void AddPos(FlatBufferBuilder builder, int posOffset)
	{
		builder.AddOffset(3, posOffset, 0);
	}

	public static Offset<ISwitchTrailChainEffectState> EndISwitchTrailChainEffectState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwitchTrailChainEffectState>(builder.EndTable());
	}

	public ISwitchTrailChainEffectStateT UnPack()
	{
		ISwitchTrailChainEffectStateT switchTrailChainEffectStateT = new ISwitchTrailChainEffectStateT();
		UnPackTo(switchTrailChainEffectStateT);
		return switchTrailChainEffectStateT;
	}

	public void UnPackTo(ISwitchTrailChainEffectStateT _o)
	{
		_o.Type = Type;
		_o.Count = Count;
		_o.Pos = new TPos2Union();
		_o.Pos.Type = PosType;
		switch (PosType)
		{
		case TPos2.IAbsolutePos2:
			_o.Pos.Value = (this.Pos<IAbsolutePos2>().HasValue ? this.Pos<IAbsolutePos2>().Value.UnPack() : null);
			break;
		case TPos2.IEntityPos2:
			_o.Pos.Value = (this.Pos<IEntityPos2>().HasValue ? this.Pos<IEntityPos2>().Value.UnPack() : null);
			break;
		case TPos2.IPlayerPos2:
			_o.Pos.Value = (this.Pos<IPlayerPos2>().HasValue ? this.Pos<IPlayerPos2>().Value.UnPack() : null);
			break;
		case TPos2.IEffectPlayerPos2:
			_o.Pos.Value = (this.Pos<IEffectPlayerPos2>().HasValue ? this.Pos<IEffectPlayerPos2>().Value.UnPack() : null);
			break;
		case TPos2.IEffectEntityPos2:
			_o.Pos.Value = (this.Pos<IEffectEntityPos2>().HasValue ? this.Pos<IEffectEntityPos2>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISwitchTrailChainEffectState> Pack(FlatBufferBuilder builder, ISwitchTrailChainEffectStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TPos2 pos_type = ((_o.Pos != null) ? _o.Pos.Type : TPos2.NONE);
		int posOffset = ((_o.Pos != null) ? TPos2Union.Pack(builder, _o.Pos) : 0);
		return CreateISwitchTrailChainEffectState(builder, _o.Type, _o.Count, pos_type, posOffset);
	}
}
