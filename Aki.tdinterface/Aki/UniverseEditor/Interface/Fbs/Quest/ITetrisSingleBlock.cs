using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITetrisSingleBlock : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string StyleName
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

	public static ITetrisSingleBlock GetRootAsITetrisSingleBlock(ByteBuffer _bb)
	{
		return GetRootAsITetrisSingleBlock(_bb, default);
	}

	public static ITetrisSingleBlock GetRootAsITetrisSingleBlock(ByteBuffer _bb, ITetrisSingleBlock obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisSingleBlock __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStyleNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStyleNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ITetrisSingleBlock> CreateITetrisSingleBlock(FlatBufferBuilder builder, StringOffset StyleNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddStyleName(builder, StyleNameOffset);
		return EndITetrisSingleBlock(builder);
	}

	public static void StartITetrisSingleBlock(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddStyleName(FlatBufferBuilder builder, StringOffset styleNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, styleNameOffset.Value, 0);
	}

	public static Offset<ITetrisSingleBlock> EndITetrisSingleBlock(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisSingleBlock>(builder.EndTable());
	}

	public ITetrisSingleBlockT UnPack()
	{
		ITetrisSingleBlockT tetrisSingleBlockT = new ITetrisSingleBlockT();
		UnPackTo(tetrisSingleBlockT);
		return tetrisSingleBlockT;
	}

	public void UnPackTo(ITetrisSingleBlockT _o)
	{
		_o.StyleName = StyleName;
	}

	public static Offset<ITetrisSingleBlock> Pack(FlatBufferBuilder builder, ITetrisSingleBlockT _o)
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
		StringOffset styleNameOffset = ((_o.StyleName == null) ? default(StringOffset) : builder.CreateString(_o.StyleName));
		return CreateITetrisSingleBlock(builder, styleNameOffset);
	}
}
