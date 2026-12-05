using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAxisAngleMethodConfig : IFlatbufferObject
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

	public IVectorInfo? Axis
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Angle
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IAxisAngleMethodConfig GetRootAsIAxisAngleMethodConfig(ByteBuffer _bb)
	{
		return GetRootAsIAxisAngleMethodConfig(_bb, default);
	}

	public static IAxisAngleMethodConfig GetRootAsIAxisAngleMethodConfig(ByteBuffer _bb, IAxisAngleMethodConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAxisAngleMethodConfig __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IAxisAngleMethodConfig> CreateIAxisAngleMethodConfig(FlatBufferBuilder builder, ERotationType Type = ERotationType.Relative, float Time = 0f, float Cd = 0f, StringOffset CurveOffset = default(StringOffset), Offset<IVectorInfo> AxisOffset = default(Offset<IVectorInfo>), float Angle = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddAngle(builder, Angle);
		AddAxis(builder, AxisOffset);
		AddCurve(builder, CurveOffset);
		AddCd(builder, Cd);
		AddTime(builder, Time);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIAxisAngleMethodConfig(builder);
	}

	public static void StartIAxisAngleMethodConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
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

	public static void AddAxis(FlatBufferBuilder builder, Offset<IVectorInfo> axisOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, axisOffset.Value, 0);
	}

	public static void AddAngle(FlatBufferBuilder builder, float angle)
	{
		builder.AddFloat(5, angle, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IAxisAngleMethodConfig> EndIAxisAngleMethodConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAxisAngleMethodConfig>(builder.EndTable());
	}

	public IAxisAngleMethodConfigT UnPack()
	{
		IAxisAngleMethodConfigT axisAngleMethodConfigT = new IAxisAngleMethodConfigT();
		UnPackTo(axisAngleMethodConfigT);
		return axisAngleMethodConfigT;
	}

	public void UnPackTo(IAxisAngleMethodConfigT _o)
	{
		_o.Type = Type;
		_o.Time = Time;
		_o.Cd = Cd;
		_o.Curve = Curve;
		_o.Axis = (Axis.HasValue ? Axis.Value.UnPack() : null);
		_o.Angle = Angle;
		_o.NullMask = NullMask;
	}

	public static Offset<IAxisAngleMethodConfig> Pack(FlatBufferBuilder builder, IAxisAngleMethodConfigT _o)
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
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset curveOffset = ((_o.Curve == null) ? default(StringOffset) : builder.CreateString(_o.Curve));
		Offset<IVectorInfo> axisOffset = ((_o.Axis == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Axis));
		return CreateIAxisAngleMethodConfig(builder, _o.Type, _o.Time, _o.Cd, curveOffset, axisOffset, _o.Angle, _o.NullMask);
	}
}
