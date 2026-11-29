using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Match;

public struct IMatchRoleType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMatchRoleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMatchRoleType.Player;
			}
			return (EMatchRoleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMatchRoleType GetRootAsIMatchRoleType(ByteBuffer _bb)
	{
		return GetRootAsIMatchRoleType(_bb, default);
	}

	public static IMatchRoleType GetRootAsIMatchRoleType(ByteBuffer _bb, IMatchRoleType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMatchRoleType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMatchRoleType> CreateIMatchRoleType(FlatBufferBuilder builder, EMatchRoleType Type = EMatchRoleType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMatchRoleType(builder);
	}

	public static void StartIMatchRoleType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMatchRoleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMatchRoleType> EndIMatchRoleType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMatchRoleType>(builder.EndTable());
	}

	public IMatchRoleTypeT UnPack()
	{
		IMatchRoleTypeT matchRoleTypeT = new IMatchRoleTypeT();
		UnPackTo(matchRoleTypeT);
		return matchRoleTypeT;
	}

	public void UnPackTo(IMatchRoleTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMatchRoleType> Pack(FlatBufferBuilder builder, IMatchRoleTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMatchRoleType(builder, _o.Type);
	}
}
