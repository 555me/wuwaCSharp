using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMechaTrackScoreStuntAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMechaTrackScoreDetectionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMechaTrackScoreDetectionType.StuntAction;
			}
			return (EMechaTrackScoreDetectionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMechaTrackScoreStuntAction GetRootAsIMechaTrackScoreStuntAction(ByteBuffer _bb)
	{
		return GetRootAsIMechaTrackScoreStuntAction(_bb, default);
	}

	public static IMechaTrackScoreStuntAction GetRootAsIMechaTrackScoreStuntAction(ByteBuffer _bb, IMechaTrackScoreStuntAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechaTrackScoreStuntAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechaTrackScoreStuntAction> CreateIMechaTrackScoreStuntAction(FlatBufferBuilder builder, EMechaTrackScoreDetectionType Type = EMechaTrackScoreDetectionType.StuntAction)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechaTrackScoreStuntAction(builder);
	}

	public static void StartIMechaTrackScoreStuntAction(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMechaTrackScoreDetectionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechaTrackScoreStuntAction> EndIMechaTrackScoreStuntAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechaTrackScoreStuntAction>(builder.EndTable());
	}

	public IMechaTrackScoreStuntActionT UnPack()
	{
		IMechaTrackScoreStuntActionT mechaTrackScoreStuntActionT = new IMechaTrackScoreStuntActionT();
		UnPackTo(mechaTrackScoreStuntActionT);
		return mechaTrackScoreStuntActionT;
	}

	public void UnPackTo(IMechaTrackScoreStuntActionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechaTrackScoreStuntAction> Pack(FlatBufferBuilder builder, IMechaTrackScoreStuntActionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechaTrackScoreStuntAction(builder, _o.Type);
	}
}
