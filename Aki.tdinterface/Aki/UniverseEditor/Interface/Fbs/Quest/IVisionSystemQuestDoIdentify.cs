using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IVisionSystemQuestDoIdentify : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisionSystemQuestType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisionSystemQuestType.HasVisionGetTargetLevel;
			}
			return (EVisionSystemQuestType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisionSystemQuestDoIdentify GetRootAsIVisionSystemQuestDoIdentify(ByteBuffer _bb)
	{
		return GetRootAsIVisionSystemQuestDoIdentify(_bb, default);
	}

	public static IVisionSystemQuestDoIdentify GetRootAsIVisionSystemQuestDoIdentify(ByteBuffer _bb, IVisionSystemQuestDoIdentify obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisionSystemQuestDoIdentify __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisionSystemQuestDoIdentify> CreateIVisionSystemQuestDoIdentify(FlatBufferBuilder builder, EVisionSystemQuestType Type = EVisionSystemQuestType.HasVisionGetTargetLevel)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisionSystemQuestDoIdentify(builder);
	}

	public static void StartIVisionSystemQuestDoIdentify(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisionSystemQuestType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisionSystemQuestDoIdentify> EndIVisionSystemQuestDoIdentify(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisionSystemQuestDoIdentify>(builder.EndTable());
	}

	public IVisionSystemQuestDoIdentifyT UnPack()
	{
		IVisionSystemQuestDoIdentifyT visionSystemQuestDoIdentifyT = new IVisionSystemQuestDoIdentifyT();
		UnPackTo(visionSystemQuestDoIdentifyT);
		return visionSystemQuestDoIdentifyT;
	}

	public void UnPackTo(IVisionSystemQuestDoIdentifyT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisionSystemQuestDoIdentify> Pack(FlatBufferBuilder builder, IVisionSystemQuestDoIdentifyT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisionSystemQuestDoIdentify(builder, _o.Type);
	}
}
