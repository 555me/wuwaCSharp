using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICommonRotationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERotationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERotationType.Relative;
			}
			return (ERotationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Time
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

	public float Cd
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string Curve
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

	public static ICommonRotationConfig GetRootAsICommonRotationConfig(ByteBuffer _bb)
	{
		return GetRootAsICommonRotationConfig(_bb, default);
	}

	public static ICommonRotationConfig GetRootAsICommonRotationConfig(ByteBuffer _bb, ICommonRotationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonRotationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCurveBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetCurveArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ICommonRotationConfig> CreateICommonRotationConfig(FlatBufferBuilder builder, ERotationType Type = ERotationType.Relative, float Time = 0f, float Cd = 0f, StringOffset CurveOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCurve(builder, CurveOffset);
		AddCd(builder, Cd);
		AddTime(builder, Time);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICommonRotationConfig(builder);
	}

	public static void StartICommonRotationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ERotationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(1, time, 0.0);
	}

	public static void AddCd(FlatBufferBuilder builder, float cd)
	{
		builder.AddFloat(2, cd, 0.0);
	}

	public static void AddCurve(FlatBufferBuilder builder, StringOffset curveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, curveOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICommonRotationConfig> EndICommonRotationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonRotationConfig>(builder.EndTable());
	}

	public ICommonRotationConfigT UnPack()
	{
		ICommonRotationConfigT commonRotationConfigT = new ICommonRotationConfigT();
		UnPackTo(commonRotationConfigT);
		return commonRotationConfigT;
	}

	public void UnPackTo(ICommonRotationConfigT _o)
	{
		_o.Type = Type;
		_o.Time = Time;
		_o.Cd = Cd;
		_o.Curve = Curve;
		_o.NullMask = NullMask;
	}

	public static Offset<ICommonRotationConfig> Pack(FlatBufferBuilder builder, ICommonRotationConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset curveOffset = ((_o.Curve == null) ? default(StringOffset) : builder.CreateString(_o.Curve));
		return CreateICommonRotationConfig(builder, _o.Type, _o.Time, _o.Cd, curveOffset, _o.NullMask);
	}
}
