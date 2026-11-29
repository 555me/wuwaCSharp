using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMonsterStandByConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Tag
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public int RepeatTimes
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

	public int EmotionId
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IMonsterStandByConfig GetRootAsIMonsterStandByConfig(ByteBuffer _bb)
	{
		return GetRootAsIMonsterStandByConfig(_bb, default);
	}

	public static IMonsterStandByConfig GetRootAsIMonsterStandByConfig(ByteBuffer _bb, IMonsterStandByConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterStandByConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTagBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTagArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IMonsterStandByConfig> CreateIMonsterStandByConfig(FlatBufferBuilder builder, StringOffset TagOffset = default(StringOffset), float Duration = 0f, int RepeatTimes = 0, int EmotionId = 0, byte NullMask = 0)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddEmotionId(builder, EmotionId);
		AddRepeatTimes(builder, RepeatTimes);
		AddDuration(builder, Duration);
		AddTag(builder, TagOffset);
		AddNullMask(builder, NullMask);
		return EndIMonsterStandByConfig(builder);
	}

	public static void StartIMonsterStandByConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTag(FlatBufferBuilder builder, StringOffset tagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tagOffset.Value, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(1, duration, 0.0);
	}

	public static void AddRepeatTimes(FlatBufferBuilder builder, int repeatTimes)
	{
		builder.AddInt(2, repeatTimes, 0);
	}

	public static void AddEmotionId(FlatBufferBuilder builder, int emotionId)
	{
		builder.AddInt(3, emotionId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IMonsterStandByConfig> EndIMonsterStandByConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterStandByConfig>(builder.EndTable());
	}

	public IMonsterStandByConfigT UnPack()
	{
		IMonsterStandByConfigT monsterStandByConfigT = new IMonsterStandByConfigT();
		UnPackTo(monsterStandByConfigT);
		return monsterStandByConfigT;
	}

	public void UnPackTo(IMonsterStandByConfigT _o)
	{
		_o.Tag = Tag;
		_o.Duration = Duration;
		_o.RepeatTimes = RepeatTimes;
		_o.EmotionId = EmotionId;
		_o.NullMask = NullMask;
	}

	public static Offset<IMonsterStandByConfig> Pack(FlatBufferBuilder builder, IMonsterStandByConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tagOffset = ((_o.Tag == null) ? default(StringOffset) : builder.CreateString(_o.Tag));
		return CreateIMonsterStandByConfig(builder, tagOffset, _o.Duration, _o.RepeatTimes, _o.EmotionId, _o.NullMask);
	}
}
