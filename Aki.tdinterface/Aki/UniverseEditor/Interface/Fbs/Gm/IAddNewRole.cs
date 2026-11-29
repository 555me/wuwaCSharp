using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IAddNewRole : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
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

	public static IAddNewRole GetRootAsIAddNewRole(ByteBuffer _bb)
	{
		return GetRootAsIAddNewRole(_bb, default);
	}

	public static IAddNewRole GetRootAsIAddNewRole(ByteBuffer _bb, IAddNewRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddNewRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAddNewRole> CreateIAddNewRole(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int RoleId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRoleId(builder, RoleId);
		AddType(builder, Type);
		return EndIAddNewRole(builder);
	}

	public static void StartIAddNewRole(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRoleId(FlatBufferBuilder builder, int roleId)
	{
		builder.AddInt(1, roleId, 0);
	}

	public static Offset<IAddNewRole> EndIAddNewRole(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddNewRole>(builder.EndTable());
	}

	public IAddNewRoleT UnPack()
	{
		IAddNewRoleT addNewRoleT = new IAddNewRoleT();
		UnPackTo(addNewRoleT);
		return addNewRoleT;
	}

	public void UnPackTo(IAddNewRoleT _o)
	{
		_o.Type = Type;
		_o.RoleId = RoleId;
	}

	public static Offset<IAddNewRole> Pack(FlatBufferBuilder builder, IAddNewRoleT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAddNewRole(builder, _o.Type, _o.RoleId);
	}
}
