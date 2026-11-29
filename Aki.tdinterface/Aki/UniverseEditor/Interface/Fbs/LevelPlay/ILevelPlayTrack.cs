using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayTrack : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TrackRadius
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

	public int TrackPriority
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

	public int RangeEntity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelPlayTrack GetRootAsILevelPlayTrack(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayTrack(_bb, default);
	}

	public static ILevelPlayTrack GetRootAsILevelPlayTrack(ByteBuffer _bb, ILevelPlayTrack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayTrack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayTrack> CreateILevelPlayTrack(FlatBufferBuilder builder, int TrackRadius = 0, int TrackPriority = 0, int RangeEntity = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddRangeEntity(builder, RangeEntity);
		AddTrackPriority(builder, TrackPriority);
		AddTrackRadius(builder, TrackRadius);
		AddNullMask(builder, NullMask);
		return EndILevelPlayTrack(builder);
	}

	public static void StartILevelPlayTrack(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTrackRadius(FlatBufferBuilder builder, int trackRadius)
	{
		builder.AddInt(0, trackRadius, 0);
	}

	public static void AddTrackPriority(FlatBufferBuilder builder, int trackPriority)
	{
		builder.AddInt(1, trackPriority, 0);
	}

	public static void AddRangeEntity(FlatBufferBuilder builder, int rangeEntity)
	{
		builder.AddInt(2, rangeEntity, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ILevelPlayTrack> EndILevelPlayTrack(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayTrack>(builder.EndTable());
	}

	public ILevelPlayTrackT UnPack()
	{
		ILevelPlayTrackT levelPlayTrackT = new ILevelPlayTrackT();
		UnPackTo(levelPlayTrackT);
		return levelPlayTrackT;
	}

	public void UnPackTo(ILevelPlayTrackT _o)
	{
		_o.TrackRadius = TrackRadius;
		_o.TrackPriority = TrackPriority;
		_o.RangeEntity = RangeEntity;
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelPlayTrack> Pack(FlatBufferBuilder builder, ILevelPlayTrackT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelPlayTrack(builder, _o.TrackRadius, _o.TrackPriority, _o.RangeEntity, _o.NullMask);
	}
}
