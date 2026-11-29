using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Match;

public struct IMatchPhantomRole : IFlatbufferObject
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

	public int Id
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMatchPhantomRole GetRootAsIMatchPhantomRole(ByteBuffer _bb)
	{
		return GetRootAsIMatchPhantomRole(_bb, default);
	}

	public static IMatchPhantomRole GetRootAsIMatchPhantomRole(ByteBuffer _bb, IMatchPhantomRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMatchPhantomRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMatchPhantomRole> CreateIMatchPhantomRole(FlatBufferBuilder builder, EMatchRoleType Type = EMatchRoleType.Player, int Id = 0, ECompare Compare = ECompare.Eq, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndIMatchPhantomRole(builder);
	}

	public static void StartIMatchPhantomRole(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EMatchRoleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IMatchPhantomRole> EndIMatchPhantomRole(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMatchPhantomRole>(builder.EndTable());
	}

	public IMatchPhantomRoleT UnPack()
	{
		IMatchPhantomRoleT matchPhantomRoleT = new IMatchPhantomRoleT();
		UnPackTo(matchPhantomRoleT);
		return matchPhantomRoleT;
	}

	public void UnPackTo(IMatchPhantomRoleT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Compare = Compare;
		_o.NullMask = NullMask;
	}

	public static Offset<IMatchPhantomRole> Pack(FlatBufferBuilder builder, IMatchPhantomRoleT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMatchPhantomRole(builder, _o.Type, _o.Id, _o.Compare, _o.NullMask);
	}
}
