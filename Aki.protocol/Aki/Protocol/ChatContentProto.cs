using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ChatContentProto : IMessage<ChatContentProto>, IMessage, IEquatable<ChatContentProto>, IDeepCloneable<ChatContentProto>, IBufferMessage
{
	private static readonly MessageParser<ChatContentProto> _parser = new MessageParser<ChatContentProto>((Func<ChatContentProto>)(() => new ChatContentProto()));

	private UnknownFieldSet _unknownFields;

	public const int SenderUIDFieldNumber = 1;

	private int senderUID_;

	public const int ChatContentTypeFieldNumber = 2;

	private ChatContentType chatContentType_;

	public const int ContentFieldNumber = 3;

	private string content_ = "";

	public const int OfflineMsgFieldNumber = 4;

	private bool offlineMsg_;

	public const int UTCTimeFieldNumber = 5;

	private long uTCTime_;

	public const int MsgIdFieldNumber = 6;

	private string msgId_ = "";

	public const int SenderPsnAccountIdFieldNumber = 7;

	private string senderPsnAccountId_ = "";

	public const int SenderXboxAccountIdFieldNumber = 8;

	private string senderXboxAccountId_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ChatContentProto> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SenderUID
	{
		get
		{
			return senderUID_;
		}
		set
		{
			senderUID_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatContentType ChatContentType
	{
		get
		{
			return chatContentType_;
		}
		set
		{
			chatContentType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Content
	{
		get
		{
			return content_;
		}
		set
		{
			content_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OfflineMsg
	{
		get
		{
			return offlineMsg_;
		}
		set
		{
			offlineMsg_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UTCTime
	{
		get
		{
			return uTCTime_;
		}
		set
		{
			uTCTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MsgId
	{
		get
		{
			return msgId_;
		}
		set
		{
			msgId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SenderPsnAccountId
	{
		get
		{
			return senderPsnAccountId_;
		}
		set
		{
			senderPsnAccountId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SenderXboxAccountId
	{
		get
		{
			return senderXboxAccountId_;
		}
		set
		{
			senderXboxAccountId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static ChatContentProto Create()
	{
		return new ChatContentProto();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatContentProto()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatContentProto(ChatContentProto other)
		: this()
	{
		senderUID_ = other.senderUID_;
		chatContentType_ = other.chatContentType_;
		content_ = other.content_;
		offlineMsg_ = other.offlineMsg_;
		uTCTime_ = other.uTCTime_;
		msgId_ = other.msgId_;
		senderPsnAccountId_ = other.senderPsnAccountId_;
		senderXboxAccountId_ = other.senderXboxAccountId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatContentProto Clone()
	{
		return new ChatContentProto(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChatContentProto);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChatContentProto other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SenderUID != other.SenderUID)
		{
			return false;
		}
		if (ChatContentType != other.ChatContentType)
		{
			return false;
		}
		if (Content != other.Content)
		{
			return false;
		}
		if (OfflineMsg != other.OfflineMsg)
		{
			return false;
		}
		if (UTCTime != other.UTCTime)
		{
			return false;
		}
		if (MsgId != other.MsgId)
		{
			return false;
		}
		if (SenderPsnAccountId != other.SenderPsnAccountId)
		{
			return false;
		}
		if (SenderXboxAccountId != other.SenderXboxAccountId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (SenderUID != 0)
		{
			num ^= SenderUID.GetHashCode();
		}
		if (ChatContentType != ChatContentType.Text)
		{
			num ^= ChatContentType.GetHashCode();
		}
		if (Content.Length != 0)
		{
			num ^= Content.GetHashCode();
		}
		if (OfflineMsg)
		{
			num ^= OfflineMsg.GetHashCode();
		}
		if (UTCTime != 0L)
		{
			num ^= UTCTime.GetHashCode();
		}
		if (MsgId.Length != 0)
		{
			num ^= MsgId.GetHashCode();
		}
		if (SenderPsnAccountId.Length != 0)
		{
			num ^= SenderPsnAccountId.GetHashCode();
		}
		if (SenderXboxAccountId.Length != 0)
		{
			num ^= SenderXboxAccountId.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (SenderUID != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SenderUID);
		}
		if (ChatContentType != ChatContentType.Text)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ChatContentType);
		}
		if (Content.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(Content);
		}
		if (OfflineMsg)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(OfflineMsg);
		}
		if (UTCTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(UTCTime);
		}
		if (MsgId.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(MsgId);
		}
		if (SenderPsnAccountId.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(SenderPsnAccountId);
		}
		if (SenderXboxAccountId.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(SenderXboxAccountId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (SenderUID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SenderUID);
		}
		if (ChatContentType != ChatContentType.Text)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChatContentType);
		}
		if (Content.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Content);
		}
		if (OfflineMsg)
		{
			num += 2;
		}
		if (UTCTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UTCTime);
		}
		if (MsgId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MsgId);
		}
		if (SenderPsnAccountId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SenderPsnAccountId);
		}
		if (SenderXboxAccountId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SenderXboxAccountId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChatContentProto other)
	{
		if (other != null)
		{
			if (other.SenderUID != 0)
			{
				SenderUID = other.SenderUID;
			}
			if (other.ChatContentType != ChatContentType.Text)
			{
				ChatContentType = other.ChatContentType;
			}
			if (other.Content.Length != 0)
			{
				Content = other.Content;
			}
			if (other.OfflineMsg)
			{
				OfflineMsg = other.OfflineMsg;
			}
			if (other.UTCTime != 0L)
			{
				UTCTime = other.UTCTime;
			}
			if (other.MsgId.Length != 0)
			{
				MsgId = other.MsgId;
			}
			if (other.SenderPsnAccountId.Length != 0)
			{
				SenderPsnAccountId = other.SenderPsnAccountId;
			}
			if (other.SenderXboxAccountId.Length != 0)
			{
				SenderXboxAccountId = other.SenderXboxAccountId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				SenderUID = input.ReadInt32();
				break;
			case 16u:
				ChatContentType = (ChatContentType)input.ReadEnum();
				break;
			case 26u:
				Content = input.ReadString();
				break;
			case 32u:
				OfflineMsg = input.ReadBool();
				break;
			case 40u:
				UTCTime = input.ReadInt64();
				break;
			case 50u:
				MsgId = input.ReadString();
				break;
			case 58u:
				SenderPsnAccountId = input.ReadString();
				break;
			case 66u:
				SenderXboxAccountId = input.ReadString();
				break;
			}
		}
	}
}
