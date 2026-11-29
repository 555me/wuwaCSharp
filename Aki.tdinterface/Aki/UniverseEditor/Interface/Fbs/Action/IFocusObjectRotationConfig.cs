using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFocusObjectRotationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? TargetRotation
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string SpeedCurve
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

	public static IFocusObjectRotationConfig GetRootAsIFocusObjectRotationConfig(ByteBuffer _bb)
	{
		return GetRootAsIFocusObjectRotationConfig(_bb, default);
	}

	public static IFocusObjectRotationConfig GetRootAsIFocusObjectRotationConfig(ByteBuffer _bb, IFocusObjectRotationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFocusObjectRotationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSpeedCurveBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSpeedCurveArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFocusObjectRotationConfig> CreateIFocusObjectRotationConfig(FlatBufferBuilder builder, Offset<IVectorInfo> TargetRotationOffset = default(Offset<IVectorInfo>), StringOffset SpeedCurveOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpeedCurve(builder, SpeedCurveOffset);
		AddTargetRotation(builder, TargetRotationOffset);
		return EndIFocusObjectRotationConfig(builder);
	}

	public static void StartIFocusObjectRotationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTargetRotation(FlatBufferBuilder builder, Offset<IVectorInfo> targetRotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, targetRotationOffset.Value, 0);
	}

	public static void AddSpeedCurve(FlatBufferBuilder builder, StringOffset speedCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, speedCurveOffset.Value, 0);
	}

	public static Offset<IFocusObjectRotationConfig> EndIFocusObjectRotationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFocusObjectRotationConfig>(builder.EndTable());
	}

	public IFocusObjectRotationConfigT UnPack()
	{
		IFocusObjectRotationConfigT focusObjectRotationConfigT = new IFocusObjectRotationConfigT();
		UnPackTo(focusObjectRotationConfigT);
		return focusObjectRotationConfigT;
	}

	public void UnPackTo(IFocusObjectRotationConfigT _o)
	{
		_o.TargetRotation = (TargetRotation.HasValue ? TargetRotation.Value.UnPack() : null);
		_o.SpeedCurve = SpeedCurve;
	}

	public static Offset<IFocusObjectRotationConfig> Pack(FlatBufferBuilder builder, IFocusObjectRotationConfigT _o)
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
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> targetRotationOffset = ((_o.TargetRotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TargetRotation));
		StringOffset speedCurveOffset = ((_o.SpeedCurve == null) ? default(StringOffset) : builder.CreateString(_o.SpeedCurve));
		return CreateIFocusObjectRotationConfig(builder, targetRotationOffset, speedCurveOffset);
	}
}
