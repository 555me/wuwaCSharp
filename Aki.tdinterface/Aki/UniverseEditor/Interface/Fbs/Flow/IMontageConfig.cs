using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct IMontageConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public string ActionMontage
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

	public string InitState
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EndState
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool DisableBlinkCurve
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string MaleVariant
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IMontageConfig GetRootAsIMontageConfig(ByteBuffer _bb)
	{
		return GetRootAsIMontageConfig(_bb, default);
	}

	public static IMontageConfig GetRootAsIMontageConfig(ByteBuffer _bb, IMontageConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMontageConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActionMontageBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetActionMontageArray()
	{
		return __p.__vector_as_array<byte>(6);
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

	public Span<byte> GetInitStateBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetInitStateArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetEndStateBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetEndStateArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetMaleVariantBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetMaleVariantArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public static Offset<IMontageConfig> CreateIMontageConfig(FlatBufferBuilder builder, int Id = 0, StringOffset ActionMontageOffset = default(StringOffset), StringOffset ExpressionMontageOffset = default(StringOffset), StringOffset MouthSequenceOffset = default(StringOffset), StringOffset InitStateOffset = default(StringOffset), StringOffset EndStateOffset = default(StringOffset), bool DisableBlinkCurve = false, StringOffset MaleVariantOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddMaleVariant(builder, MaleVariantOffset);
		AddEndState(builder, EndStateOffset);
		AddInitState(builder, InitStateOffset);
		AddMouthSequence(builder, MouthSequenceOffset);
		AddExpressionMontage(builder, ExpressionMontageOffset);
		AddActionMontage(builder, ActionMontageOffset);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddDisableBlinkCurve(builder, DisableBlinkCurve);
		return EndIMontageConfig(builder);
	}

	public static void StartIMontageConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddActionMontage(FlatBufferBuilder builder, StringOffset actionMontageOffset)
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

	public static void AddInitState(FlatBufferBuilder builder, StringOffset initStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, initStateOffset.Value, 0);
	}

	public static void AddEndState(FlatBufferBuilder builder, StringOffset endStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, endStateOffset.Value, 0);
	}

	public static void AddDisableBlinkCurve(FlatBufferBuilder builder, bool disableBlinkCurve)
	{
		builder.AddBool(6, disableBlinkCurve, false);
	}

	public static void AddMaleVariant(FlatBufferBuilder builder, StringOffset maleVariantOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, maleVariantOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IMontageConfig> EndIMontageConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMontageConfig>(builder.EndTable());
	}

	public IMontageConfigT UnPack()
	{
		IMontageConfigT montageConfigT = new IMontageConfigT();
		UnPackTo(montageConfigT);
		return montageConfigT;
	}

	public void UnPackTo(IMontageConfigT _o)
	{
		_o.Id = Id;
		_o.ActionMontage = ActionMontage;
		_o.ExpressionMontage = ExpressionMontage;
		_o.MouthSequence = MouthSequence;
		_o.InitState = InitState;
		_o.EndState = EndState;
		_o.DisableBlinkCurve = DisableBlinkCurve;
		_o.MaleVariant = MaleVariant;
		_o.NullMask = NullMask;
	}

	public static Offset<IMontageConfig> Pack(FlatBufferBuilder builder, IMontageConfigT _o)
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
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset actionMontageOffset = ((_o.ActionMontage == null) ? default(StringOffset) : builder.CreateString(_o.ActionMontage));
		StringOffset expressionMontageOffset = ((_o.ExpressionMontage == null) ? default(StringOffset) : builder.CreateString(_o.ExpressionMontage));
		StringOffset mouthSequenceOffset = ((_o.MouthSequence == null) ? default(StringOffset) : builder.CreateString(_o.MouthSequence));
		StringOffset initStateOffset = ((_o.InitState == null) ? default(StringOffset) : builder.CreateString(_o.InitState));
		StringOffset endStateOffset = ((_o.EndState == null) ? default(StringOffset) : builder.CreateString(_o.EndState));
		StringOffset maleVariantOffset = ((_o.MaleVariant == null) ? default(StringOffset) : builder.CreateString(_o.MaleVariant));
		return CreateIMontageConfig(builder, _o.Id, actionMontageOffset, expressionMontageOffset, mouthSequenceOffset, initStateOffset, endStateOffset, _o.DisableBlinkCurve, maleVariantOffset, _o.NullMask);
	}
}
