using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRenderStateRadiusConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string State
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

	public float Radius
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

	public static IRenderStateRadiusConfig GetRootAsIRenderStateRadiusConfig(ByteBuffer _bb)
	{
		return GetRootAsIRenderStateRadiusConfig(_bb, default);
	}

	public static IRenderStateRadiusConfig GetRootAsIRenderStateRadiusConfig(ByteBuffer _bb, IRenderStateRadiusConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRenderStateRadiusConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IRenderStateRadiusConfig> CreateIRenderStateRadiusConfig(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset), float Radius = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRadius(builder, Radius);
		AddState(builder, StateOffset);
		return EndIRenderStateRadiusConfig(builder);
	}

	public static void StartIRenderStateRadiusConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(1, radius, 0.0);
	}

	public static Offset<IRenderStateRadiusConfig> EndIRenderStateRadiusConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRenderStateRadiusConfig>(builder.EndTable());
	}

	public IRenderStateRadiusConfigT UnPack()
	{
		IRenderStateRadiusConfigT renderStateRadiusConfigT = new IRenderStateRadiusConfigT();
		UnPackTo(renderStateRadiusConfigT);
		return renderStateRadiusConfigT;
	}

	public void UnPackTo(IRenderStateRadiusConfigT _o)
	{
		_o.State = State;
		_o.Radius = Radius;
	}

	public static Offset<IRenderStateRadiusConfig> Pack(FlatBufferBuilder builder, IRenderStateRadiusConfigT _o)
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
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateIRenderStateRadiusConfig(builder, stateOffset, _o.Radius);
	}
}
