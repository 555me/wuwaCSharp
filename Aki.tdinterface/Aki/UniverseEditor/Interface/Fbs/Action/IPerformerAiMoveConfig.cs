using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPerformerAiMoveConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPerformerAiMoveToType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPerformerAiMoveToType.Position;
			}
			return (EPerformerAiMoveToType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPerformerAiMoveConfig GetRootAsIPerformerAiMoveConfig(ByteBuffer _bb)
	{
		return GetRootAsIPerformerAiMoveConfig(_bb, default);
	}

	public static IPerformerAiMoveConfig GetRootAsIPerformerAiMoveConfig(ByteBuffer _bb, IPerformerAiMoveConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformerAiMoveConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPerformerAiMoveConfig> CreateIPerformerAiMoveConfig(FlatBufferBuilder builder, EPerformerAiMoveToType Type = EPerformerAiMoveToType.Position)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPerformerAiMoveConfig(builder);
	}

	public static void StartIPerformerAiMoveConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformerAiMoveToType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPerformerAiMoveConfig> EndIPerformerAiMoveConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformerAiMoveConfig>(builder.EndTable());
	}

	public IPerformerAiMoveConfigT UnPack()
	{
		IPerformerAiMoveConfigT performerAiMoveConfigT = new IPerformerAiMoveConfigT();
		UnPackTo(performerAiMoveConfigT);
		return performerAiMoveConfigT;
	}

	public void UnPackTo(IPerformerAiMoveConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPerformerAiMoveConfig> Pack(FlatBufferBuilder builder, IPerformerAiMoveConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPerformerAiMoveConfig(builder, _o.Type);
	}
}
