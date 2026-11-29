using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IEaseCurveCustom : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEaseCurveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEaseCurveType.Preset;
			}
			return (EEaseCurveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string CustomCurve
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

	public static IEaseCurveCustom GetRootAsIEaseCurveCustom(ByteBuffer _bb)
	{
		return GetRootAsIEaseCurveCustom(_bb, default);
	}

	public static IEaseCurveCustom GetRootAsIEaseCurveCustom(ByteBuffer _bb, IEaseCurveCustom obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEaseCurveCustom __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCustomCurveBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCustomCurveArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IEaseCurveCustom> CreateIEaseCurveCustom(FlatBufferBuilder builder, EEaseCurveType Type = EEaseCurveType.Preset, StringOffset CustomCurveOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCustomCurve(builder, CustomCurveOffset);
		AddType(builder, Type);
		return EndIEaseCurveCustom(builder);
	}

	public static void StartIEaseCurveCustom(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEaseCurveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCustomCurve(FlatBufferBuilder builder, StringOffset customCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, customCurveOffset.Value, 0);
	}

	public static Offset<IEaseCurveCustom> EndIEaseCurveCustom(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEaseCurveCustom>(builder.EndTable());
	}

	public IEaseCurveCustomT UnPack()
	{
		IEaseCurveCustomT easeCurveCustomT = new IEaseCurveCustomT();
		UnPackTo(easeCurveCustomT);
		return easeCurveCustomT;
	}

	public void UnPackTo(IEaseCurveCustomT _o)
	{
		_o.Type = Type;
		_o.CustomCurve = CustomCurve;
	}

	public static Offset<IEaseCurveCustom> Pack(FlatBufferBuilder builder, IEaseCurveCustomT _o)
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
		StringOffset customCurveOffset = ((_o.CustomCurve == null) ? default(StringOffset) : builder.CreateString(_o.CustomCurve));
		return CreateIEaseCurveCustom(builder, _o.Type, customCurveOffset);
	}
}
