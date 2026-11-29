using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckInfrActivityExp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Exp
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ICheckInfrActivityExp GetRootAsICheckInfrActivityExp(ByteBuffer _bb)
	{
		return GetRootAsICheckInfrActivityExp(_bb, default);
	}

	public static ICheckInfrActivityExp GetRootAsICheckInfrActivityExp(ByteBuffer _bb, ICheckInfrActivityExp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckInfrActivityExp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckInfrActivityExp> CreateICheckInfrActivityExp(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, ECompare Compare = ECompare.Eq, int Exp = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddExp(builder, Exp);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckInfrActivityExp(builder);
	}

	public static void StartICheckInfrActivityExp(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddExp(FlatBufferBuilder builder, int exp)
	{
		builder.AddInt(2, exp, 0);
	}

	public static Offset<ICheckInfrActivityExp> EndICheckInfrActivityExp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckInfrActivityExp>(builder.EndTable());
	}

	public ICheckInfrActivityExpT UnPack()
	{
		ICheckInfrActivityExpT checkInfrActivityExpT = new ICheckInfrActivityExpT();
		UnPackTo(checkInfrActivityExpT);
		return checkInfrActivityExpT;
	}

	public void UnPackTo(ICheckInfrActivityExpT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.Exp = Exp;
	}

	public static Offset<ICheckInfrActivityExp> Pack(FlatBufferBuilder builder, ICheckInfrActivityExpT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckInfrActivityExp(builder, _o.Type, _o.Compare, _o.Exp);
	}
}
