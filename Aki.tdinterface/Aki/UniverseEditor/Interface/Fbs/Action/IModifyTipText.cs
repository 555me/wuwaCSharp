using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyTipText : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractEffectType.ModifyTipText;
			}
			return (EInteractEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DelayTime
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

	public string TipText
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

	public static IModifyTipText GetRootAsIModifyTipText(ByteBuffer _bb)
	{
		return GetRootAsIModifyTipText(_bb, default);
	}

	public static IModifyTipText GetRootAsIModifyTipText(ByteBuffer _bb, IModifyTipText obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyTipText __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTipTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTipTextArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IModifyTipText> CreateIModifyTipText(FlatBufferBuilder builder, EInteractEffectType Type = EInteractEffectType.ModifyTipText, float DelayTime = 0f, StringOffset TipTextOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTipText(builder, TipTextOffset);
		AddDelayTime(builder, DelayTime);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIModifyTipText(builder);
	}

	public static void StartIModifyTipText(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(1, delayTime, 0.0);
	}

	public static void AddTipText(FlatBufferBuilder builder, StringOffset tipTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tipTextOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IModifyTipText> EndIModifyTipText(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModifyTipText>(builder.EndTable());
	}

	public IModifyTipTextT UnPack()
	{
		IModifyTipTextT modifyTipTextT = new IModifyTipTextT();
		UnPackTo(modifyTipTextT);
		return modifyTipTextT;
	}

	public void UnPackTo(IModifyTipTextT _o)
	{
		_o.Type = Type;
		_o.DelayTime = DelayTime;
		_o.TipText = TipText;
		_o.NullMask = NullMask;
	}

	public static Offset<IModifyTipText> Pack(FlatBufferBuilder builder, IModifyTipTextT _o)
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
		StringOffset tipTextOffset = ((_o.TipText == null) ? default(StringOffset) : builder.CreateString(_o.TipText));
		return CreateIModifyTipText(builder, _o.Type, _o.DelayTime, tipTextOffset, _o.NullMask);
	}
}
