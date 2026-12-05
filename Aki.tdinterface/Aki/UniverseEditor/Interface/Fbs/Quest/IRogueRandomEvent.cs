using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRogueRandomEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowUiType.All;
			}
			return (EShowUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRogueRandomEvent GetRootAsIRogueRandomEvent(ByteBuffer _bb)
	{
		return GetRootAsIRogueRandomEvent(_bb, default);
	}

	public static IRogueRandomEvent GetRootAsIRogueRandomEvent(ByteBuffer _bb, IRogueRandomEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRogueRandomEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRogueRandomEvent> CreateIRogueRandomEvent(FlatBufferBuilder builder, EShowUiType Type = EShowUiType.All)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRogueRandomEvent(builder);
	}

	public static void StartIRogueRandomEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EShowUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRogueRandomEvent> EndIRogueRandomEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRogueRandomEvent>(builder.EndTable());
	}

	public IRogueRandomEventT UnPack()
	{
		IRogueRandomEventT rogueRandomEventT = new IRogueRandomEventT();
		UnPackTo(rogueRandomEventT);
		return rogueRandomEventT;
	}

	public void UnPackTo(IRogueRandomEventT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRogueRandomEvent> Pack(FlatBufferBuilder builder, IRogueRandomEventT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRogueRandomEvent(builder, _o.Type);
	}
}
