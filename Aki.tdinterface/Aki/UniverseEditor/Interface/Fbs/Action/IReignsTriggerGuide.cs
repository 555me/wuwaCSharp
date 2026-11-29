using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IReignsTriggerGuide : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GuideId
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IReignsTriggerGuide GetRootAsIReignsTriggerGuide(ByteBuffer _bb)
	{
		return GetRootAsIReignsTriggerGuide(_bb, default);
	}

	public static IReignsTriggerGuide GetRootAsIReignsTriggerGuide(ByteBuffer _bb, IReignsTriggerGuide obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReignsTriggerGuide __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IReignsTriggerGuide> CreateIReignsTriggerGuide(FlatBufferBuilder builder, int GuideId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddGuideId(builder, GuideId);
		return EndIReignsTriggerGuide(builder);
	}

	public static void StartIReignsTriggerGuide(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddGuideId(FlatBufferBuilder builder, int guideId)
	{
		builder.AddInt(0, guideId, 0);
	}

	public static Offset<IReignsTriggerGuide> EndIReignsTriggerGuide(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReignsTriggerGuide>(builder.EndTable());
	}

	public IReignsTriggerGuideT UnPack()
	{
		IReignsTriggerGuideT reignsTriggerGuideT = new IReignsTriggerGuideT();
		UnPackTo(reignsTriggerGuideT);
		return reignsTriggerGuideT;
	}

	public void UnPackTo(IReignsTriggerGuideT _o)
	{
		_o.GuideId = GuideId;
	}

	public static Offset<IReignsTriggerGuide> Pack(FlatBufferBuilder builder, IReignsTriggerGuideT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIReignsTriggerGuide(builder, _o.GuideId);
	}
}
