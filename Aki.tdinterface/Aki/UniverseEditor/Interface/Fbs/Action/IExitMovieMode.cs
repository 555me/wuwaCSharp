using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExitMovieMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float BorderAnimDuration
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TEnterMovieModeDurationType.NONE;
			}
			return (TEnterMovieModeDurationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMovieModeFadeOutMaskConfig? FadeOutMaskConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IMovieModeFadeOutMaskConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IExitMovieMode GetRootAsIExitMovieMode(ByteBuffer _bb)
	{
		return GetRootAsIExitMovieMode(_bb, default);
	}

	public static IExitMovieMode GetRootAsIExitMovieMode(ByteBuffer _bb, IExitMovieMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExitMovieMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DurationType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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

	public static Offset<IExitMovieMode> CreateIExitMovieMode(FlatBufferBuilder builder, float BorderAnimDuration = 0f, TEnterMovieModeDurationType DurationType_type = TEnterMovieModeDurationType.NONE, int DurationTypeOffset = 0, Offset<IMovieModeFadeOutMaskConfig> FadeOutMaskConfigOffset = default(Offset<IMovieModeFadeOutMaskConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddFadeOutMaskConfig(builder, FadeOutMaskConfigOffset);
		AddDurationType(builder, DurationTypeOffset);
		AddBorderAnimDuration(builder, BorderAnimDuration);
		AddNullMask(builder, NullMask);
		AddDurationTypeType(builder, DurationType_type);
		return EndIExitMovieMode(builder);
	}

	public static void StartIExitMovieMode(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddBorderAnimDuration(FlatBufferBuilder builder, float borderAnimDuration)
	{
		builder.AddFloat(0, borderAnimDuration, 0.0);
	}

	public static void AddDurationTypeType(FlatBufferBuilder builder, TEnterMovieModeDurationType durationTypeType)
	{
		builder.AddByte(1, (byte)durationTypeType, (byte)0);
	}

	public static void AddDurationType(FlatBufferBuilder builder, int durationTypeOffset)
	{
		builder.AddOffset(2, durationTypeOffset, 0);
	}

	public static void AddFadeOutMaskConfig(FlatBufferBuilder builder, Offset<IMovieModeFadeOutMaskConfig> fadeOutMaskConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, fadeOutMaskConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IExitMovieMode> EndIExitMovieMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExitMovieMode>(builder.EndTable());
	}

	public IExitMovieModeT UnPack()
	{
		IExitMovieModeT exitMovieModeT = new IExitMovieModeT();
		UnPackTo(exitMovieModeT);
		return exitMovieModeT;
	}

	public void UnPackTo(IExitMovieModeT _o)
	{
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
		_o.FadeOutMaskConfig = (FadeOutMaskConfig.HasValue ? FadeOutMaskConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IExitMovieMode> Pack(FlatBufferBuilder builder, IExitMovieModeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TEnterMovieModeDurationType durationType_type = ((_o.DurationType != null) ? _o.DurationType.Type : TEnterMovieModeDurationType.NONE);
		int durationTypeOffset = ((_o.DurationType != null) ? TEnterMovieModeDurationTypeUnion.Pack(builder, _o.DurationType) : 0);
		Offset<IMovieModeFadeOutMaskConfig> fadeOutMaskConfigOffset = ((_o.FadeOutMaskConfig == null) ? default(Offset<IMovieModeFadeOutMaskConfig>) : IMovieModeFadeOutMaskConfig.Pack(builder, _o.FadeOutMaskConfig));
		return CreateIExitMovieMode(builder, _o.BorderAnimDuration, durationType_type, durationTypeOffset, fadeOutMaskConfigOffset, _o.NullMask);
	}
}
