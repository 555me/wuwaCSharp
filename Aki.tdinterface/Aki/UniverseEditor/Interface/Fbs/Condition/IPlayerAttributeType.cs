using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPlayerAttributeType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerAttributeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerAttributeType.Health;
			}
			return (EPlayerAttributeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayerAttributeType GetRootAsIPlayerAttributeType(ByteBuffer _bb)
	{
		return GetRootAsIPlayerAttributeType(_bb, default);
	}

	public static IPlayerAttributeType GetRootAsIPlayerAttributeType(ByteBuffer _bb, IPlayerAttributeType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerAttributeType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerAttributeType> CreateIPlayerAttributeType(FlatBufferBuilder builder, EPlayerAttributeType Type = EPlayerAttributeType.Health)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPlayerAttributeType(builder);
	}

	public static void StartIPlayerAttributeType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerAttributeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPlayerAttributeType> EndIPlayerAttributeType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerAttributeType>(builder.EndTable());
	}

	public IPlayerAttributeTypeT UnPack()
	{
		IPlayerAttributeTypeT playerAttributeTypeT = new IPlayerAttributeTypeT();
		UnPackTo(playerAttributeTypeT);
		return playerAttributeTypeT;
	}

	public void UnPackTo(IPlayerAttributeTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPlayerAttributeType> Pack(FlatBufferBuilder builder, IPlayerAttributeTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayerAttributeType(builder, _o.Type);
	}
}
