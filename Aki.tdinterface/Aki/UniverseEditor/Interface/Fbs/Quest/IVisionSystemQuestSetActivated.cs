using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IVisionSystemQuestSetActivated : IFlatbufferObject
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

	public EVisionSetType SetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVisionSetType.None;
			}
			return (EVisionSetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisionSystemQuestSetActivated GetRootAsIVisionSystemQuestSetActivated(ByteBuffer _bb)
	{
		return GetRootAsIVisionSystemQuestSetActivated(_bb, default);
	}

	public static IVisionSystemQuestSetActivated GetRootAsIVisionSystemQuestSetActivated(ByteBuffer _bb, IVisionSystemQuestSetActivated obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisionSystemQuestSetActivated __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisionSystemQuestSetActivated> CreateIVisionSystemQuestSetActivated(FlatBufferBuilder builder, EVisionSystemQuestType Type = EVisionSystemQuestType.HasVisionGetTargetLevel, EVisionSetType SetType = EVisionSetType.None)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSetType(builder, SetType);
		AddType(builder, Type);
		return EndIVisionSystemQuestSetActivated(builder);
	}

	public static void StartIVisionSystemQuestSetActivated(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVisionSystemQuestType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSetType(FlatBufferBuilder builder, EVisionSetType setType)
	{
		builder.AddByte(1, (byte)setType, (byte)0);
	}

	public static Offset<IVisionSystemQuestSetActivated> EndIVisionSystemQuestSetActivated(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisionSystemQuestSetActivated>(builder.EndTable());
	}

	public IVisionSystemQuestSetActivatedT UnPack()
	{
		IVisionSystemQuestSetActivatedT visionSystemQuestSetActivatedT = new IVisionSystemQuestSetActivatedT();
		UnPackTo(visionSystemQuestSetActivatedT);
		return visionSystemQuestSetActivatedT;
	}

	public void UnPackTo(IVisionSystemQuestSetActivatedT _o)
	{
		_o.Type = Type;
		_o.SetType = SetType;
	}

	public static Offset<IVisionSystemQuestSetActivated> Pack(FlatBufferBuilder builder, IVisionSystemQuestSetActivatedT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisionSystemQuestSetActivated(builder, _o.Type, _o.SetType);
	}
}
