using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IScanTraceEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Effect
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

	public int Target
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IScanTraceEffect GetRootAsIScanTraceEffect(ByteBuffer _bb)
	{
		return GetRootAsIScanTraceEffect(_bb, default);
	}

	public static IScanTraceEffect GetRootAsIScanTraceEffect(ByteBuffer _bb, IScanTraceEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IScanTraceEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEffectArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IScanTraceEffect> CreateIScanTraceEffect(FlatBufferBuilder builder, StringOffset EffectOffset = default(StringOffset), int Target = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTarget(builder, Target);
		AddEffect(builder, EffectOffset);
		return EndIScanTraceEffect(builder);
	}

	public static void StartIScanTraceEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEffect(FlatBufferBuilder builder, StringOffset effectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectOffset.Value, 0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int target)
	{
		builder.AddInt(1, target, 0);
	}

	public static Offset<IScanTraceEffect> EndIScanTraceEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IScanTraceEffect>(builder.EndTable());
	}

	public IScanTraceEffectT UnPack()
	{
		IScanTraceEffectT scanTraceEffectT = new IScanTraceEffectT();
		UnPackTo(scanTraceEffectT);
		return scanTraceEffectT;
	}

	public void UnPackTo(IScanTraceEffectT _o)
	{
		_o.Effect = Effect;
		_o.Target = Target;
	}

	public static Offset<IScanTraceEffect> Pack(FlatBufferBuilder builder, IScanTraceEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset effectOffset = ((_o.Effect == null) ? default(StringOffset) : builder.CreateString(_o.Effect));
		return CreateIScanTraceEffect(builder, effectOffset, _o.Target);
	}
}
