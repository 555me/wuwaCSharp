using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveUiFinishConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveUiType.Start;
			}
			return (ELiveUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SettlementId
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

	public static ILiveUiFinishConfig GetRootAsILiveUiFinishConfig(ByteBuffer _bb)
	{
		return GetRootAsILiveUiFinishConfig(_bb, default);
	}

	public static ILiveUiFinishConfig GetRootAsILiveUiFinishConfig(ByteBuffer _bb, ILiveUiFinishConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveUiFinishConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveUiFinishConfig> CreateILiveUiFinishConfig(FlatBufferBuilder builder, ELiveUiType Type = ELiveUiType.Start, int SettlementId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSettlementId(builder, SettlementId);
		AddType(builder, Type);
		return EndILiveUiFinishConfig(builder);
	}

	public static void StartILiveUiFinishConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSettlementId(FlatBufferBuilder builder, int settlementId)
	{
		builder.AddInt(1, settlementId, 0);
	}

	public static Offset<ILiveUiFinishConfig> EndILiveUiFinishConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveUiFinishConfig>(builder.EndTable());
	}

	public ILiveUiFinishConfigT UnPack()
	{
		ILiveUiFinishConfigT liveUiFinishConfigT = new ILiveUiFinishConfigT();
		UnPackTo(liveUiFinishConfigT);
		return liveUiFinishConfigT;
	}

	public void UnPackTo(ILiveUiFinishConfigT _o)
	{
		_o.Type = Type;
		_o.SettlementId = SettlementId;
	}

	public static Offset<ILiveUiFinishConfig> Pack(FlatBufferBuilder builder, ILiveUiFinishConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveUiFinishConfig(builder, _o.Type, _o.SettlementId);
	}
}
