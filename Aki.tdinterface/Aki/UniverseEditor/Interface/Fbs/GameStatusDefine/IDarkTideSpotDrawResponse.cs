using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IDarkTideSpotDrawResponse : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Code
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Message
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

	public IDarkTideSpotDrawResult? Result
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDarkTideSpotDrawResult).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideSpotDrawResponse GetRootAsIDarkTideSpotDrawResponse(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideSpotDrawResponse(_bb, default);
	}

	public static IDarkTideSpotDrawResponse GetRootAsIDarkTideSpotDrawResponse(ByteBuffer _bb, IDarkTideSpotDrawResponse obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideSpotDrawResponse __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMessageBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMessageArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IDarkTideSpotDrawResponse> CreateIDarkTideSpotDrawResponse(FlatBufferBuilder builder, int Code = 0, StringOffset MessageOffset = default(StringOffset), Offset<IDarkTideSpotDrawResult> ResultOffset = default(Offset<IDarkTideSpotDrawResult>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddResult(builder, ResultOffset);
		AddMessage(builder, MessageOffset);
		AddCode(builder, Code);
		return EndIDarkTideSpotDrawResponse(builder);
	}

	public static void StartIDarkTideSpotDrawResponse(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCode(FlatBufferBuilder builder, int code)
	{
		builder.AddInt(0, code, 0);
	}

	public static void AddMessage(FlatBufferBuilder builder, StringOffset messageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, messageOffset.Value, 0);
	}

	public static void AddResult(FlatBufferBuilder builder, Offset<IDarkTideSpotDrawResult> resultOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, resultOffset.Value, 0);
	}

	public static Offset<IDarkTideSpotDrawResponse> EndIDarkTideSpotDrawResponse(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideSpotDrawResponse>(builder.EndTable());
	}

	public IDarkTideSpotDrawResponseT UnPack()
	{
		IDarkTideSpotDrawResponseT darkTideSpotDrawResponseT = new IDarkTideSpotDrawResponseT();
		UnPackTo(darkTideSpotDrawResponseT);
		return darkTideSpotDrawResponseT;
	}

	public void UnPackTo(IDarkTideSpotDrawResponseT _o)
	{
		_o.Code = Code;
		_o.Message = Message;
		_o.Result = (Result.HasValue ? Result.Value.UnPack() : null);
	}

	public static Offset<IDarkTideSpotDrawResponse> Pack(FlatBufferBuilder builder, IDarkTideSpotDrawResponseT _o)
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
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset messageOffset = ((_o.Message == null) ? default(StringOffset) : builder.CreateString(_o.Message));
		Offset<IDarkTideSpotDrawResult> resultOffset = ((_o.Result == null) ? default(Offset<IDarkTideSpotDrawResult>) : IDarkTideSpotDrawResult.Pack(builder, _o.Result));
		return CreateIDarkTideSpotDrawResponse(builder, _o.Code, messageOffset, resultOffset);
	}
}
