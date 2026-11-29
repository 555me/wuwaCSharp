using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsTrackingQuest : IFlatbufferObject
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

	public int QuestId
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

	public bool IsTracking
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ICheckIsTrackingQuest GetRootAsICheckIsTrackingQuest(ByteBuffer _bb)
	{
		return GetRootAsICheckIsTrackingQuest(_bb, default);
	}

	public static ICheckIsTrackingQuest GetRootAsICheckIsTrackingQuest(ByteBuffer _bb, ICheckIsTrackingQuest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsTrackingQuest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsTrackingQuest> CreateICheckIsTrackingQuest(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int QuestId = 0, bool IsTracking = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddQuestId(builder, QuestId);
		AddIsTracking(builder, IsTracking);
		AddType(builder, Type);
		return EndICheckIsTrackingQuest(builder);
	}

	public static void StartICheckIsTrackingQuest(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddQuestId(FlatBufferBuilder builder, int questId)
	{
		builder.AddInt(1, questId, 0);
	}

	public static void AddIsTracking(FlatBufferBuilder builder, bool isTracking)
	{
		builder.AddBool(2, isTracking, false);
	}

	public static Offset<ICheckIsTrackingQuest> EndICheckIsTrackingQuest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsTrackingQuest>(builder.EndTable());
	}

	public ICheckIsTrackingQuestT UnPack()
	{
		ICheckIsTrackingQuestT checkIsTrackingQuestT = new ICheckIsTrackingQuestT();
		UnPackTo(checkIsTrackingQuestT);
		return checkIsTrackingQuestT;
	}

	public void UnPackTo(ICheckIsTrackingQuestT _o)
	{
		_o.Type = Type;
		_o.QuestId = QuestId;
		_o.IsTracking = IsTracking;
	}

	public static Offset<ICheckIsTrackingQuest> Pack(FlatBufferBuilder builder, ICheckIsTrackingQuestT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckIsTrackingQuest(builder, _o.Type, _o.QuestId, _o.IsTracking);
	}
}
