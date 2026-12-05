using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMechaTrackCountDownTip : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrampleTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrampleTipType.CountDownTextTip;
			}
			return (ETrampleTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidCountDownTip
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMechaTrackCountDownTip GetRootAsIMechaTrackCountDownTip(ByteBuffer _bb)
	{
		return GetRootAsIMechaTrackCountDownTip(_bb, default);
	}

	public static IMechaTrackCountDownTip GetRootAsIMechaTrackCountDownTip(ByteBuffer _bb, IMechaTrackCountDownTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechaTrackCountDownTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidCountDownTipBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidCountDownTipArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IMechaTrackCountDownTip> CreateIMechaTrackCountDownTip(FlatBufferBuilder builder, ETrampleTipType Type = ETrampleTipType.CountDownTextTip, StringOffset TidCountDownTipOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTidCountDownTip(builder, TidCountDownTipOffset);
		AddType(builder, Type);
		return EndIMechaTrackCountDownTip(builder);
	}

	public static void StartIMechaTrackCountDownTip(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETrampleTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTidCountDownTip(FlatBufferBuilder builder, StringOffset tidCountDownTipOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidCountDownTipOffset.Value, 0);
	}

	public static Offset<IMechaTrackCountDownTip> EndIMechaTrackCountDownTip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechaTrackCountDownTip>(builder.EndTable());
	}

	public IMechaTrackCountDownTipT UnPack()
	{
		IMechaTrackCountDownTipT mechaTrackCountDownTipT = new IMechaTrackCountDownTipT();
		UnPackTo(mechaTrackCountDownTipT);
		return mechaTrackCountDownTipT;
	}

	public void UnPackTo(IMechaTrackCountDownTipT _o)
	{
		_o.Type = Type;
		_o.TidCountDownTip = TidCountDownTip;
	}

	public static Offset<IMechaTrackCountDownTip> Pack(FlatBufferBuilder builder, IMechaTrackCountDownTipT _o)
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
		StringOffset tidCountDownTipOffset = ((_o.TidCountDownTip == null) ? default(StringOffset) : builder.CreateString(_o.TidCountDownTip));
		return CreateIMechaTrackCountDownTip(builder, _o.Type, tidCountDownTipOffset);
	}
}
