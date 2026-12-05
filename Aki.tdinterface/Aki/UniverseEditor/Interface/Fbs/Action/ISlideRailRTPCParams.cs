using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISlideRailRTPCParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string RTPCName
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

	public static ISlideRailRTPCParams GetRootAsISlideRailRTPCParams(ByteBuffer _bb)
	{
		return GetRootAsISlideRailRTPCParams(_bb, default);
	}

	public static ISlideRailRTPCParams GetRootAsISlideRailRTPCParams(ByteBuffer _bb, ISlideRailRTPCParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlideRailRTPCParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRTPCNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetRTPCNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ISlideRailRTPCParams> CreateISlideRailRTPCParams(FlatBufferBuilder builder, StringOffset RTPCNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddRTPCName(builder, RTPCNameOffset);
		return EndISlideRailRTPCParams(builder);
	}

	public static void StartISlideRailRTPCParams(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddRTPCName(FlatBufferBuilder builder, StringOffset rTPCNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, rTPCNameOffset.Value, 0);
	}

	public static Offset<ISlideRailRTPCParams> EndISlideRailRTPCParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlideRailRTPCParams>(builder.EndTable());
	}

	public ISlideRailRTPCParamsT UnPack()
	{
		ISlideRailRTPCParamsT slideRailRTPCParamsT = new ISlideRailRTPCParamsT();
		UnPackTo(slideRailRTPCParamsT);
		return slideRailRTPCParamsT;
	}

	public void UnPackTo(ISlideRailRTPCParamsT _o)
	{
		_o.RTPCName = RTPCName;
	}

	public static Offset<ISlideRailRTPCParams> Pack(FlatBufferBuilder builder, ISlideRailRTPCParamsT _o)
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
		StringOffset rTPCNameOffset = ((_o.RTPCName == null) ? default(StringOffset) : builder.CreateString(_o.RTPCName));
		return CreateISlideRailRTPCParams(builder, rTPCNameOffset);
	}
}
