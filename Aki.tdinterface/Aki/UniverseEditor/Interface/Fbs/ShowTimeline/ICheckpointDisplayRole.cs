using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct ICheckpointDisplayRole : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckpointDisplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckpointDisplayType.Role;
			}
			return (ECheckpointDisplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RoleId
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

	public static ICheckpointDisplayRole GetRootAsICheckpointDisplayRole(ByteBuffer _bb)
	{
		return GetRootAsICheckpointDisplayRole(_bb, default);
	}

	public static ICheckpointDisplayRole GetRootAsICheckpointDisplayRole(ByteBuffer _bb, ICheckpointDisplayRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckpointDisplayRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckpointDisplayRole> CreateICheckpointDisplayRole(FlatBufferBuilder builder, ECheckpointDisplayType Type = ECheckpointDisplayType.Role, int RoleId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRoleId(builder, RoleId);
		AddType(builder, Type);
		return EndICheckpointDisplayRole(builder);
	}

	public static void StartICheckpointDisplayRole(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckpointDisplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRoleId(FlatBufferBuilder builder, int roleId)
	{
		builder.AddInt(1, roleId, 0);
	}

	public static Offset<ICheckpointDisplayRole> EndICheckpointDisplayRole(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckpointDisplayRole>(builder.EndTable());
	}

	public ICheckpointDisplayRoleT UnPack()
	{
		ICheckpointDisplayRoleT checkpointDisplayRoleT = new ICheckpointDisplayRoleT();
		UnPackTo(checkpointDisplayRoleT);
		return checkpointDisplayRoleT;
	}

	public void UnPackTo(ICheckpointDisplayRoleT _o)
	{
		_o.Type = Type;
		_o.RoleId = RoleId;
	}

	public static Offset<ICheckpointDisplayRole> Pack(FlatBufferBuilder builder, ICheckpointDisplayRoleT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckpointDisplayRole(builder, _o.Type, _o.RoleId);
	}
}
