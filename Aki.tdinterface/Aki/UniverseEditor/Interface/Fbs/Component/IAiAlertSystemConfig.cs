using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAiAlertSystemConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int AreaId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float PlayerHatredDeltaValue
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IAiAlertSystemConfig GetRootAsIAiAlertSystemConfig(ByteBuffer _bb)
	{
		return GetRootAsIAiAlertSystemConfig(_bb, default);
	}

	public static IAiAlertSystemConfig GetRootAsIAiAlertSystemConfig(ByteBuffer _bb, IAiAlertSystemConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAiAlertSystemConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAiAlertSystemConfig> CreateIAiAlertSystemConfig(FlatBufferBuilder builder, int AreaId = 0, float PlayerHatredDeltaValue = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPlayerHatredDeltaValue(builder, PlayerHatredDeltaValue);
		AddAreaId(builder, AreaId);
		AddNullMask(builder, NullMask);
		return EndIAiAlertSystemConfig(builder);
	}

	public static void StartIAiAlertSystemConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(0, areaId, 0);
	}

	public static void AddPlayerHatredDeltaValue(FlatBufferBuilder builder, float playerHatredDeltaValue)
	{
		builder.AddFloat(1, playerHatredDeltaValue, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IAiAlertSystemConfig> EndIAiAlertSystemConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAiAlertSystemConfig>(builder.EndTable());
	}

	public IAiAlertSystemConfigT UnPack()
	{
		IAiAlertSystemConfigT aiAlertSystemConfigT = new IAiAlertSystemConfigT();
		UnPackTo(aiAlertSystemConfigT);
		return aiAlertSystemConfigT;
	}

	public void UnPackTo(IAiAlertSystemConfigT _o)
	{
		_o.AreaId = AreaId;
		_o.PlayerHatredDeltaValue = PlayerHatredDeltaValue;
		_o.NullMask = NullMask;
	}

	public static Offset<IAiAlertSystemConfig> Pack(FlatBufferBuilder builder, IAiAlertSystemConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAiAlertSystemConfig(builder, _o.AreaId, _o.PlayerHatredDeltaValue, _o.NullMask);
	}
}
