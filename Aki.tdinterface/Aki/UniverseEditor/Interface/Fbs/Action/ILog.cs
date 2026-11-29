using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILog : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Level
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

	public string Content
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

	public static ILog GetRootAsILog(ByteBuffer _bb)
	{
		return GetRootAsILog(_bb, default);
	}

	public static ILog GetRootAsILog(ByteBuffer _bb, ILog obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILog __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLevelBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetLevelArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetContentBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetContentArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ILog> CreateILog(FlatBufferBuilder builder, StringOffset LevelOffset = default(StringOffset), StringOffset ContentOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddContent(builder, ContentOffset);
		AddLevel(builder, LevelOffset);
		return EndILog(builder);
	}

	public static void StartILog(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLevel(FlatBufferBuilder builder, StringOffset levelOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, levelOffset.Value, 0);
	}

	public static void AddContent(FlatBufferBuilder builder, StringOffset contentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, contentOffset.Value, 0);
	}

	public static Offset<ILog> EndILog(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILog>(builder.EndTable());
	}

	public ILogT UnPack()
	{
		ILogT logT = new ILogT();
		UnPackTo(logT);
		return logT;
	}

	public void UnPackTo(ILogT _o)
	{
		_o.Level = Level;
		_o.Content = Content;
	}

	public static Offset<ILog> Pack(FlatBufferBuilder builder, ILogT _o)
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
		StringOffset levelOffset = ((_o.Level == null) ? default(StringOffset) : builder.CreateString(_o.Level));
		StringOffset contentOffset = ((_o.Content == null) ? default(StringOffset) : builder.CreateString(_o.Content));
		return CreateILog(builder, levelOffset, contentOffset);
	}
}
