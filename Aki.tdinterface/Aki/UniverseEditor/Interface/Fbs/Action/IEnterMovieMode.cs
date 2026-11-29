using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterMovieMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IMovieCameraConfig? MovieCameraConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IMovieCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEnableFuncConfig? EnableFuncConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEnableFuncConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float BorderAnimDuration
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TEnterMovieModeDurationType DurationTypeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TEnterMovieModeDurationType.NONE;
			}
			return (TEnterMovieModeDurationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool AutoExitInFlow
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IEnterMovieMode GetRootAsIEnterMovieMode(ByteBuffer _bb)
	{
		return GetRootAsIEnterMovieMode(_bb, default);
	}

	public static IEnterMovieMode GetRootAsIEnterMovieMode(ByteBuffer _bb, IEnterMovieMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterMovieMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DurationType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IWaitMovieModeBorderAnimFinished DurationTypeAsIWaitMovieModeBorderAnimFinished()
	{
		return this.DurationType<IWaitMovieModeBorderAnimFinished>().Value;
	}

	public IWaitMovieModeFixedTime DurationTypeAsIWaitMovieModeFixedTime()
	{
		return this.DurationType<IWaitMovieModeFixedTime>().Value;
	}

	public static Offset<IEnterMovieMode> CreateIEnterMovieMode(FlatBufferBuilder builder, Offset<IMovieCameraConfig> MovieCameraConfigOffset = default(Offset<IMovieCameraConfig>), Offset<IEnableFuncConfig> EnableFuncConfigOffset = default(Offset<IEnableFuncConfig>), float BorderAnimDuration = 0f, TEnterMovieModeDurationType DurationType_type = TEnterMovieModeDurationType.NONE, int DurationTypeOffset = 0, bool AutoExitInFlow = false, byte NullMask = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddDurationType(builder, DurationTypeOffset);
		AddBorderAnimDuration(builder, BorderAnimDuration);
		AddEnableFuncConfig(builder, EnableFuncConfigOffset);
		AddMovieCameraConfig(builder, MovieCameraConfigOffset);
		AddNullMask(builder, NullMask);
		AddAutoExitInFlow(builder, AutoExitInFlow);
		AddDurationTypeType(builder, DurationType_type);
		return EndIEnterMovieMode(builder);
	}

	public static void StartIEnterMovieMode(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddMovieCameraConfig(FlatBufferBuilder builder, Offset<IMovieCameraConfig> movieCameraConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, movieCameraConfigOffset.Value, 0);
	}

	public static void AddEnableFuncConfig(FlatBufferBuilder builder, Offset<IEnableFuncConfig> enableFuncConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, enableFuncConfigOffset.Value, 0);
	}

	public static void AddBorderAnimDuration(FlatBufferBuilder builder, float borderAnimDuration)
	{
		builder.AddFloat(2, borderAnimDuration, 0.0);
	}

	public static void AddDurationTypeType(FlatBufferBuilder builder, TEnterMovieModeDurationType durationTypeType)
	{
		builder.AddByte(3, (byte)durationTypeType, (byte)0);
	}

	public static void AddDurationType(FlatBufferBuilder builder, int durationTypeOffset)
	{
		builder.AddOffset(4, durationTypeOffset, 0);
	}

	public static void AddAutoExitInFlow(FlatBufferBuilder builder, bool autoExitInFlow)
	{
		builder.AddBool(5, autoExitInFlow, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IEnterMovieMode> EndIEnterMovieMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterMovieMode>(builder.EndTable());
	}

	public IEnterMovieModeT UnPack()
	{
		IEnterMovieModeT enterMovieModeT = new IEnterMovieModeT();
		UnPackTo(enterMovieModeT);
		return enterMovieModeT;
	}

	public void UnPackTo(IEnterMovieModeT _o)
	{
		_o.MovieCameraConfig = (MovieCameraConfig.HasValue ? MovieCameraConfig.Value.UnPack() : null);
		_o.EnableFuncConfig = (EnableFuncConfig.HasValue ? EnableFuncConfig.Value.UnPack() : null);
		_o.BorderAnimDuration = BorderAnimDuration;
		_o.DurationType = new TEnterMovieModeDurationTypeUnion();
		_o.DurationType.Type = DurationTypeType;
		switch (DurationTypeType)
		{
		case TEnterMovieModeDurationType.IWaitMovieModeBorderAnimFinished:
			_o.DurationType.Value = (this.DurationType<IWaitMovieModeBorderAnimFinished>().HasValue ? this.DurationType<IWaitMovieModeBorderAnimFinished>().Value.UnPack() : null);
			break;
		case TEnterMovieModeDurationType.IWaitMovieModeFixedTime:
			_o.DurationType.Value = (this.DurationType<IWaitMovieModeFixedTime>().HasValue ? this.DurationType<IWaitMovieModeFixedTime>().Value.UnPack() : null);
			break;
		}
		_o.AutoExitInFlow = AutoExitInFlow;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnterMovieMode> Pack(FlatBufferBuilder builder, IEnterMovieModeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMovieCameraConfig> movieCameraConfigOffset = ((_o.MovieCameraConfig == null) ? default(Offset<IMovieCameraConfig>) : IMovieCameraConfig.Pack(builder, _o.MovieCameraConfig));
		Offset<IEnableFuncConfig> enableFuncConfigOffset = ((_o.EnableFuncConfig == null) ? default(Offset<IEnableFuncConfig>) : IEnableFuncConfig.Pack(builder, _o.EnableFuncConfig));
		TEnterMovieModeDurationType durationType_type = ((_o.DurationType != null) ? _o.DurationType.Type : TEnterMovieModeDurationType.NONE);
		int durationTypeOffset = ((_o.DurationType != null) ? TEnterMovieModeDurationTypeUnion.Pack(builder, _o.DurationType) : 0);
		return CreateIEnterMovieMode(builder, movieCameraConfigOffset, enableFuncConfigOffset, _o.BorderAnimDuration, durationType_type, durationTypeOffset, _o.AutoExitInFlow, _o.NullMask);
	}
}
