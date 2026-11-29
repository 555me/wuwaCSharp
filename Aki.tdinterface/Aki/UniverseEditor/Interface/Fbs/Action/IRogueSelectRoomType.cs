using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRogueSelectRoomType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERogueSelectRoomType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERogueSelectRoomType.Role;
			}
			return (ERogueSelectRoomType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRogueSelectRoomType GetRootAsIRogueSelectRoomType(ByteBuffer _bb)
	{
		return GetRootAsIRogueSelectRoomType(_bb, default);
	}

	public static IRogueSelectRoomType GetRootAsIRogueSelectRoomType(ByteBuffer _bb, IRogueSelectRoomType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRogueSelectRoomType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRogueSelectRoomType> CreateIRogueSelectRoomType(FlatBufferBuilder builder, ERogueSelectRoomType Type = ERogueSelectRoomType.Role)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRogueSelectRoomType(builder);
	}

	public static void StartIRogueSelectRoomType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERogueSelectRoomType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRogueSelectRoomType> EndIRogueSelectRoomType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRogueSelectRoomType>(builder.EndTable());
	}

	public IRogueSelectRoomTypeT UnPack()
	{
		IRogueSelectRoomTypeT rogueSelectRoomTypeT = new IRogueSelectRoomTypeT();
		UnPackTo(rogueSelectRoomTypeT);
		return rogueSelectRoomTypeT;
	}

	public void UnPackTo(IRogueSelectRoomTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRogueSelectRoomType> Pack(FlatBufferBuilder builder, IRogueSelectRoomTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRogueSelectRoomType(builder, _o.Type);
	}
}
