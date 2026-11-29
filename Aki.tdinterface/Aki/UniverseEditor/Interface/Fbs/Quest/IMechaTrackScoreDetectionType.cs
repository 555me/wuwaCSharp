using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMechaTrackScoreDetectionType : IFlatbufferObject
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

	public static IMechaTrackScoreDetectionType GetRootAsIMechaTrackScoreDetectionType(ByteBuffer _bb)
	{
		return GetRootAsIMechaTrackScoreDetectionType(_bb, default);
	}

	public static IMechaTrackScoreDetectionType GetRootAsIMechaTrackScoreDetectionType(ByteBuffer _bb, IMechaTrackScoreDetectionType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechaTrackScoreDetectionType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechaTrackScoreDetectionType> CreateIMechaTrackScoreDetectionType(FlatBufferBuilder builder, EMechaTrackScoreDetectionType Type = EMechaTrackScoreDetectionType.StuntAction)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechaTrackScoreDetectionType(builder);
	}

	public static void StartIMechaTrackScoreDetectionType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMechaTrackScoreDetectionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechaTrackScoreDetectionType> EndIMechaTrackScoreDetectionType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechaTrackScoreDetectionType>(builder.EndTable());
	}

	public IMechaTrackScoreDetectionTypeT UnPack()
	{
		IMechaTrackScoreDetectionTypeT mechaTrackScoreDetectionTypeT = new IMechaTrackScoreDetectionTypeT();
		UnPackTo(mechaTrackScoreDetectionTypeT);
		return mechaTrackScoreDetectionTypeT;
	}

	public void UnPackTo(IMechaTrackScoreDetectionTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechaTrackScoreDetectionType> Pack(FlatBufferBuilder builder, IMechaTrackScoreDetectionTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechaTrackScoreDetectionType(builder, _o.Type);
	}
}
