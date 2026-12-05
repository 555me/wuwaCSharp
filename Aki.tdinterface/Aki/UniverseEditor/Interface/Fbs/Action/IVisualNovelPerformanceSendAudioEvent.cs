using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformanceSendAudioEvent : IFlatbufferObject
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

	public string AudioEvent
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float EndFadeOutTime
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

	public bool IsNotCountTimeAndNotInterrupted
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool SkipOnUltraFastForward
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

	public static IVisualNovelPerformanceSendAudioEvent GetRootAsIVisualNovelPerformanceSendAudioEvent(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformanceSendAudioEvent(_bb, default);
	}

	public static IVisualNovelPerformanceSendAudioEvent GetRootAsIVisualNovelPerformanceSendAudioEvent(ByteBuffer _bb, IVisualNovelPerformanceSendAudioEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformanceSendAudioEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAudioEventBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAudioEventArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IVisualNovelPerformanceSendAudioEvent> CreateIVisualNovelPerformanceSendAudioEvent(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, StringOffset AudioEventOffset = default(StringOffset), float EndFadeOutTime = 0f, bool IsNotCountTimeAndNotInterrupted = false, bool SkipOnUltraFastForward = false, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddEndFadeOutTime(builder, EndFadeOutTime);
		AddAudioEvent(builder, AudioEventOffset);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddSkipOnUltraFastForward(builder, SkipOnUltraFastForward);
		AddIsNotCountTimeAndNotInterrupted(builder, IsNotCountTimeAndNotInterrupted);
		AddType(builder, Type);
		return EndIVisualNovelPerformanceSendAudioEvent(builder);
	}

	public static void StartIVisualNovelPerformanceSendAudioEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartTime(FlatBufferBuilder builder, float startTime)
	{
		builder.AddFloat(1, startTime, 0.0);
	}

	public static void AddAudioEvent(FlatBufferBuilder builder, StringOffset audioEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, audioEventOffset.Value, 0);
	}

	public static void AddEndFadeOutTime(FlatBufferBuilder builder, float endFadeOutTime)
	{
		builder.AddFloat(3, endFadeOutTime, 0.0);
	}

	public static void AddIsNotCountTimeAndNotInterrupted(FlatBufferBuilder builder, bool isNotCountTimeAndNotInterrupted)
	{
		builder.AddBool(4, isNotCountTimeAndNotInterrupted, false);
	}

	public static void AddSkipOnUltraFastForward(FlatBufferBuilder builder, bool skipOnUltraFastForward)
	{
		builder.AddBool(5, skipOnUltraFastForward, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPerformanceSendAudioEvent> EndIVisualNovelPerformanceSendAudioEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformanceSendAudioEvent>(builder.EndTable());
	}

	public IVisualNovelPerformanceSendAudioEventT UnPack()
	{
		IVisualNovelPerformanceSendAudioEventT visualNovelPerformanceSendAudioEventT = new IVisualNovelPerformanceSendAudioEventT();
		UnPackTo(visualNovelPerformanceSendAudioEventT);
		return visualNovelPerformanceSendAudioEventT;
	}

	public void UnPackTo(IVisualNovelPerformanceSendAudioEventT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.AudioEvent = AudioEvent;
		_o.EndFadeOutTime = EndFadeOutTime;
		_o.IsNotCountTimeAndNotInterrupted = IsNotCountTimeAndNotInterrupted;
		_o.SkipOnUltraFastForward = SkipOnUltraFastForward;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformanceSendAudioEvent> Pack(FlatBufferBuilder builder, IVisualNovelPerformanceSendAudioEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset audioEventOffset = ((_o.AudioEvent == null) ? default(StringOffset) : builder.CreateString(_o.AudioEvent));
		return CreateIVisualNovelPerformanceSendAudioEvent(builder, _o.Type, _o.StartTime, audioEventOffset, _o.EndFadeOutTime, _o.IsNotCountTimeAndNotInterrupted, _o.SkipOnUltraFastForward, _o.NullMask);
	}
}
