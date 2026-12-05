using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IVisionSystemQuestBase : IFlatbufferObject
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

	public static IVisionSystemQuestBase GetRootAsIVisionSystemQuestBase(ByteBuffer _bb)
	{
		return GetRootAsIVisionSystemQuestBase(_bb, default);
	}

	public static IVisionSystemQuestBase GetRootAsIVisionSystemQuestBase(ByteBuffer _bb, IVisionSystemQuestBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisionSystemQuestBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisionSystemQuestBase> CreateIVisionSystemQuestBase(FlatBufferBuilder builder, EVisionSystemQuestType Type = EVisionSystemQuestType.HasVisionGetTargetLevel)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisionSystemQuestBase(builder);
	}

	public static void StartIVisionSystemQuestBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisionSystemQuestType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisionSystemQuestBase> EndIVisionSystemQuestBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisionSystemQuestBase>(builder.EndTable());
	}

	public IVisionSystemQuestBaseT UnPack()
	{
		IVisionSystemQuestBaseT visionSystemQuestBaseT = new IVisionSystemQuestBaseT();
		UnPackTo(visionSystemQuestBaseT);
		return visionSystemQuestBaseT;
	}

	public void UnPackTo(IVisionSystemQuestBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisionSystemQuestBase> Pack(FlatBufferBuilder builder, IVisionSystemQuestBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisionSystemQuestBase(builder, _o.Type);
	}
}
