using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowMessage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Content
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

	public static IShowMessage GetRootAsIShowMessage(ByteBuffer _bb)
	{
		return GetRootAsIShowMessage(_bb, default);
	}

	public static IShowMessage GetRootAsIShowMessage(ByteBuffer _bb, IShowMessage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowMessage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetContentBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetContentArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IShowMessage> CreateIShowMessage(FlatBufferBuilder builder, StringOffset ContentOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddContent(builder, ContentOffset);
		return EndIShowMessage(builder);
	}

	public static void StartIShowMessage(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddContent(FlatBufferBuilder builder, StringOffset contentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, contentOffset.Value, 0);
	}

	public static Offset<IShowMessage> EndIShowMessage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowMessage>(builder.EndTable());
	}

	public IShowMessageT UnPack()
	{
		IShowMessageT showMessageT = new IShowMessageT();
		UnPackTo(showMessageT);
		return showMessageT;
	}

	public void UnPackTo(IShowMessageT _o)
	{
		_o.Content = Content;
	}

	public static Offset<IShowMessage> Pack(FlatBufferBuilder builder, IShowMessageT _o)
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
		StringOffset contentOffset = ((_o.Content == null) ? default(StringOffset) : builder.CreateString(_o.Content));
		return CreateIShowMessage(builder, contentOffset);
	}
}
