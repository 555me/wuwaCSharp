using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchEffectState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectType.Effect;
			}
			return (EEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Path
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TSwitchEffectStateEffectType EffectTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TSwitchEffectStateEffectType.NONE;
			}
			return (TSwitchEffectStateEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetStateIndex
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ISwitchEffectState GetRootAsISwitchEffectState(ByteBuffer _bb)
	{
		return GetRootAsISwitchEffectState(_bb, default);
	}

	public static ISwitchEffectState GetRootAsISwitchEffectState(ByteBuffer _bb, ISwitchEffectState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchEffectState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? EffectType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISwitchScreenEffectState EffectTypeAsISwitchScreenEffectState()
	{
		return this.EffectType<ISwitchScreenEffectState>().Value;
	}

	public ISwitchTrailChainEffectState EffectTypeAsISwitchTrailChainEffectState()
	{
		return this.EffectType<ISwitchTrailChainEffectState>().Value;
	}

	public static Offset<ISwitchEffectState> CreateISwitchEffectState(FlatBufferBuilder builder, EEffectType Type = EEffectType.Effect, StringOffset PathOffset = default(StringOffset), TSwitchEffectStateEffectType EffectType_type = TSwitchEffectStateEffectType.NONE, int EffectTypeOffset = 0, int TargetStateIndex = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTargetStateIndex(builder, TargetStateIndex);
		AddEffectType(builder, EffectTypeOffset);
		AddPath(builder, PathOffset);
		AddEffectTypeType(builder, EffectType_type);
		AddType(builder, Type);
		return EndISwitchEffectState(builder);
	}

	public static void StartISwitchEffectState(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pathOffset.Value, 0);
	}

	public static void AddEffectTypeType(FlatBufferBuilder builder, TSwitchEffectStateEffectType effectTypeType)
	{
		builder.AddByte(2, (byte)effectTypeType, (byte)0);
	}

	public static void AddEffectType(FlatBufferBuilder builder, int effectTypeOffset)
	{
		builder.AddOffset(3, effectTypeOffset, 0);
	}

	public static void AddTargetStateIndex(FlatBufferBuilder builder, int targetStateIndex)
	{
		builder.AddInt(4, targetStateIndex, 0);
	}

	public static Offset<ISwitchEffectState> EndISwitchEffectState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwitchEffectState>(builder.EndTable());
	}

	public ISwitchEffectStateT UnPack()
	{
		ISwitchEffectStateT switchEffectStateT = new ISwitchEffectStateT();
		UnPackTo(switchEffectStateT);
		return switchEffectStateT;
	}

	public void UnPackTo(ISwitchEffectStateT _o)
	{
		_o.Type = Type;
		_o.Path = Path;
		_o.EffectType = new TSwitchEffectStateEffectTypeUnion();
		_o.EffectType.Type = EffectTypeType;
		switch (EffectTypeType)
		{
		case TSwitchEffectStateEffectType.ISwitchScreenEffectState:
			_o.EffectType.Value = (this.EffectType<ISwitchScreenEffectState>().HasValue ? this.EffectType<ISwitchScreenEffectState>().Value.UnPack() : null);
			break;
		case TSwitchEffectStateEffectType.ISwitchTrailChainEffectState:
			_o.EffectType.Value = (this.EffectType<ISwitchTrailChainEffectState>().HasValue ? this.EffectType<ISwitchTrailChainEffectState>().Value.UnPack() : null);
			break;
		}
		_o.TargetStateIndex = TargetStateIndex;
	}

	public static Offset<ISwitchEffectState> Pack(FlatBufferBuilder builder, ISwitchEffectStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		TSwitchEffectStateEffectType effectType_type = ((_o.EffectType != null) ? _o.EffectType.Type : TSwitchEffectStateEffectType.NONE);
		int effectTypeOffset = ((_o.EffectType != null) ? TSwitchEffectStateEffectTypeUnion.Pack(builder, _o.EffectType) : 0);
		return CreateISwitchEffectState(builder, _o.Type, pathOffset, effectType_type, effectTypeOffset, _o.TargetStateIndex);
	}
}
