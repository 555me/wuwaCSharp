using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerInMech : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMechConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMechConditionType.PlayerInMech;
			}
			return (EMechConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsInMech
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckPlayerInMech GetRootAsICheckPlayerInMech(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerInMech(_bb, default);
	}

	public static ICheckPlayerInMech GetRootAsICheckPlayerInMech(ByteBuffer _bb, ICheckPlayerInMech obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerInMech __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPlayerInMech> CreateICheckPlayerInMech(FlatBufferBuilder builder, EMechConditionType Type = EMechConditionType.PlayerInMech, bool IsInMech = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsInMech(builder, IsInMech);
		AddType(builder, Type);
		return EndICheckPlayerInMech(builder);
	}

	public static void StartICheckPlayerInMech(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMechConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsInMech(FlatBufferBuilder builder, bool isInMech)
	{
		builder.AddBool(1, isInMech, false);
	}

	public static Offset<ICheckPlayerInMech> EndICheckPlayerInMech(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerInMech>(builder.EndTable());
	}

	public ICheckPlayerInMechT UnPack()
	{
		ICheckPlayerInMechT checkPlayerInMechT = new ICheckPlayerInMechT();
		UnPackTo(checkPlayerInMechT);
		return checkPlayerInMechT;
	}

	public void UnPackTo(ICheckPlayerInMechT _o)
	{
		_o.Type = Type;
		_o.IsInMech = IsInMech;
	}

	public static Offset<ICheckPlayerInMech> Pack(FlatBufferBuilder builder, ICheckPlayerInMechT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckPlayerInMech(builder, _o.Type, _o.IsInMech);
	}
}
