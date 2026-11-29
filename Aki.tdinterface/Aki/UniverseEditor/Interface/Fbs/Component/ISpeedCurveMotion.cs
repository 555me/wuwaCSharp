using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpeedCurveMotion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string SpeedCurve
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpeedCurveMotion GetRootAsISpeedCurveMotion(ByteBuffer _bb)
	{
		return GetRootAsISpeedCurveMotion(_bb, default);
	}

	public static ISpeedCurveMotion GetRootAsISpeedCurveMotion(ByteBuffer _bb, ISpeedCurveMotion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpeedCurveMotion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSpeedCurveBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetSpeedCurveArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ISpeedCurveMotion> CreateISpeedCurveMotion(FlatBufferBuilder builder, StringOffset SpeedCurveOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddSpeedCurve(builder, SpeedCurveOffset);
		return EndISpeedCurveMotion(builder);
	}

	public static void StartISpeedCurveMotion(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddSpeedCurve(FlatBufferBuilder builder, StringOffset speedCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, speedCurveOffset.Value, 0);
	}

	public static Offset<ISpeedCurveMotion> EndISpeedCurveMotion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpeedCurveMotion>(builder.EndTable());
	}

	public ISpeedCurveMotionT UnPack()
	{
		ISpeedCurveMotionT speedCurveMotionT = new ISpeedCurveMotionT();
		UnPackTo(speedCurveMotionT);
		return speedCurveMotionT;
	}

	public void UnPackTo(ISpeedCurveMotionT _o)
	{
		_o.SpeedCurve = SpeedCurve;
	}

	public static Offset<ISpeedCurveMotion> Pack(FlatBufferBuilder builder, ISpeedCurveMotionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset speedCurveOffset = ((_o.SpeedCurve == null) ? default(StringOffset) : builder.CreateString(_o.SpeedCurve));
		return CreateISpeedCurveMotion(builder, speedCurveOffset);
	}
}
