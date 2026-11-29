using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeInteractOptionText : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidContent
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

	public static IChangeInteractOptionText GetRootAsIChangeInteractOptionText(ByteBuffer _bb)
	{
		return GetRootAsIChangeInteractOptionText(_bb, default);
	}

	public static IChangeInteractOptionText GetRootAsIChangeInteractOptionText(ByteBuffer _bb, IChangeInteractOptionText obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeInteractOptionText __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidContentBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidContentArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IChangeInteractOptionText> CreateIChangeInteractOptionText(FlatBufferBuilder builder, StringOffset TidContentOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTidContent(builder, TidContentOffset);
		return EndIChangeInteractOptionText(builder);
	}

	public static void StartIChangeInteractOptionText(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTidContent(FlatBufferBuilder builder, StringOffset tidContentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidContentOffset.Value, 0);
	}

	public static Offset<IChangeInteractOptionText> EndIChangeInteractOptionText(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeInteractOptionText>(builder.EndTable());
	}

	public IChangeInteractOptionTextT UnPack()
	{
		IChangeInteractOptionTextT changeInteractOptionTextT = new IChangeInteractOptionTextT();
		UnPackTo(changeInteractOptionTextT);
		return changeInteractOptionTextT;
	}

	public void UnPackTo(IChangeInteractOptionTextT _o)
	{
		_o.TidContent = TidContent;
	}

	public static Offset<IChangeInteractOptionText> Pack(FlatBufferBuilder builder, IChangeInteractOptionTextT _o)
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
		StringOffset tidContentOffset = ((_o.TidContent == null) ? default(StringOffset) : builder.CreateString(_o.TidContent));
		return CreateIChangeInteractOptionText(builder, tidContentOffset);
	}
}
