using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerCanJoinActivityType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckPlayerCanJoinActivityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckPlayerCanJoinActivityType.Rogue;
			}
			return (ECheckPlayerCanJoinActivityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool CanJoin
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

	public static ICheckPlayerCanJoinActivityType GetRootAsICheckPlayerCanJoinActivityType(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerCanJoinActivityType(_bb, default);
	}

	public static ICheckPlayerCanJoinActivityType GetRootAsICheckPlayerCanJoinActivityType(ByteBuffer _bb, ICheckPlayerCanJoinActivityType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerCanJoinActivityType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPlayerCanJoinActivityType> CreateICheckPlayerCanJoinActivityType(FlatBufferBuilder builder, ECheckPlayerCanJoinActivityType Type = ECheckPlayerCanJoinActivityType.Rogue, bool CanJoin = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCanJoin(builder, CanJoin);
		AddType(builder, Type);
		return EndICheckPlayerCanJoinActivityType(builder);
	}

	public static void StartICheckPlayerCanJoinActivityType(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckPlayerCanJoinActivityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCanJoin(FlatBufferBuilder builder, bool canJoin)
	{
		builder.AddBool(1, canJoin, false);
	}

	public static Offset<ICheckPlayerCanJoinActivityType> EndICheckPlayerCanJoinActivityType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerCanJoinActivityType>(builder.EndTable());
	}

	public ICheckPlayerCanJoinActivityTypeT UnPack()
	{
		ICheckPlayerCanJoinActivityTypeT checkPlayerCanJoinActivityTypeT = new ICheckPlayerCanJoinActivityTypeT();
		UnPackTo(checkPlayerCanJoinActivityTypeT);
		return checkPlayerCanJoinActivityTypeT;
	}

	public void UnPackTo(ICheckPlayerCanJoinActivityTypeT _o)
	{
		_o.Type = Type;
		_o.CanJoin = CanJoin;
	}

	public static Offset<ICheckPlayerCanJoinActivityType> Pack(FlatBufferBuilder builder, ICheckPlayerCanJoinActivityTypeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckPlayerCanJoinActivityType(builder, _o.Type, _o.CanJoin);
	}
}
