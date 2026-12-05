using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwordIntentTip : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return (ECommonTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISwordIntentTip GetRootAsISwordIntentTip(ByteBuffer _bb)
	{
		return GetRootAsISwordIntentTip(_bb, default);
	}

	public static ISwordIntentTip GetRootAsISwordIntentTip(ByteBuffer _bb, ISwordIntentTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwordIntentTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISwordIntentTip> CreateISwordIntentTip(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISwordIntentTip(builder);
	}

	public static void StartISwordIntentTip(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISwordIntentTip> EndISwordIntentTip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwordIntentTip>(builder.EndTable());
	}

	public ISwordIntentTipT UnPack()
	{
		ISwordIntentTipT swordIntentTipT = new ISwordIntentTipT();
		UnPackTo(swordIntentTipT);
		return swordIntentTipT;
	}

	public void UnPackTo(ISwordIntentTipT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISwordIntentTip> Pack(FlatBufferBuilder builder, ISwordIntentTipT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISwordIntentTip(builder, _o.Type);
	}
}
