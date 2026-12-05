using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRenderTrajectoryConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Time
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string Effect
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

	public static IRenderTrajectoryConfig GetRootAsIRenderTrajectoryConfig(ByteBuffer _bb)
	{
		return GetRootAsIRenderTrajectoryConfig(_bb, default);
	}

	public static IRenderTrajectoryConfig GetRootAsIRenderTrajectoryConfig(ByteBuffer _bb, IRenderTrajectoryConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRenderTrajectoryConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEffectArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IRenderTrajectoryConfig> CreateIRenderTrajectoryConfig(FlatBufferBuilder builder, float Time = 0f, StringOffset EffectOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEffect(builder, EffectOffset);
		AddTime(builder, Time);
		return EndIRenderTrajectoryConfig(builder);
	}

	public static void StartIRenderTrajectoryConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(0, time, 0.0);
	}

	public static void AddEffect(FlatBufferBuilder builder, StringOffset effectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectOffset.Value, 0);
	}

	public static Offset<IRenderTrajectoryConfig> EndIRenderTrajectoryConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRenderTrajectoryConfig>(builder.EndTable());
	}

	public IRenderTrajectoryConfigT UnPack()
	{
		IRenderTrajectoryConfigT renderTrajectoryConfigT = new IRenderTrajectoryConfigT();
		UnPackTo(renderTrajectoryConfigT);
		return renderTrajectoryConfigT;
	}

	public void UnPackTo(IRenderTrajectoryConfigT _o)
	{
		_o.Time = Time;
		_o.Effect = Effect;
	}

	public static Offset<IRenderTrajectoryConfig> Pack(FlatBufferBuilder builder, IRenderTrajectoryConfigT _o)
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
		StringOffset effectOffset = ((_o.Effect == null) ? default(StringOffset) : builder.CreateString(_o.Effect));
		return CreateIRenderTrajectoryConfig(builder, _o.Time, effectOffset);
	}
}
