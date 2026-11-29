using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAiFollowerSlideRailEnd : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESlideRailEndType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESlideRailEndType.Player;
			}
			return (ESlideRailEndType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AiEntityId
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

	public static IAiFollowerSlideRailEnd GetRootAsIAiFollowerSlideRailEnd(ByteBuffer _bb)
	{
		return GetRootAsIAiFollowerSlideRailEnd(_bb, default);
	}

	public static IAiFollowerSlideRailEnd GetRootAsIAiFollowerSlideRailEnd(ByteBuffer _bb, IAiFollowerSlideRailEnd obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAiFollowerSlideRailEnd __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAiFollowerSlideRailEnd> CreateIAiFollowerSlideRailEnd(FlatBufferBuilder builder, ESlideRailEndType Type = ESlideRailEndType.Player, int AiEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAiEntityId(builder, AiEntityId);
		AddType(builder, Type);
		return EndIAiFollowerSlideRailEnd(builder);
	}

	public static void StartIAiFollowerSlideRailEnd(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESlideRailEndType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAiEntityId(FlatBufferBuilder builder, int aiEntityId)
	{
		builder.AddInt(1, aiEntityId, 0);
	}

	public static Offset<IAiFollowerSlideRailEnd> EndIAiFollowerSlideRailEnd(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAiFollowerSlideRailEnd>(builder.EndTable());
	}

	public IAiFollowerSlideRailEndT UnPack()
	{
		IAiFollowerSlideRailEndT aiFollowerSlideRailEndT = new IAiFollowerSlideRailEndT();
		UnPackTo(aiFollowerSlideRailEndT);
		return aiFollowerSlideRailEndT;
	}

	public void UnPackTo(IAiFollowerSlideRailEndT _o)
	{
		_o.Type = Type;
		_o.AiEntityId = AiEntityId;
	}

	public static Offset<IAiFollowerSlideRailEnd> Pack(FlatBufferBuilder builder, IAiFollowerSlideRailEndT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAiFollowerSlideRailEnd(builder, _o.Type, _o.AiEntityId);
	}
}
