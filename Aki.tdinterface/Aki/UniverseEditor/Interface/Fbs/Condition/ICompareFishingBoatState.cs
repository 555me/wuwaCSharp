using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareFishingBoatState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsStop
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

	public int FishingPort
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

	public static ICompareFishingBoatState GetRootAsICompareFishingBoatState(ByteBuffer _bb)
	{
		return GetRootAsICompareFishingBoatState(_bb, default);
	}

	public static ICompareFishingBoatState GetRootAsICompareFishingBoatState(ByteBuffer _bb, ICompareFishingBoatState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareFishingBoatState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareFishingBoatState> CreateICompareFishingBoatState(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsStop = false, int FishingPort = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFishingPort(builder, FishingPort);
		AddNullMask(builder, NullMask);
		AddIsStop(builder, IsStop);
		AddType(builder, Type);
		return EndICompareFishingBoatState(builder);
	}

	public static void StartICompareFishingBoatState(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsStop(FlatBufferBuilder builder, bool isStop)
	{
		builder.AddBool(1, isStop, false);
	}

	public static void AddFishingPort(FlatBufferBuilder builder, int fishingPort)
	{
		builder.AddInt(2, fishingPort, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ICompareFishingBoatState> EndICompareFishingBoatState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareFishingBoatState>(builder.EndTable());
	}

	public ICompareFishingBoatStateT UnPack()
	{
		ICompareFishingBoatStateT compareFishingBoatStateT = new ICompareFishingBoatStateT();
		UnPackTo(compareFishingBoatStateT);
		return compareFishingBoatStateT;
	}

	public void UnPackTo(ICompareFishingBoatStateT _o)
	{
		_o.Type = Type;
		_o.IsStop = IsStop;
		_o.FishingPort = FishingPort;
		_o.NullMask = NullMask;
	}

	public static Offset<ICompareFishingBoatState> Pack(FlatBufferBuilder builder, ICompareFishingBoatStateT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareFishingBoatState(builder, _o.Type, _o.IsStop, _o.FishingPort, _o.NullMask);
	}
}
