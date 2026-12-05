using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeElementalBoxStateTargetBoxId : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeElementalBoxStateTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChangeElementalBoxStateTargetType.Player;
			}
			return (EChangeElementalBoxStateTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetBoxId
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

	public static IChangeElementalBoxStateTargetBoxId GetRootAsIChangeElementalBoxStateTargetBoxId(ByteBuffer _bb)
	{
		return GetRootAsIChangeElementalBoxStateTargetBoxId(_bb, default);
	}

	public static IChangeElementalBoxStateTargetBoxId GetRootAsIChangeElementalBoxStateTargetBoxId(ByteBuffer _bb, IChangeElementalBoxStateTargetBoxId obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeElementalBoxStateTargetBoxId __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeElementalBoxStateTargetBoxId> CreateIChangeElementalBoxStateTargetBoxId(FlatBufferBuilder builder, EChangeElementalBoxStateTargetType Type = EChangeElementalBoxStateTargetType.Player, int TargetBoxId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetBoxId(builder, TargetBoxId);
		AddType(builder, Type);
		return EndIChangeElementalBoxStateTargetBoxId(builder);
	}

	public static void StartIChangeElementalBoxStateTargetBoxId(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EChangeElementalBoxStateTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetBoxId(FlatBufferBuilder builder, int targetBoxId)
	{
		builder.AddInt(1, targetBoxId, 0);
	}

	public static Offset<IChangeElementalBoxStateTargetBoxId> EndIChangeElementalBoxStateTargetBoxId(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeElementalBoxStateTargetBoxId>(builder.EndTable());
	}

	public IChangeElementalBoxStateTargetBoxIdT UnPack()
	{
		IChangeElementalBoxStateTargetBoxIdT changeElementalBoxStateTargetBoxIdT = new IChangeElementalBoxStateTargetBoxIdT();
		UnPackTo(changeElementalBoxStateTargetBoxIdT);
		return changeElementalBoxStateTargetBoxIdT;
	}

	public void UnPackTo(IChangeElementalBoxStateTargetBoxIdT _o)
	{
		_o.Type = Type;
		_o.TargetBoxId = TargetBoxId;
	}

	public static Offset<IChangeElementalBoxStateTargetBoxId> Pack(FlatBufferBuilder builder, IChangeElementalBoxStateTargetBoxIdT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChangeElementalBoxStateTargetBoxId(builder, _o.Type, _o.TargetBoxId);
	}
}
