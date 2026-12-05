using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemDisableAutoSelectOptionGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TextKey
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

	public int IconId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkItemDisableAutoSelectOptionGroup GetRootAsITalkItemDisableAutoSelectOptionGroup(ByteBuffer _bb)
	{
		return GetRootAsITalkItemDisableAutoSelectOptionGroup(_bb, default);
	}

	public static ITalkItemDisableAutoSelectOptionGroup GetRootAsITalkItemDisableAutoSelectOptionGroup(ByteBuffer _bb, ITalkItemDisableAutoSelectOptionGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemDisableAutoSelectOptionGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTextKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTextKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ITalkItemDisableAutoSelectOptionGroup> CreateITalkItemDisableAutoSelectOptionGroup(FlatBufferBuilder builder, StringOffset TextKeyOffset = default(StringOffset), int IconId = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddIconId(builder, IconId);
		AddTextKey(builder, TextKeyOffset);
		AddNullMask(builder, NullMask);
		return EndITalkItemDisableAutoSelectOptionGroup(builder);
	}

	public static void StartITalkItemDisableAutoSelectOptionGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTextKey(FlatBufferBuilder builder, StringOffset textKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, textKeyOffset.Value, 0);
	}

	public static void AddIconId(FlatBufferBuilder builder, int iconId)
	{
		builder.AddInt(1, iconId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ITalkItemDisableAutoSelectOptionGroup> EndITalkItemDisableAutoSelectOptionGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkItemDisableAutoSelectOptionGroup>(builder.EndTable());
	}

	public ITalkItemDisableAutoSelectOptionGroupT UnPack()
	{
		ITalkItemDisableAutoSelectOptionGroupT talkItemDisableAutoSelectOptionGroupT = new ITalkItemDisableAutoSelectOptionGroupT();
		UnPackTo(talkItemDisableAutoSelectOptionGroupT);
		return talkItemDisableAutoSelectOptionGroupT;
	}

	public void UnPackTo(ITalkItemDisableAutoSelectOptionGroupT _o)
	{
		_o.TextKey = TextKey;
		_o.IconId = IconId;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkItemDisableAutoSelectOptionGroup> Pack(FlatBufferBuilder builder, ITalkItemDisableAutoSelectOptionGroupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset textKeyOffset = ((_o.TextKey == null) ? default(StringOffset) : builder.CreateString(_o.TextKey));
		return CreateITalkItemDisableAutoSelectOptionGroup(builder, textKeyOffset, _o.IconId, _o.NullMask);
	}
}
