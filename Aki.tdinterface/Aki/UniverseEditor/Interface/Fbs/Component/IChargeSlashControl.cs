using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IChargeSlashControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECurveControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECurveControlType.ChargeSlash;
			}
			return (ECurveControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int UpHeight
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

	public string UpCurvePath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChargeSlashControl GetRootAsIChargeSlashControl(ByteBuffer _bb)
	{
		return GetRootAsIChargeSlashControl(_bb, default);
	}

	public static IChargeSlashControl GetRootAsIChargeSlashControl(ByteBuffer _bb, IChargeSlashControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChargeSlashControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetUpCurvePathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetUpCurvePathArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IChargeSlashControl> CreateIChargeSlashControl(FlatBufferBuilder builder, ECurveControlType Type = ECurveControlType.ChargeSlash, int UpHeight = 0, StringOffset UpCurvePathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddUpCurvePath(builder, UpCurvePathOffset);
		AddUpHeight(builder, UpHeight);
		AddType(builder, Type);
		return EndIChargeSlashControl(builder);
	}

	public static void StartIChargeSlashControl(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECurveControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddUpHeight(FlatBufferBuilder builder, int upHeight)
	{
		builder.AddInt(1, upHeight, 0);
	}

	public static void AddUpCurvePath(FlatBufferBuilder builder, StringOffset upCurvePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, upCurvePathOffset.Value, 0);
	}

	public static Offset<IChargeSlashControl> EndIChargeSlashControl(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChargeSlashControl>(builder.EndTable());
	}

	public IChargeSlashControlT UnPack()
	{
		IChargeSlashControlT chargeSlashControlT = new IChargeSlashControlT();
		UnPackTo(chargeSlashControlT);
		return chargeSlashControlT;
	}

	public void UnPackTo(IChargeSlashControlT _o)
	{
		_o.Type = Type;
		_o.UpHeight = UpHeight;
		_o.UpCurvePath = UpCurvePath;
	}

	public static Offset<IChargeSlashControl> Pack(FlatBufferBuilder builder, IChargeSlashControlT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset upCurvePathOffset = ((_o.UpCurvePath == null) ? default(StringOffset) : builder.CreateString(_o.UpCurvePath));
		return CreateIChargeSlashControl(builder, _o.Type, _o.UpHeight, upCurvePathOffset);
	}
}
