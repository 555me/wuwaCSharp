using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowHidedGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string GroupKey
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

	public bool DelayShow
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowHidedGroup GetRootAsIShowHidedGroup(ByteBuffer _bb)
	{
		return GetRootAsIShowHidedGroup(_bb, default);
	}

	public static IShowHidedGroup GetRootAsIShowHidedGroup(ByteBuffer _bb, IShowHidedGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowHidedGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGroupKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetGroupKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IShowHidedGroup> CreateIShowHidedGroup(FlatBufferBuilder builder, StringOffset GroupKeyOffset = default(StringOffset), bool DelayShow = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGroupKey(builder, GroupKeyOffset);
		AddDelayShow(builder, DelayShow);
		return EndIShowHidedGroup(builder);
	}

	public static void StartIShowHidedGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddGroupKey(FlatBufferBuilder builder, StringOffset groupKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, groupKeyOffset.Value, 0);
	}

	public static void AddDelayShow(FlatBufferBuilder builder, bool delayShow)
	{
		builder.AddBool(1, delayShow, false);
	}

	public static Offset<IShowHidedGroup> EndIShowHidedGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowHidedGroup>(builder.EndTable());
	}

	public IShowHidedGroupT UnPack()
	{
		IShowHidedGroupT showHidedGroupT = new IShowHidedGroupT();
		UnPackTo(showHidedGroupT);
		return showHidedGroupT;
	}

	public void UnPackTo(IShowHidedGroupT _o)
	{
		_o.GroupKey = GroupKey;
		_o.DelayShow = DelayShow;
	}

	public static Offset<IShowHidedGroup> Pack(FlatBufferBuilder builder, IShowHidedGroupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset groupKeyOffset = ((_o.GroupKey == null) ? default(StringOffset) : builder.CreateString(_o.GroupKey));
		return CreateIShowHidedGroup(builder, groupKeyOffset, _o.DelayShow);
	}
}
