using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupAiMonsterMemberActionTagAttach : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ActionTag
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

	public int AttachEntityId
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

	public static IGroupAiMonsterMemberActionTagAttach GetRootAsIGroupAiMonsterMemberActionTagAttach(ByteBuffer _bb)
	{
		return GetRootAsIGroupAiMonsterMemberActionTagAttach(_bb, default);
	}

	public static IGroupAiMonsterMemberActionTagAttach GetRootAsIGroupAiMonsterMemberActionTagAttach(ByteBuffer _bb, IGroupAiMonsterMemberActionTagAttach obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupAiMonsterMemberActionTagAttach __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActionTagBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetActionTagArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IGroupAiMonsterMemberActionTagAttach> CreateIGroupAiMonsterMemberActionTagAttach(FlatBufferBuilder builder, StringOffset ActionTagOffset = default(StringOffset), int AttachEntityId = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAttachEntityId(builder, AttachEntityId);
		AddActionTag(builder, ActionTagOffset);
		AddNullMask(builder, NullMask);
		return EndIGroupAiMonsterMemberActionTagAttach(builder);
	}

	public static void StartIGroupAiMonsterMemberActionTagAttach(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddActionTag(FlatBufferBuilder builder, StringOffset actionTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, actionTagOffset.Value, 0);
	}

	public static void AddAttachEntityId(FlatBufferBuilder builder, int attachEntityId)
	{
		builder.AddInt(1, attachEntityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IGroupAiMonsterMemberActionTagAttach> EndIGroupAiMonsterMemberActionTagAttach(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGroupAiMonsterMemberActionTagAttach>(builder.EndTable());
	}

	public IGroupAiMonsterMemberActionTagAttachT UnPack()
	{
		IGroupAiMonsterMemberActionTagAttachT groupAiMonsterMemberActionTagAttachT = new IGroupAiMonsterMemberActionTagAttachT();
		UnPackTo(groupAiMonsterMemberActionTagAttachT);
		return groupAiMonsterMemberActionTagAttachT;
	}

	public void UnPackTo(IGroupAiMonsterMemberActionTagAttachT _o)
	{
		_o.ActionTag = ActionTag;
		_o.AttachEntityId = AttachEntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<IGroupAiMonsterMemberActionTagAttach> Pack(FlatBufferBuilder builder, IGroupAiMonsterMemberActionTagAttachT _o)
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
		StringOffset actionTagOffset = ((_o.ActionTag == null) ? default(StringOffset) : builder.CreateString(_o.ActionTag));
		return CreateIGroupAiMonsterMemberActionTagAttach(builder, actionTagOffset, _o.AttachEntityId, _o.NullMask);
	}
}
