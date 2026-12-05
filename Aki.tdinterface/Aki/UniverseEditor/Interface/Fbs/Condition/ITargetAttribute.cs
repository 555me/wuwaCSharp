using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ITargetAttribute : IFlatbufferObject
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

	public static ITargetAttribute GetRootAsITargetAttribute(ByteBuffer _bb)
	{
		return GetRootAsITargetAttribute(_bb, default);
	}

	public static ITargetAttribute GetRootAsITargetAttribute(ByteBuffer _bb, ITargetAttribute obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetAttribute __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITargetAttribute> CreateITargetAttribute(FlatBufferBuilder builder, ETargetType Type = ETargetType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITargetAttribute(builder);
	}

	public static void StartITargetAttribute(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITargetAttribute> EndITargetAttribute(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITargetAttribute>(builder.EndTable());
	}

	public ITargetAttributeT UnPack()
	{
		ITargetAttributeT targetAttributeT = new ITargetAttributeT();
		UnPackTo(targetAttributeT);
		return targetAttributeT;
	}

	public void UnPackTo(ITargetAttributeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITargetAttribute> Pack(FlatBufferBuilder builder, ITargetAttributeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITargetAttribute(builder, _o.Type);
	}
}
