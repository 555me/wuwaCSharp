using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabInfiniteStageConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Duration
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

	public IDollGrabStageAudioState? AudioState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDollGrabStageAudioState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDollGrabInfiniteStageConfig GetRootAsIDollGrabInfiniteStageConfig(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabInfiniteStageConfig(_bb, default);
	}

	public static IDollGrabInfiniteStageConfig GetRootAsIDollGrabInfiniteStageConfig(ByteBuffer _bb, IDollGrabInfiniteStageConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabInfiniteStageConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDollGrabInfiniteStageConfig> CreateIDollGrabInfiniteStageConfig(FlatBufferBuilder builder, float Duration = 0f, Offset<IDollGrabStageAudioState> AudioStateOffset = default(Offset<IDollGrabStageAudioState>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAudioState(builder, AudioStateOffset);
		AddDuration(builder, Duration);
		return EndIDollGrabInfiniteStageConfig(builder);
	}

	public static void StartIDollGrabInfiniteStageConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(0, duration, 0.0);
	}

	public static void AddAudioState(FlatBufferBuilder builder, Offset<IDollGrabStageAudioState> audioStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, audioStateOffset.Value, 0);
	}

	public static Offset<IDollGrabInfiniteStageConfig> EndIDollGrabInfiniteStageConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrabInfiniteStageConfig>(builder.EndTable());
	}

	public IDollGrabInfiniteStageConfigT UnPack()
	{
		IDollGrabInfiniteStageConfigT dollGrabInfiniteStageConfigT = new IDollGrabInfiniteStageConfigT();
		UnPackTo(dollGrabInfiniteStageConfigT);
		return dollGrabInfiniteStageConfigT;
	}

	public void UnPackTo(IDollGrabInfiniteStageConfigT _o)
	{
		_o.Duration = Duration;
		_o.AudioState = (AudioState.HasValue ? AudioState.Value.UnPack() : null);
	}

	public static Offset<IDollGrabInfiniteStageConfig> Pack(FlatBufferBuilder builder, IDollGrabInfiniteStageConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDollGrabStageAudioState> audioStateOffset = ((_o.AudioState == null) ? default(Offset<IDollGrabStageAudioState>) : IDollGrabStageAudioState.Pack(builder, _o.AudioState));
		return CreateIDollGrabInfiniteStageConfig(builder, _o.Duration, audioStateOffset);
	}
}
