using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMotorHookEndDir : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? EndRot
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

	public string TransitionCurve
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

	public static IMotorHookEndDir GetRootAsIMotorHookEndDir(ByteBuffer _bb)
	{
		return GetRootAsIMotorHookEndDir(_bb, default);
	}

	public static IMotorHookEndDir GetRootAsIMotorHookEndDir(ByteBuffer _bb, IMotorHookEndDir obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorHookEndDir __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTransitionCurveBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTransitionCurveArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IMotorHookEndDir> CreateIMotorHookEndDir(FlatBufferBuilder builder, Offset<IVectorInfo> EndRotOffset = default(Offset<IVectorInfo>), StringOffset TransitionCurveOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTransitionCurve(builder, TransitionCurveOffset);
		AddEndRot(builder, EndRotOffset);
		return EndIMotorHookEndDir(builder);
	}

	public static void StartIMotorHookEndDir(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEndRot(FlatBufferBuilder builder, Offset<IVectorInfo> endRotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, endRotOffset.Value, 0);
	}

	public static void AddTransitionCurve(FlatBufferBuilder builder, StringOffset transitionCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, transitionCurveOffset.Value, 0);
	}

	public static Offset<IMotorHookEndDir> EndIMotorHookEndDir(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorHookEndDir>(builder.EndTable());
	}

	public IMotorHookEndDirT UnPack()
	{
		IMotorHookEndDirT motorHookEndDirT = new IMotorHookEndDirT();
		UnPackTo(motorHookEndDirT);
		return motorHookEndDirT;
	}

	public void UnPackTo(IMotorHookEndDirT _o)
	{
		_o.EndRot = (EndRot.HasValue ? EndRot.Value.UnPack() : null);
		_o.TransitionCurve = TransitionCurve;
	}

	public static Offset<IMotorHookEndDir> Pack(FlatBufferBuilder builder, IMotorHookEndDirT _o)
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
		Offset<IVectorInfo> endRotOffset = ((_o.EndRot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.EndRot));
		StringOffset transitionCurveOffset = ((_o.TransitionCurve == null) ? default(StringOffset) : builder.CreateString(_o.TransitionCurve));
		return CreateIMotorHookEndDir(builder, endRotOffset, transitionCurveOffset);
	}
}
