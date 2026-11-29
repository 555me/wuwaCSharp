using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IWaitMovieModeFixedTime : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnterMovieModeDurationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnterMovieModeDurationType.BorderAnimFinished;
			}
			return (EEnterMovieModeDurationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Duration
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWaitMovieModeFixedTime GetRootAsIWaitMovieModeFixedTime(ByteBuffer _bb)
	{
		return GetRootAsIWaitMovieModeFixedTime(_bb, default);
	}

	public static IWaitMovieModeFixedTime GetRootAsIWaitMovieModeFixedTime(ByteBuffer _bb, IWaitMovieModeFixedTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWaitMovieModeFixedTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWaitMovieModeFixedTime> CreateIWaitMovieModeFixedTime(FlatBufferBuilder builder, EEnterMovieModeDurationType Type = EEnterMovieModeDurationType.BorderAnimFinished, float Duration = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDuration(builder, Duration);
		AddType(builder, Type);
		return EndIWaitMovieModeFixedTime(builder);
	}

	public static void StartIWaitMovieModeFixedTime(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEnterMovieModeDurationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(1, duration, 0.0);
	}

	public static Offset<IWaitMovieModeFixedTime> EndIWaitMovieModeFixedTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWaitMovieModeFixedTime>(builder.EndTable());
	}

	public IWaitMovieModeFixedTimeT UnPack()
	{
		IWaitMovieModeFixedTimeT waitMovieModeFixedTimeT = new IWaitMovieModeFixedTimeT();
		UnPackTo(waitMovieModeFixedTimeT);
		return waitMovieModeFixedTimeT;
	}

	public void UnPackTo(IWaitMovieModeFixedTimeT _o)
	{
		_o.Type = Type;
		_o.Duration = Duration;
	}

	public static Offset<IWaitMovieModeFixedTime> Pack(FlatBufferBuilder builder, IWaitMovieModeFixedTimeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWaitMovieModeFixedTime(builder, _o.Type, _o.Duration);
	}
}
