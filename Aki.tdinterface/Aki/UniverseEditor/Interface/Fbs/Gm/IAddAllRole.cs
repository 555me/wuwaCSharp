using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IAddAllRole : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAddAllRole GetRootAsIAddAllRole(ByteBuffer _bb)
	{
		return GetRootAsIAddAllRole(_bb, default);
	}

	public static IAddAllRole GetRootAsIAddAllRole(ByteBuffer _bb, IAddAllRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddAllRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAddAllRole> CreateIAddAllRole(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAddAllRole(builder);
	}

	public static void StartIAddAllRole(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAddAllRole> EndIAddAllRole(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddAllRole>(builder.EndTable());
	}

	public IAddAllRoleT UnPack()
	{
		IAddAllRoleT addAllRoleT = new IAddAllRoleT();
		UnPackTo(addAllRoleT);
		return addAllRoleT;
	}

	public void UnPackTo(IAddAllRoleT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAddAllRole> Pack(FlatBufferBuilder builder, IAddAllRoleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAddAllRole(builder, _o.Type);
	}
}
