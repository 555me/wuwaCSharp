using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleControlConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreStateType.TeleControl;
			}
			return (EExploreStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETeleControlType TeleControlType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETeleControlType.BigWorld;
			}
			return (ETeleControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeleControlConfig GetRootAsITeleControlConfig(ByteBuffer _bb)
	{
		return GetRootAsITeleControlConfig(_bb, default);
	}

	public static ITeleControlConfig GetRootAsITeleControlConfig(ByteBuffer _bb, ITeleControlConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleControlConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleControlConfig> CreateITeleControlConfig(FlatBufferBuilder builder, EExploreStateType Type = EExploreStateType.TeleControl, ETeleControlType TeleControlType = ETeleControlType.BigWorld)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTeleControlType(builder, TeleControlType);
		AddType(builder, Type);
		return EndITeleControlConfig(builder);
	}

	public static void StartITeleControlConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTeleControlType(FlatBufferBuilder builder, ETeleControlType teleControlType)
	{
		builder.AddByte(1, (byte)teleControlType, (byte)0);
	}

	public static Offset<ITeleControlConfig> EndITeleControlConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleControlConfig>(builder.EndTable());
	}

	public ITeleControlConfigT UnPack()
	{
		ITeleControlConfigT teleControlConfigT = new ITeleControlConfigT();
		UnPackTo(teleControlConfigT);
		return teleControlConfigT;
	}

	public void UnPackTo(ITeleControlConfigT _o)
	{
		_o.Type = Type;
		_o.TeleControlType = TeleControlType;
	}

	public static Offset<ITeleControlConfig> Pack(FlatBufferBuilder builder, ITeleControlConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleControlConfig(builder, _o.Type, _o.TeleControlType);
	}
}
