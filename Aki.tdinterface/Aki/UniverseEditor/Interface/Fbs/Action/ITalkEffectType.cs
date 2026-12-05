using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkEffectType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkEffectType.Effect;
			}
			return (ETalkEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkEffectType GetRootAsITalkEffectType(ByteBuffer _bb)
	{
		return GetRootAsITalkEffectType(_bb, default);
	}

	public static ITalkEffectType GetRootAsITalkEffectType(ByteBuffer _bb, ITalkEffectType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkEffectType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkEffectType> CreateITalkEffectType(FlatBufferBuilder builder, ETalkEffectType Type = ETalkEffectType.Effect)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITalkEffectType(builder);
	}

	public static void StartITalkEffectType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITalkEffectType> EndITalkEffectType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkEffectType>(builder.EndTable());
	}

	public ITalkEffectTypeT UnPack()
	{
		ITalkEffectTypeT talkEffectTypeT = new ITalkEffectTypeT();
		UnPackTo(talkEffectTypeT);
		return talkEffectTypeT;
	}

	public void UnPackTo(ITalkEffectTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITalkEffectType> Pack(FlatBufferBuilder builder, ITalkEffectTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkEffectType(builder, _o.Type);
	}
}
