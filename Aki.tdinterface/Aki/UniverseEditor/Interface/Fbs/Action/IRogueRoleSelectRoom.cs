using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRogueRoleSelectRoom : IFlatbufferObject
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

	public static IRogueRoleSelectRoom GetRootAsIRogueRoleSelectRoom(ByteBuffer _bb)
	{
		return GetRootAsIRogueRoleSelectRoom(_bb, default);
	}

	public static IRogueRoleSelectRoom GetRootAsIRogueRoleSelectRoom(ByteBuffer _bb, IRogueRoleSelectRoom obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRogueRoleSelectRoom __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRogueRoleSelectRoom> CreateIRogueRoleSelectRoom(FlatBufferBuilder builder, ERogueSelectRoomType Type = ERogueSelectRoomType.Role)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRogueRoleSelectRoom(builder);
	}

	public static void StartIRogueRoleSelectRoom(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERogueSelectRoomType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRogueRoleSelectRoom> EndIRogueRoleSelectRoom(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRogueRoleSelectRoom>(builder.EndTable());
	}

	public IRogueRoleSelectRoomT UnPack()
	{
		IRogueRoleSelectRoomT rogueRoleSelectRoomT = new IRogueRoleSelectRoomT();
		UnPackTo(rogueRoleSelectRoomT);
		return rogueRoleSelectRoomT;
	}

	public void UnPackTo(IRogueRoleSelectRoomT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRogueRoleSelectRoom> Pack(FlatBufferBuilder builder, IRogueRoleSelectRoomT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRogueRoleSelectRoom(builder, _o.Type);
	}
}
