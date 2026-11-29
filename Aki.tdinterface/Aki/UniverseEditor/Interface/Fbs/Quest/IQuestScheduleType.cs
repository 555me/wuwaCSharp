using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleType : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestScheduleType GetRootAsIQuestScheduleType(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleType(_bb, default);
	}

	public static IQuestScheduleType GetRootAsIQuestScheduleType(ByteBuffer _bb, IQuestScheduleType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestScheduleType> CreateIQuestScheduleType(FlatBufferBuilder builder, EQuestScheduleType Type = EQuestScheduleType.None)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIQuestScheduleType(builder);
	}

	public static void StartIQuestScheduleType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EQuestScheduleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IQuestScheduleType> EndIQuestScheduleType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleType>(builder.EndTable());
	}

	public IQuestScheduleTypeT UnPack()
	{
		IQuestScheduleTypeT questScheduleTypeT = new IQuestScheduleTypeT();
		UnPackTo(questScheduleTypeT);
		return questScheduleTypeT;
	}

	public void UnPackTo(IQuestScheduleTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IQuestScheduleType> Pack(FlatBufferBuilder builder, IQuestScheduleTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestScheduleType(builder, _o.Type);
	}
}
