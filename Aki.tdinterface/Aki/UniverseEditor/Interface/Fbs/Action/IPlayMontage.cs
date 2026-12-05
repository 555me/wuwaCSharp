using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayMontage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IActionMontage? ActionMontage
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IActionMontage).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string ExpressionMontage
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

	public string MouthSequence
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Duration
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static IPlayMontage GetRootAsIPlayMontage(ByteBuffer _bb)
	{
		return GetRootAsIPlayMontage(_bb, default);
	}

	public static IPlayMontage GetRootAsIPlayMontage(ByteBuffer _bb, IPlayMontage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayMontage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetExpressionMontageBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetExpressionMontageArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetMouthSequenceBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMouthSequenceArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IPlayMontage> CreateIPlayMontage(FlatBufferBuilder builder, int EntityId = 0, Offset<IActionMontage> ActionMontageOffset = default(Offset<IActionMontage>), StringOffset ExpressionMontageOffset = default(StringOffset), StringOffset MouthSequenceOffset = default(StringOffset), int Duration = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDuration(builder, Duration);
		AddMouthSequence(builder, MouthSequenceOffset);
		AddExpressionMontage(builder, ExpressionMontageOffset);
		AddActionMontage(builder, ActionMontageOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		return EndIPlayMontage(builder);
	}

	public static void StartIPlayMontage(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddActionMontage(FlatBufferBuilder builder, Offset<IActionMontage> actionMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actionMontageOffset.Value, 0);
	}

	public static void AddExpressionMontage(FlatBufferBuilder builder, StringOffset expressionMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, expressionMontageOffset.Value, 0);
	}

	public static void AddMouthSequence(FlatBufferBuilder builder, StringOffset mouthSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, mouthSequenceOffset.Value, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, int duration)
	{
		builder.AddInt(4, duration, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IPlayMontage> EndIPlayMontage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayMontage>(builder.EndTable());
	}

	public IPlayMontageT UnPack()
	{
		IPlayMontageT playMontageT = new IPlayMontageT();
		UnPackTo(playMontageT);
		return playMontageT;
	}

	public void UnPackTo(IPlayMontageT _o)
	{
		_o.EntityId = EntityId;
		_o.ActionMontage = (ActionMontage.HasValue ? ActionMontage.Value.UnPack() : null);
		_o.ExpressionMontage = ExpressionMontage;
		_o.MouthSequence = MouthSequence;
		_o.Duration = Duration;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayMontage> Pack(FlatBufferBuilder builder, IPlayMontageT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActionMontage> actionMontageOffset = ((_o.ActionMontage == null) ? default(Offset<IActionMontage>) : IActionMontage.Pack(builder, _o.ActionMontage));
		StringOffset expressionMontageOffset = ((_o.ExpressionMontage == null) ? default(StringOffset) : builder.CreateString(_o.ExpressionMontage));
		StringOffset mouthSequenceOffset = ((_o.MouthSequence == null) ? default(StringOffset) : builder.CreateString(_o.MouthSequence));
		return CreateIPlayMontage(builder, _o.EntityId, actionMontageOffset, expressionMontageOffset, mouthSequenceOffset, _o.Duration, _o.NullMask);
	}
}
