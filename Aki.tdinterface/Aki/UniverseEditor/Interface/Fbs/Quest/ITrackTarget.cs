using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTrackType TrackTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTrackType.NONE;
			}
			return (TTrackType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETrackViewMode TrackViewMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ETrackViewMode.All;
			}
			return (ETrackViewMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Range
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ViewRange
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IZaxisViewRange? ZaxisViewRange
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IZaxisViewRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ETrackEffect Effect
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ETrackEffect.LongLightBeam;
			}
			return (ETrackEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ITrackEffectAutoChange? EffectOption
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackEffectAutoChange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static ITrackTarget GetRootAsITrackTarget(ByteBuffer _bb)
	{
		return GetRootAsITrackTarget(_bb, default);
	}

	public static ITrackTarget GetRootAsITrackTarget(ByteBuffer _bb, ITrackTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TrackType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITrackCaptureVisions TrackTypeAsITrackCaptureVisions()
	{
		return this.TrackType<ITrackCaptureVisions>().Value;
	}

	public ITrackEntities TrackTypeAsITrackEntities()
	{
		return this.TrackType<ITrackEntities>().Value;
	}

	public ITrackEntityGroup TrackTypeAsITrackEntityGroup()
	{
		return this.TrackType<ITrackEntityGroup>().Value;
	}

	public ITrackLevelPlay TrackTypeAsITrackLevelPlay()
	{
		return this.TrackType<ITrackLevelPlay>().Value;
	}

	public ITrackLocations TrackTypeAsITrackLocations()
	{
		return this.TrackType<ITrackLocations>().Value;
	}

	public static Offset<ITrackTarget> CreateITrackTarget(FlatBufferBuilder builder, TTrackType TrackType_type = TTrackType.NONE, int TrackTypeOffset = 0, ETrackViewMode TrackViewMode = ETrackViewMode.All, float Range = 0f, float ViewRange = 0f, Offset<IZaxisViewRange> ZaxisViewRangeOffset = default(Offset<IZaxisViewRange>), ETrackEffect Effect = ETrackEffect.LongLightBeam, Offset<ITrackEffectAutoChange> EffectOptionOffset = default(Offset<ITrackEffectAutoChange>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddEffectOption(builder, EffectOptionOffset);
		AddZaxisViewRange(builder, ZaxisViewRangeOffset);
		AddViewRange(builder, ViewRange);
		AddRange(builder, Range);
		AddTrackType(builder, TrackTypeOffset);
		AddNullMask(builder, NullMask);
		AddEffect(builder, Effect);
		AddTrackViewMode(builder, TrackViewMode);
		AddTrackTypeType(builder, TrackType_type);
		return EndITrackTarget(builder);
	}

	public static void StartITrackTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddTrackTypeType(FlatBufferBuilder builder, TTrackType trackTypeType)
	{
		builder.AddByte(0, (byte)trackTypeType, (byte)0);
	}

	public static void AddTrackType(FlatBufferBuilder builder, int trackTypeOffset)
	{
		builder.AddOffset(1, trackTypeOffset, 0);
	}

	public static void AddTrackViewMode(FlatBufferBuilder builder, ETrackViewMode trackViewMode)
	{
		builder.AddByte(2, (byte)trackViewMode, (byte)0);
	}

	public static void AddRange(FlatBufferBuilder builder, float range)
	{
		builder.AddFloat(3, range, 0.0);
	}

	public static void AddViewRange(FlatBufferBuilder builder, float viewRange)
	{
		builder.AddFloat(4, viewRange, 0.0);
	}

	public static void AddZaxisViewRange(FlatBufferBuilder builder, Offset<IZaxisViewRange> zaxisViewRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, zaxisViewRangeOffset.Value, 0);
	}

	public static void AddEffect(FlatBufferBuilder builder, ETrackEffect effect)
	{
		builder.AddByte(6, (byte)effect, (byte)0);
	}

	public static void AddEffectOption(FlatBufferBuilder builder, Offset<ITrackEffectAutoChange> effectOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, effectOptionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ITrackTarget> EndITrackTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrackTarget>(builder.EndTable());
	}

	public ITrackTargetT UnPack()
	{
		ITrackTargetT trackTargetT = new ITrackTargetT();
		UnPackTo(trackTargetT);
		return trackTargetT;
	}

	public void UnPackTo(ITrackTargetT _o)
	{
		_o.TrackType = new TTrackTypeUnion();
		_o.TrackType.Type = TrackTypeType;
		switch (TrackTypeType)
		{
		case TTrackType.ITrackCaptureVisions:
			_o.TrackType.Value = (this.TrackType<ITrackCaptureVisions>().HasValue ? this.TrackType<ITrackCaptureVisions>().Value.UnPack() : null);
			break;
		case TTrackType.ITrackEntities:
			_o.TrackType.Value = (this.TrackType<ITrackEntities>().HasValue ? this.TrackType<ITrackEntities>().Value.UnPack() : null);
			break;
		case TTrackType.ITrackEntityGroup:
			_o.TrackType.Value = (this.TrackType<ITrackEntityGroup>().HasValue ? this.TrackType<ITrackEntityGroup>().Value.UnPack() : null);
			break;
		case TTrackType.ITrackLevelPlay:
			_o.TrackType.Value = (this.TrackType<ITrackLevelPlay>().HasValue ? this.TrackType<ITrackLevelPlay>().Value.UnPack() : null);
			break;
		case TTrackType.ITrackLocations:
			_o.TrackType.Value = (this.TrackType<ITrackLocations>().HasValue ? this.TrackType<ITrackLocations>().Value.UnPack() : null);
			break;
		}
		_o.TrackViewMode = TrackViewMode;
		_o.Range = Range;
		_o.ViewRange = ViewRange;
		_o.ZaxisViewRange = (ZaxisViewRange.HasValue ? ZaxisViewRange.Value.UnPack() : null);
		_o.Effect = Effect;
		_o.EffectOption = (EffectOption.HasValue ? EffectOption.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITrackTarget> Pack(FlatBufferBuilder builder, ITrackTargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTrackType trackType_type = ((_o.TrackType != null) ? _o.TrackType.Type : TTrackType.NONE);
		int trackTypeOffset = ((_o.TrackType != null) ? TTrackTypeUnion.Pack(builder, _o.TrackType) : 0);
		Offset<IZaxisViewRange> zaxisViewRangeOffset = ((_o.ZaxisViewRange == null) ? default(Offset<IZaxisViewRange>) : IZaxisViewRange.Pack(builder, _o.ZaxisViewRange));
		Offset<ITrackEffectAutoChange> effectOptionOffset = ((_o.EffectOption == null) ? default(Offset<ITrackEffectAutoChange>) : ITrackEffectAutoChange.Pack(builder, _o.EffectOption));
		return CreateITrackTarget(builder, trackType_type, trackTypeOffset, _o.TrackViewMode, _o.Range, _o.ViewRange, zaxisViewRangeOffset, _o.Effect, effectOptionOffset, _o.NullMask);
	}
}
