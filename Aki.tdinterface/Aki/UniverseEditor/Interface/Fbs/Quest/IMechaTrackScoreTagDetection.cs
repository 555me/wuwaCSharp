using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMechaTrackScoreTagDetection : IFlatbufferObject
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

	public static IMechaTrackScoreTagDetection GetRootAsIMechaTrackScoreTagDetection(ByteBuffer _bb)
	{
		return GetRootAsIMechaTrackScoreTagDetection(_bb, default);
	}

	public static IMechaTrackScoreTagDetection GetRootAsIMechaTrackScoreTagDetection(ByteBuffer _bb, IMechaTrackScoreTagDetection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechaTrackScoreTagDetection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechaTrackScoreTagDetection> CreateIMechaTrackScoreTagDetection(FlatBufferBuilder builder, EMechaTrackScoreDetectionType Type = EMechaTrackScoreDetectionType.StuntAction)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechaTrackScoreTagDetection(builder);
	}

	public static void StartIMechaTrackScoreTagDetection(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMechaTrackScoreDetectionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechaTrackScoreTagDetection> EndIMechaTrackScoreTagDetection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechaTrackScoreTagDetection>(builder.EndTable());
	}

	public IMechaTrackScoreTagDetectionT UnPack()
	{
		IMechaTrackScoreTagDetectionT mechaTrackScoreTagDetectionT = new IMechaTrackScoreTagDetectionT();
		UnPackTo(mechaTrackScoreTagDetectionT);
		return mechaTrackScoreTagDetectionT;
	}

	public void UnPackTo(IMechaTrackScoreTagDetectionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechaTrackScoreTagDetection> Pack(FlatBufferBuilder builder, IMechaTrackScoreTagDetectionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechaTrackScoreTagDetection(builder, _o.Type);
	}
}
