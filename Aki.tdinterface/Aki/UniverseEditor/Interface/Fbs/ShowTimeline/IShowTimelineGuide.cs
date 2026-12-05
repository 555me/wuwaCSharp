using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineGuide : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTimelineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTimelineType.Checkpoint;
			}
			return (EShowTimelineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int GuideStepId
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

	public static IShowTimelineGuide GetRootAsIShowTimelineGuide(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineGuide(_bb, default);
	}

	public static IShowTimelineGuide GetRootAsIShowTimelineGuide(ByteBuffer _bb, IShowTimelineGuide obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineGuide __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowTimelineGuide> CreateIShowTimelineGuide(FlatBufferBuilder builder, EShowTimelineType Type = EShowTimelineType.Checkpoint, int GuideStepId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGuideStepId(builder, GuideStepId);
		AddType(builder, Type);
		return EndIShowTimelineGuide(builder);
	}

	public static void StartIShowTimelineGuide(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EShowTimelineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGuideStepId(FlatBufferBuilder builder, int guideStepId)
	{
		builder.AddInt(1, guideStepId, 0);
	}

	public static Offset<IShowTimelineGuide> EndIShowTimelineGuide(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineGuide>(builder.EndTable());
	}

	public IShowTimelineGuideT UnPack()
	{
		IShowTimelineGuideT showTimelineGuideT = new IShowTimelineGuideT();
		UnPackTo(showTimelineGuideT);
		return showTimelineGuideT;
	}

	public void UnPackTo(IShowTimelineGuideT _o)
	{
		_o.Type = Type;
		_o.GuideStepId = GuideStepId;
	}

	public static Offset<IShowTimelineGuide> Pack(FlatBufferBuilder builder, IShowTimelineGuideT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIShowTimelineGuide(builder, _o.Type, _o.GuideStepId);
	}
}
