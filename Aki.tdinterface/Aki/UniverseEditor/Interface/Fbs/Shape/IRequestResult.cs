using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IRequestResult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSuccess
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Reason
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

	public static IRequestResult GetRootAsIRequestResult(ByteBuffer _bb)
	{
		return GetRootAsIRequestResult(_bb, default);
	}

	public static IRequestResult GetRootAsIRequestResult(ByteBuffer _bb, IRequestResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRequestResult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetReasonBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetReasonArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IRequestResult> CreateIRequestResult(FlatBufferBuilder builder, bool IsSuccess = false, StringOffset ReasonOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddReason(builder, ReasonOffset);
		AddIsSuccess(builder, IsSuccess);
		return EndIRequestResult(builder);
	}

	public static void StartIRequestResult(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIsSuccess(FlatBufferBuilder builder, bool isSuccess)
	{
		builder.AddBool(0, isSuccess, false);
	}

	public static void AddReason(FlatBufferBuilder builder, StringOffset reasonOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, reasonOffset.Value, 0);
	}

	public static Offset<IRequestResult> EndIRequestResult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRequestResult>(builder.EndTable());
	}

	public IRequestResultT UnPack()
	{
		IRequestResultT requestResultT = new IRequestResultT();
		UnPackTo(requestResultT);
		return requestResultT;
	}

	public void UnPackTo(IRequestResultT _o)
	{
		_o.IsSuccess = IsSuccess;
		_o.Reason = Reason;
	}

	public static Offset<IRequestResult> Pack(FlatBufferBuilder builder, IRequestResultT _o)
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
		StringOffset reasonOffset = ((_o.Reason == null) ? default(StringOffset) : builder.CreateString(_o.Reason));
		return CreateIRequestResult(builder, _o.IsSuccess, reasonOffset);
	}
}
