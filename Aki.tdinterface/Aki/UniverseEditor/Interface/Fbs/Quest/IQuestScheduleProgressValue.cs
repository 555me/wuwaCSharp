using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleProgressValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestScheduleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestScheduleType.None;
			}
			return (EQuestScheduleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetProgressEntity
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

	public static IQuestScheduleProgressValue GetRootAsIQuestScheduleProgressValue(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleProgressValue(_bb, default);
	}

	public static IQuestScheduleProgressValue GetRootAsIQuestScheduleProgressValue(ByteBuffer _bb, IQuestScheduleProgressValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleProgressValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestScheduleProgressValue> CreateIQuestScheduleProgressValue(FlatBufferBuilder builder, EQuestScheduleType Type = EQuestScheduleType.None, int TargetProgressEntity = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetProgressEntity(builder, TargetProgressEntity);
		AddType(builder, Type);
		return EndIQuestScheduleProgressValue(builder);
	}

	public static void StartIQuestScheduleProgressValue(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EQuestScheduleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetProgressEntity(FlatBufferBuilder builder, int targetProgressEntity)
	{
		builder.AddInt(1, targetProgressEntity, 0);
	}

	public static Offset<IQuestScheduleProgressValue> EndIQuestScheduleProgressValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleProgressValue>(builder.EndTable());
	}

	public IQuestScheduleProgressValueT UnPack()
	{
		IQuestScheduleProgressValueT questScheduleProgressValueT = new IQuestScheduleProgressValueT();
		UnPackTo(questScheduleProgressValueT);
		return questScheduleProgressValueT;
	}

	public void UnPackTo(IQuestScheduleProgressValueT _o)
	{
		_o.Type = Type;
		_o.TargetProgressEntity = TargetProgressEntity;
	}

	public static Offset<IQuestScheduleProgressValue> Pack(FlatBufferBuilder builder, IQuestScheduleProgressValueT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestScheduleProgressValue(builder, _o.Type, _o.TargetProgressEntity);
	}
}
