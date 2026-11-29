using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchEffectStateEffectBase : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISwitchEffectStateEffectBase GetRootAsISwitchEffectStateEffectBase(ByteBuffer _bb)
	{
		return GetRootAsISwitchEffectStateEffectBase(_bb, default);
	}

	public static ISwitchEffectStateEffectBase GetRootAsISwitchEffectStateEffectBase(ByteBuffer _bb, ISwitchEffectStateEffectBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchEffectStateEffectBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISwitchEffectStateEffectBase> CreateISwitchEffectStateEffectBase(FlatBufferBuilder builder, ESwitchEffectStateEffectType Type = ESwitchEffectStateEffectType.ScreenEffect)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISwitchEffectStateEffectBase(builder);
	}

	public static void StartISwitchEffectStateEffectBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESwitchEffectStateEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISwitchEffectStateEffectBase> EndISwitchEffectStateEffectBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwitchEffectStateEffectBase>(builder.EndTable());
	}

	public ISwitchEffectStateEffectBaseT UnPack()
	{
		ISwitchEffectStateEffectBaseT switchEffectStateEffectBaseT = new ISwitchEffectStateEffectBaseT();
		UnPackTo(switchEffectStateEffectBaseT);
		return switchEffectStateEffectBaseT;
	}

	public void UnPackTo(ISwitchEffectStateEffectBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISwitchEffectStateEffectBase> Pack(FlatBufferBuilder builder, ISwitchEffectStateEffectBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISwitchEffectStateEffectBase(builder, _o.Type);
	}
}
