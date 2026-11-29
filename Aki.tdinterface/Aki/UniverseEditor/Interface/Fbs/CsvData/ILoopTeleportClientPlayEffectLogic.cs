using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ILoopTeleportClientPlayEffectLogic : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELoopTeleportClientLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELoopTeleportClientLogicType.PlayEffect;
			}
			return (ELoopTeleportClientLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TLoopTeleportClientPlayEffect EffectConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TLoopTeleportClientPlayEffect.NONE;
			}
			return (TLoopTeleportClientPlayEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILoopTeleportClientPlayEffectLogic GetRootAsILoopTeleportClientPlayEffectLogic(ByteBuffer _bb)
	{
		return GetRootAsILoopTeleportClientPlayEffectLogic(_bb, default);
	}

	public static ILoopTeleportClientPlayEffectLogic GetRootAsILoopTeleportClientPlayEffectLogic(ByteBuffer _bb, ILoopTeleportClientPlayEffectLogic obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILoopTeleportClientPlayEffectLogic __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EffectConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILoopTeleportClientMpcEffect EffectConfigAsILoopTeleportClientMpcEffect()
	{
		return this.EffectConfig<ILoopTeleportClientMpcEffect>().Value;
	}

	public ILoopTeleportClientScreenEffect EffectConfigAsILoopTeleportClientScreenEffect()
	{
		return this.EffectConfig<ILoopTeleportClientScreenEffect>().Value;
	}

	public static Offset<ILoopTeleportClientPlayEffectLogic> CreateILoopTeleportClientPlayEffectLogic(FlatBufferBuilder builder, ELoopTeleportClientLogicType Type = ELoopTeleportClientLogicType.PlayEffect, TLoopTeleportClientPlayEffect EffectConfig_type = TLoopTeleportClientPlayEffect.NONE, int EffectConfigOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEffectConfig(builder, EffectConfigOffset);
		AddEffectConfigType(builder, EffectConfig_type);
		AddType(builder, Type);
		return EndILoopTeleportClientPlayEffectLogic(builder);
	}

	public static void StartILoopTeleportClientPlayEffectLogic(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELoopTeleportClientLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffectConfigType(FlatBufferBuilder builder, TLoopTeleportClientPlayEffect effectConfigType)
	{
		builder.AddByte(1, (byte)effectConfigType, (byte)0);
	}

	public static void AddEffectConfig(FlatBufferBuilder builder, int effectConfigOffset)
	{
		builder.AddOffset(2, effectConfigOffset, 0);
	}

	public static Offset<ILoopTeleportClientPlayEffectLogic> EndILoopTeleportClientPlayEffectLogic(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILoopTeleportClientPlayEffectLogic>(builder.EndTable());
	}

	public ILoopTeleportClientPlayEffectLogicT UnPack()
	{
		ILoopTeleportClientPlayEffectLogicT loopTeleportClientPlayEffectLogicT = new ILoopTeleportClientPlayEffectLogicT();
		UnPackTo(loopTeleportClientPlayEffectLogicT);
		return loopTeleportClientPlayEffectLogicT;
	}

	public void UnPackTo(ILoopTeleportClientPlayEffectLogicT _o)
	{
		_o.Type = Type;
		_o.EffectConfig = new TLoopTeleportClientPlayEffectUnion();
		_o.EffectConfig.Type = EffectConfigType;
		switch (EffectConfigType)
		{
		case TLoopTeleportClientPlayEffect.ILoopTeleportClientMpcEffect:
			_o.EffectConfig.Value = (this.EffectConfig<ILoopTeleportClientMpcEffect>().HasValue ? this.EffectConfig<ILoopTeleportClientMpcEffect>().Value.UnPack() : null);
			break;
		case TLoopTeleportClientPlayEffect.ILoopTeleportClientScreenEffect:
			_o.EffectConfig.Value = (this.EffectConfig<ILoopTeleportClientScreenEffect>().HasValue ? this.EffectConfig<ILoopTeleportClientScreenEffect>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ILoopTeleportClientPlayEffectLogic> Pack(FlatBufferBuilder builder, ILoopTeleportClientPlayEffectLogicT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TLoopTeleportClientPlayEffect effectConfig_type = ((_o.EffectConfig != null) ? _o.EffectConfig.Type : TLoopTeleportClientPlayEffect.NONE);
		int effectConfigOffset = ((_o.EffectConfig != null) ? TLoopTeleportClientPlayEffectUnion.Pack(builder, _o.EffectConfig) : 0);
		return CreateILoopTeleportClientPlayEffectLogic(builder, _o.Type, effectConfig_type, effectConfigOffset);
	}
}
