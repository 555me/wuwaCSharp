using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckHonamiStoryChestOpenTime : IFlatbufferObject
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

	public EHonamiStoryChestType ChestType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EHonamiStoryChestType.CommonChest;
			}
			return (EHonamiStoryChestType)__p.bb.Get(num + __p.bb_pos);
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

	public int Time
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ICheckHonamiStoryChestOpenTime GetRootAsICheckHonamiStoryChestOpenTime(ByteBuffer _bb)
	{
		return GetRootAsICheckHonamiStoryChestOpenTime(_bb, default);
	}

	public static ICheckHonamiStoryChestOpenTime GetRootAsICheckHonamiStoryChestOpenTime(ByteBuffer _bb, ICheckHonamiStoryChestOpenTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckHonamiStoryChestOpenTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckHonamiStoryChestOpenTime> CreateICheckHonamiStoryChestOpenTime(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, EHonamiStoryChestType ChestType = EHonamiStoryChestType.CommonChest, ECompare Compare = ECompare.Eq, int Time = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTime(builder, Time);
		AddCompare(builder, Compare);
		AddChestType(builder, ChestType);
		AddType(builder, Type);
		return EndICheckHonamiStoryChestOpenTime(builder);
	}

	public static void StartICheckHonamiStoryChestOpenTime(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddChestType(FlatBufferBuilder builder, EHonamiStoryChestType chestType)
	{
		builder.AddByte(1, (byte)chestType, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddTime(FlatBufferBuilder builder, int time)
	{
		builder.AddInt(3, time, 0);
	}

	public static Offset<ICheckHonamiStoryChestOpenTime> EndICheckHonamiStoryChestOpenTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckHonamiStoryChestOpenTime>(builder.EndTable());
	}

	public ICheckHonamiStoryChestOpenTimeT UnPack()
	{
		ICheckHonamiStoryChestOpenTimeT checkHonamiStoryChestOpenTimeT = new ICheckHonamiStoryChestOpenTimeT();
		UnPackTo(checkHonamiStoryChestOpenTimeT);
		return checkHonamiStoryChestOpenTimeT;
	}

	public void UnPackTo(ICheckHonamiStoryChestOpenTimeT _o)
	{
		_o.Type = Type;
		_o.ChestType = ChestType;
		_o.Compare = Compare;
		_o.Time = Time;
	}

	public static Offset<ICheckHonamiStoryChestOpenTime> Pack(FlatBufferBuilder builder, ICheckHonamiStoryChestOpenTimeT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckHonamiStoryChestOpenTime(builder, _o.Type, _o.ChestType, _o.Compare, _o.Time);
	}
}
