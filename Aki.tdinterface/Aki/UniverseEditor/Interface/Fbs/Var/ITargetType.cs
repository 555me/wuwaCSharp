using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct ITargetType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetType.Player;
			}
			return (ETargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITargetType GetRootAsITargetType(ByteBuffer _bb)
	{
		return GetRootAsITargetType(_bb, default);
	}

	public static ITargetType GetRootAsITargetType(ByteBuffer _bb, ITargetType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITargetType> CreateITargetType(FlatBufferBuilder builder, ETargetType Type = ETargetType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITargetType(builder);
	}

	public static void StartITargetType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITargetType> EndITargetType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITargetType>(builder.EndTable());
	}

	public ITargetTypeT UnPack()
	{
		ITargetTypeT targetTypeT = new ITargetTypeT();
		UnPackTo(targetTypeT);
		return targetTypeT;
	}

	public void UnPackTo(ITargetTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITargetType> Pack(FlatBufferBuilder builder, ITargetTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITargetType(builder, _o.Type);
	}
}
