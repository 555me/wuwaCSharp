using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformanceSwitchAudioState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelPerformanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelPerformanceType.Enter;
			}
			return (EVisualNovelPerformanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float StartTime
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

	public IAudioState? AudioState
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IAudioState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IVisualNovelPerformanceSwitchAudioState GetRootAsIVisualNovelPerformanceSwitchAudioState(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformanceSwitchAudioState(_bb, default);
	}

	public static IVisualNovelPerformanceSwitchAudioState GetRootAsIVisualNovelPerformanceSwitchAudioState(ByteBuffer _bb, IVisualNovelPerformanceSwitchAudioState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformanceSwitchAudioState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelPerformanceSwitchAudioState> CreateIVisualNovelPerformanceSwitchAudioState(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, Offset<IAudioState> AudioStateOffset = default(Offset<IAudioState>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddAudioState(builder, AudioStateOffset);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVisualNovelPerformanceSwitchAudioState(builder);
	}

	public static void StartIVisualNovelPerformanceSwitchAudioState(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartTime(FlatBufferBuilder builder, float startTime)
	{
		builder.AddFloat(1, startTime, 0.0);
	}

	public static void AddAudioState(FlatBufferBuilder builder, Offset<IAudioState> audioStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, audioStateOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPerformanceSwitchAudioState> EndIVisualNovelPerformanceSwitchAudioState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformanceSwitchAudioState>(builder.EndTable());
	}

	public IVisualNovelPerformanceSwitchAudioStateT UnPack()
	{
		IVisualNovelPerformanceSwitchAudioStateT visualNovelPerformanceSwitchAudioStateT = new IVisualNovelPerformanceSwitchAudioStateT();
		UnPackTo(visualNovelPerformanceSwitchAudioStateT);
		return visualNovelPerformanceSwitchAudioStateT;
	}

	public void UnPackTo(IVisualNovelPerformanceSwitchAudioStateT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.AudioState = (AudioState.HasValue ? AudioState.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformanceSwitchAudioState> Pack(FlatBufferBuilder builder, IVisualNovelPerformanceSwitchAudioStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IAudioState> audioStateOffset = ((_o.AudioState == null) ? default(Offset<IAudioState>) : IAudioState.Pack(builder, _o.AudioState));
		return CreateIVisualNovelPerformanceSwitchAudioState(builder, _o.Type, _o.StartTime, audioStateOffset, _o.NullMask);
	}
}
