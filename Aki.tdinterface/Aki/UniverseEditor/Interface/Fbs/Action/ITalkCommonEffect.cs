using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkCommonEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkEffectType.Effect;
			}
			return (ETalkEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Path
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IAbsolutePos2? Pos2
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IAbsolutePos2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool StartFromLoop
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ITalkCommonEffect GetRootAsITalkCommonEffect(ByteBuffer _bb)
	{
		return GetRootAsITalkCommonEffect(_bb, default);
	}

	public static ITalkCommonEffect GetRootAsITalkCommonEffect(ByteBuffer _bb, ITalkCommonEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkCommonEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITalkCommonEffect> CreateITalkCommonEffect(FlatBufferBuilder builder, ETalkEffectType Type = ETalkEffectType.Effect, StringOffset PathOffset = default(StringOffset), Offset<IAbsolutePos2> Pos2Offset = default(Offset<IAbsolutePos2>), bool StartFromLoop = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPos2(builder, Pos2Offset);
		AddPath(builder, PathOffset);
		AddNullMask(builder, NullMask);
		AddStartFromLoop(builder, StartFromLoop);
		AddType(builder, Type);
		return EndITalkCommonEffect(builder);
	}

	public static void StartITalkCommonEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pathOffset.Value, 0);
	}

	public static void AddPos2(FlatBufferBuilder builder, Offset<IAbsolutePos2> pos2Offset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, pos2Offset.Value, 0);
	}

	public static void AddStartFromLoop(FlatBufferBuilder builder, bool startFromLoop)
	{
		builder.AddBool(3, startFromLoop, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ITalkCommonEffect> EndITalkCommonEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkCommonEffect>(builder.EndTable());
	}

	public ITalkCommonEffectT UnPack()
	{
		ITalkCommonEffectT talkCommonEffectT = new ITalkCommonEffectT();
		UnPackTo(talkCommonEffectT);
		return talkCommonEffectT;
	}

	public void UnPackTo(ITalkCommonEffectT _o)
	{
		_o.Type = Type;
		_o.Path = Path;
		_o.Pos2 = (Pos2.HasValue ? Pos2.Value.UnPack() : null);
		_o.StartFromLoop = StartFromLoop;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkCommonEffect> Pack(FlatBufferBuilder builder, ITalkCommonEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		Offset<IAbsolutePos2> pos2Offset = ((_o.Pos2 == null) ? default(Offset<IAbsolutePos2>) : IAbsolutePos2.Pack(builder, _o.Pos2));
		return CreateITalkCommonEffect(builder, _o.Type, pathOffset, pos2Offset, _o.StartFromLoop, _o.NullMask);
	}
}
