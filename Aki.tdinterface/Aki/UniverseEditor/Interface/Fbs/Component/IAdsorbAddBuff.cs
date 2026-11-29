using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAdsorbAddBuff : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBuffProducerMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBuffProducerMode.Immediate;
			}
			return (EBuffProducerMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Speed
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAdsorbAddBuff GetRootAsIAdsorbAddBuff(ByteBuffer _bb)
	{
		return GetRootAsIAdsorbAddBuff(_bb, default);
	}

	public static IAdsorbAddBuff GetRootAsIAdsorbAddBuff(ByteBuffer _bb, IAdsorbAddBuff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdsorbAddBuff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAdsorbAddBuff> CreateIAdsorbAddBuff(FlatBufferBuilder builder, EBuffProducerMode Type = EBuffProducerMode.Immediate, int Speed = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpeed(builder, Speed);
		AddType(builder, Type);
		return EndIAdsorbAddBuff(builder);
	}

	public static void StartIAdsorbAddBuff(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EBuffProducerMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpeed(FlatBufferBuilder builder, int speed)
	{
		builder.AddInt(1, speed, 0);
	}

	public static Offset<IAdsorbAddBuff> EndIAdsorbAddBuff(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdsorbAddBuff>(builder.EndTable());
	}

	public IAdsorbAddBuffT UnPack()
	{
		IAdsorbAddBuffT adsorbAddBuffT = new IAdsorbAddBuffT();
		UnPackTo(adsorbAddBuffT);
		return adsorbAddBuffT;
	}

	public void UnPackTo(IAdsorbAddBuffT _o)
	{
		_o.Type = Type;
		_o.Speed = Speed;
	}

	public static Offset<IAdsorbAddBuff> Pack(FlatBufferBuilder builder, IAdsorbAddBuffT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAdsorbAddBuff(builder, _o.Type, _o.Speed);
	}
}
