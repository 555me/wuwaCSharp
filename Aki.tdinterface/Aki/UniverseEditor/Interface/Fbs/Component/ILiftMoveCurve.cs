using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILiftMoveCurve : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Curve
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiftMoveCurve GetRootAsILiftMoveCurve(ByteBuffer _bb)
	{
		return GetRootAsILiftMoveCurve(_bb, default);
	}

	public static ILiftMoveCurve GetRootAsILiftMoveCurve(ByteBuffer _bb, ILiftMoveCurve obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiftMoveCurve __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCurveBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCurveArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ILiftMoveCurve> CreateILiftMoveCurve(FlatBufferBuilder builder, StringOffset CurveOffset = default(StringOffset), float Time = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTime(builder, Time);
		AddCurve(builder, CurveOffset);
		return EndILiftMoveCurve(builder);
	}

	public static void StartILiftMoveCurve(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCurve(FlatBufferBuilder builder, StringOffset curveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, curveOffset.Value, 0);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(1, time, 0.0);
	}

	public static Offset<ILiftMoveCurve> EndILiftMoveCurve(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiftMoveCurve>(builder.EndTable());
	}

	public ILiftMoveCurveT UnPack()
	{
		ILiftMoveCurveT liftMoveCurveT = new ILiftMoveCurveT();
		UnPackTo(liftMoveCurveT);
		return liftMoveCurveT;
	}

	public void UnPackTo(ILiftMoveCurveT _o)
	{
		_o.Curve = Curve;
		_o.Time = Time;
	}

	public static Offset<ILiftMoveCurve> Pack(FlatBufferBuilder builder, ILiftMoveCurveT _o)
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
		StringOffset curveOffset = ((_o.Curve == null) ? default(StringOffset) : builder.CreateString(_o.Curve));
		return CreateILiftMoveCurve(builder, curveOffset, _o.Time);
	}
}
