using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckHonamiStoryTowerComplete : IFlatbufferObject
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

	public int ActivityId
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

	public int Floor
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

	public static ICheckHonamiStoryTowerComplete GetRootAsICheckHonamiStoryTowerComplete(ByteBuffer _bb)
	{
		return GetRootAsICheckHonamiStoryTowerComplete(_bb, default);
	}

	public static ICheckHonamiStoryTowerComplete GetRootAsICheckHonamiStoryTowerComplete(ByteBuffer _bb, ICheckHonamiStoryTowerComplete obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckHonamiStoryTowerComplete __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckHonamiStoryTowerComplete> CreateICheckHonamiStoryTowerComplete(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int ActivityId = 0, int Floor = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFloor(builder, Floor);
		AddActivityId(builder, ActivityId);
		AddType(builder, Type);
		return EndICheckHonamiStoryTowerComplete(builder);
	}

	public static void StartICheckHonamiStoryTowerComplete(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddActivityId(FlatBufferBuilder builder, int activityId)
	{
		builder.AddInt(1, activityId, 0);
	}

	public static void AddFloor(FlatBufferBuilder builder, int floor)
	{
		builder.AddInt(2, floor, 0);
	}

	public static Offset<ICheckHonamiStoryTowerComplete> EndICheckHonamiStoryTowerComplete(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckHonamiStoryTowerComplete>(builder.EndTable());
	}

	public ICheckHonamiStoryTowerCompleteT UnPack()
	{
		ICheckHonamiStoryTowerCompleteT checkHonamiStoryTowerCompleteT = new ICheckHonamiStoryTowerCompleteT();
		UnPackTo(checkHonamiStoryTowerCompleteT);
		return checkHonamiStoryTowerCompleteT;
	}

	public void UnPackTo(ICheckHonamiStoryTowerCompleteT _o)
	{
		_o.Type = Type;
		_o.ActivityId = ActivityId;
		_o.Floor = Floor;
	}

	public static Offset<ICheckHonamiStoryTowerComplete> Pack(FlatBufferBuilder builder, ICheckHonamiStoryTowerCompleteT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckHonamiStoryTowerComplete(builder, _o.Type, _o.ActivityId, _o.Floor);
	}
}
