using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct IPlotPosPlayFlow : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Guid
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

	public IVectorInfo? Pos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlotPosPlayFlow GetRootAsIPlotPosPlayFlow(ByteBuffer _bb)
	{
		return GetRootAsIPlotPosPlayFlow(_bb, default);
	}

	public static IPlotPosPlayFlow GetRootAsIPlotPosPlayFlow(ByteBuffer _bb, IPlotPosPlayFlow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotPosPlayFlow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGuidBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetGuidArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IPlotPosPlayFlow> CreateIPlotPosPlayFlow(FlatBufferBuilder builder, StringOffset GuidOffset = default(StringOffset), Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPos(builder, PosOffset);
		AddGuid(builder, GuidOffset);
		return EndIPlotPosPlayFlow(builder);
	}

	public static void StartIPlotPosPlayFlow(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddGuid(FlatBufferBuilder builder, StringOffset guidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, guidOffset.Value, 0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posOffset.Value, 0);
	}

	public static Offset<IPlotPosPlayFlow> EndIPlotPosPlayFlow(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlotPosPlayFlow>(builder.EndTable());
	}

	public IPlotPosPlayFlowT UnPack()
	{
		IPlotPosPlayFlowT plotPosPlayFlowT = new IPlotPosPlayFlowT();
		UnPackTo(plotPosPlayFlowT);
		return plotPosPlayFlowT;
	}

	public void UnPackTo(IPlotPosPlayFlowT _o)
	{
		_o.Guid = Guid;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
	}

	public static Offset<IPlotPosPlayFlow> Pack(FlatBufferBuilder builder, IPlotPosPlayFlowT _o)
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
		StringOffset guidOffset = ((_o.Guid == null) ? default(StringOffset) : builder.CreateString(_o.Guid));
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		return CreateIPlotPosPlayFlow(builder, guidOffset, posOffset);
	}
}
