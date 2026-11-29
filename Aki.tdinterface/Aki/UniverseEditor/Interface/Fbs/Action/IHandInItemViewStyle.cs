using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHandInItemViewStyle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDeliverItemProbeCollectibleViewStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDeliverItemProbeCollectibleViewStyle.HandInItemStyle;
			}
			return (EDeliverItemProbeCollectibleViewStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidDescText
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

	public static IHandInItemViewStyle GetRootAsIHandInItemViewStyle(ByteBuffer _bb)
	{
		return GetRootAsIHandInItemViewStyle(_bb, default);
	}

	public static IHandInItemViewStyle GetRootAsIHandInItemViewStyle(ByteBuffer _bb, IHandInItemViewStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHandInItemViewStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidDescTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidDescTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IHandInItemViewStyle> CreateIHandInItemViewStyle(FlatBufferBuilder builder, EDeliverItemProbeCollectibleViewStyle Type = EDeliverItemProbeCollectibleViewStyle.HandInItemStyle, StringOffset TidDescTextOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTidDescText(builder, TidDescTextOffset);
		AddType(builder, Type);
		return EndIHandInItemViewStyle(builder);
	}

	public static void StartIHandInItemViewStyle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDeliverItemProbeCollectibleViewStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTidDescText(FlatBufferBuilder builder, StringOffset tidDescTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidDescTextOffset.Value, 0);
	}

	public static Offset<IHandInItemViewStyle> EndIHandInItemViewStyle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHandInItemViewStyle>(builder.EndTable());
	}

	public IHandInItemViewStyleT UnPack()
	{
		IHandInItemViewStyleT handInItemViewStyleT = new IHandInItemViewStyleT();
		UnPackTo(handInItemViewStyleT);
		return handInItemViewStyleT;
	}

	public void UnPackTo(IHandInItemViewStyleT _o)
	{
		_o.Type = Type;
		_o.TidDescText = TidDescText;
	}

	public static Offset<IHandInItemViewStyle> Pack(FlatBufferBuilder builder, IHandInItemViewStyleT _o)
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
		StringOffset tidDescTextOffset = ((_o.TidDescText == null) ? default(StringOffset) : builder.CreateString(_o.TidDescText));
		return CreateIHandInItemViewStyle(builder, _o.Type, tidDescTextOffset);
	}
}
