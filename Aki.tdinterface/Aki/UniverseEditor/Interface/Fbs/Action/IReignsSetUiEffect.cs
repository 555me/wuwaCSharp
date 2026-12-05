using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IReignsSetUiEffect : IFlatbufferObject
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

	public bool IsVisible
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IReignsSetUiEffect GetRootAsIReignsSetUiEffect(ByteBuffer _bb)
	{
		return GetRootAsIReignsSetUiEffect(_bb, default);
	}

	public static IReignsSetUiEffect GetRootAsIReignsSetUiEffect(ByteBuffer _bb, IReignsSetUiEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReignsSetUiEffect __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IReignsSetUiEffect> CreateIReignsSetUiEffect(FlatBufferBuilder builder, StringOffset EffectOffset = default(StringOffset), bool IsVisible = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEffect(builder, EffectOffset);
		AddIsVisible(builder, IsVisible);
		return EndIReignsSetUiEffect(builder);
	}

	public static void StartIReignsSetUiEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEffect(FlatBufferBuilder builder, StringOffset effectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectOffset.Value, 0);
	}

	public static void AddIsVisible(FlatBufferBuilder builder, bool isVisible)
	{
		builder.AddBool(1, isVisible, false);
	}

	public static Offset<IReignsSetUiEffect> EndIReignsSetUiEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReignsSetUiEffect>(builder.EndTable());
	}

	public IReignsSetUiEffectT UnPack()
	{
		IReignsSetUiEffectT reignsSetUiEffectT = new IReignsSetUiEffectT();
		UnPackTo(reignsSetUiEffectT);
		return reignsSetUiEffectT;
	}

	public void UnPackTo(IReignsSetUiEffectT _o)
	{
		_o.Effect = Effect;
		_o.IsVisible = IsVisible;
	}

	public static Offset<IReignsSetUiEffect> Pack(FlatBufferBuilder builder, IReignsSetUiEffectT _o)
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
		return CreateIReignsSetUiEffect(builder, effectOffset, _o.IsVisible);
	}
}
