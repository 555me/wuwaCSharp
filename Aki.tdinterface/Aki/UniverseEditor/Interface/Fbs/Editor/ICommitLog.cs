using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ICommitLog : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Date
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

	public string Log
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

	public static ICommitLog GetRootAsICommitLog(ByteBuffer _bb)
	{
		return GetRootAsICommitLog(_bb, default);
	}

	public static ICommitLog GetRootAsICommitLog(ByteBuffer _bb, ICommitLog obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommitLog __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetDateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetLogBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetLogArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICommitLog> CreateICommitLog(FlatBufferBuilder builder, StringOffset DateOffset = default(StringOffset), StringOffset LogOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLog(builder, LogOffset);
		AddDate(builder, DateOffset);
		return EndICommitLog(builder);
	}

	public static void StartICommitLog(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDate(FlatBufferBuilder builder, StringOffset dateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, dateOffset.Value, 0);
	}

	public static void AddLog(FlatBufferBuilder builder, StringOffset logOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, logOffset.Value, 0);
	}

	public static Offset<ICommitLog> EndICommitLog(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommitLog>(builder.EndTable());
	}

	public ICommitLogT UnPack()
	{
		ICommitLogT commitLogT = new ICommitLogT();
		UnPackTo(commitLogT);
		return commitLogT;
	}

	public void UnPackTo(ICommitLogT _o)
	{
		_o.Date = Date;
		_o.Log = Log;
	}

	public static Offset<ICommitLog> Pack(FlatBufferBuilder builder, ICommitLogT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset dateOffset = ((_o.Date == null) ? default(StringOffset) : builder.CreateString(_o.Date));
		StringOffset logOffset = ((_o.Log == null) ? default(StringOffset) : builder.CreateString(_o.Log));
		return CreateICommitLog(builder, dateOffset, logOffset);
	}
}
