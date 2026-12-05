using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemPhoneMessageAttachment : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhoneMessageType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhoneMessageType.Voice;
			}
			return (EPhoneMessageType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AttachmentId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkItemPhoneMessageAttachment GetRootAsITalkItemPhoneMessageAttachment(ByteBuffer _bb)
	{
		return GetRootAsITalkItemPhoneMessageAttachment(_bb, default);
	}

	public static ITalkItemPhoneMessageAttachment GetRootAsITalkItemPhoneMessageAttachment(ByteBuffer _bb, ITalkItemPhoneMessageAttachment obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemPhoneMessageAttachment __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkItemPhoneMessageAttachment> CreateITalkItemPhoneMessageAttachment(FlatBufferBuilder builder, EPhoneMessageType Type = EPhoneMessageType.Voice, int AttachmentId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAttachmentId(builder, AttachmentId);
		AddType(builder, Type);
		return EndITalkItemPhoneMessageAttachment(builder);
	}

	public static void StartITalkItemPhoneMessageAttachment(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPhoneMessageType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAttachmentId(FlatBufferBuilder builder, int attachmentId)
	{
		builder.AddInt(1, attachmentId, 0);
	}

	public static Offset<ITalkItemPhoneMessageAttachment> EndITalkItemPhoneMessageAttachment(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkItemPhoneMessageAttachment>(builder.EndTable());
	}

	public ITalkItemPhoneMessageAttachmentT UnPack()
	{
		ITalkItemPhoneMessageAttachmentT talkItemPhoneMessageAttachmentT = new ITalkItemPhoneMessageAttachmentT();
		UnPackTo(talkItemPhoneMessageAttachmentT);
		return talkItemPhoneMessageAttachmentT;
	}

	public void UnPackTo(ITalkItemPhoneMessageAttachmentT _o)
	{
		_o.Type = Type;
		_o.AttachmentId = AttachmentId;
	}

	public static Offset<ITalkItemPhoneMessageAttachment> Pack(FlatBufferBuilder builder, ITalkItemPhoneMessageAttachmentT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkItemPhoneMessageAttachment(builder, _o.Type, _o.AttachmentId);
	}
}
