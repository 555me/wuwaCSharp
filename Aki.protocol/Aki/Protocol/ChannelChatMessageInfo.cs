using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ChannelChatMessageInfo : IMessage<ChannelChatMessageInfo>, IMessage, IEquatable<ChannelChatMessageInfo>, IDeepCloneable<ChannelChatMessageInfo>, IBufferMessage
{
	private static readonly MessageParser<ChannelChatMessageInfo> _parser = new MessageParser<ChannelChatMessageInfo>((Func<ChannelChatMessageInfo>)(() => new ChannelChatMessageInfo()));

	private UnknownFieldSet _unknownFields;

	public const int SenderIdFieldNumber = 1;

	private int senderId_;

	public const int SenderIconFieldNumber = 2;

	private int senderIcon_;

	public const int SenderNameFieldNumber = 3;

	private string senderName_ = "";

	public const int ChatContentTypeFieldNumber = 4;

	private ChatContentType chatContentType_;

	public const int ContentFieldNumber = 5;

	private string content_ = "";

	public const int NoticeTypeFieldNumber = 6;

	private ChatChannelNoticeType noticeType_;

	public const int SendTimeFieldNumber = 7;

	private long sendTime_;

	public const int SenderPsnOnlineIdFieldNumber = 8;

	private string senderPsnOnlineId_ = "";

	public const int SenderPsnAccountIdFieldNumber = 9;

	private string senderPsnAccountId_ = "";

	public const int TitleIdFieldNumber = 10;

	private int titleId_;

	public const int TitleExtraParamFieldNumber = 11;

	private int titleExtraParam_;

	public const int SenderXboxOnlineIdFieldNumber = 12;

	private string senderXboxOnlineId_ = "";

	public const int SenderXboxAccountIdFieldNumber = 13;

	private string senderXboxAccountId_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ChannelChatMessageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SenderId
	{
		get
		{
			return senderId_;
		}
		set
		{
			senderId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SenderIcon
	{
		get
		{
			return senderIcon_;
		}
		set
		{
			senderIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SenderName
	{
		get
		{
			return senderName_;
		}
		set
		{
			senderName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public ChatChannelNoticeType NoticeType
	{
		get
		{
			return noticeType_;
		}
		set
		{
			noticeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SendTime
	{
		get
		{
			return sendTime_;
		}
		set
		{
			sendTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SenderPsnOnlineId
	{
		get
		{
			return senderPsnOnlineId_;
		}
		set
		{
			senderPsnOnlineId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public int TitleId
	{
		get
		{
			return titleId_;
		}
		set
		{
			titleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TitleExtraParam
	{
		get
		{
			return titleExtraParam_;
		}
		set
		{
			titleExtraParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SenderXboxOnlineId
	{
		get
		{
			return senderXboxOnlineId_;
		}
		set
		{
			senderXboxOnlineId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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

	public static ChannelChatMessageInfo Create()
	{
		return new ChannelChatMessageInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatMessageInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatMessageInfo(ChannelChatMessageInfo other)
		: this()
	{
		senderId_ = other.senderId_;
		senderIcon_ = other.senderIcon_;
		senderName_ = other.senderName_;
		chatContentType_ = other.chatContentType_;
		content_ = other.content_;
		noticeType_ = other.noticeType_;
		sendTime_ = other.sendTime_;
		senderPsnOnlineId_ = other.senderPsnOnlineId_;
		senderPsnAccountId_ = other.senderPsnAccountId_;
		titleId_ = other.titleId_;
		titleExtraParam_ = other.titleExtraParam_;
		senderXboxOnlineId_ = other.senderXboxOnlineId_;
		senderXboxAccountId_ = other.senderXboxAccountId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatMessageInfo Clone()
	{
		return new ChannelChatMessageInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChannelChatMessageInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChannelChatMessageInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SenderId != other.SenderId)
		{
			return false;
		}
		if (SenderIcon != other.SenderIcon)
		{
			return false;
		}
		if (SenderName != other.SenderName)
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
		if (NoticeType != other.NoticeType)
		{
			return false;
		}
		if (SendTime != other.SendTime)
		{
			return false;
		}
		if (SenderPsnOnlineId != other.SenderPsnOnlineId)
		{
			return false;
		}
		if (SenderPsnAccountId != other.SenderPsnAccountId)
		{
			return false;
		}
		if (TitleId != other.TitleId)
		{
			return false;
		}
		if (TitleExtraParam != other.TitleExtraParam)
		{
			return false;
		}
		if (SenderXboxOnlineId != other.SenderXboxOnlineId)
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
		if (SenderId != 0)
		{
			num ^= SenderId.GetHashCode();
		}
		if (SenderIcon != 0)
		{
			num ^= SenderIcon.GetHashCode();
		}
		if (SenderName.Length != 0)
		{
			num ^= SenderName.GetHashCode();
		}
		if (ChatContentType != ChatContentType.Text)
		{
			num ^= ChatContentType.GetHashCode();
		}
		if (Content.Length != 0)
		{
			num ^= Content.GetHashCode();
		}
		if (NoticeType != ChatChannelNoticeType.None)
		{
			num ^= NoticeType.GetHashCode();
		}
		if (SendTime != 0L)
		{
			num ^= SendTime.GetHashCode();
		}
		if (SenderPsnOnlineId.Length != 0)
		{
			num ^= SenderPsnOnlineId.GetHashCode();
		}
		if (SenderPsnAccountId.Length != 0)
		{
			num ^= SenderPsnAccountId.GetHashCode();
		}
		if (TitleId != 0)
		{
			num ^= TitleId.GetHashCode();
		}
		if (TitleExtraParam != 0)
		{
			num ^= TitleExtraParam.GetHashCode();
		}
		if (SenderXboxOnlineId.Length != 0)
		{
			num ^= SenderXboxOnlineId.GetHashCode();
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
		if (SenderId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SenderId);
		}
		if (SenderIcon != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SenderIcon);
		}
		if (SenderName.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(SenderName);
		}
		if (ChatContentType != ChatContentType.Text)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ChatContentType);
		}
		if (Content.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(Content);
		}
		if (NoticeType != ChatChannelNoticeType.None)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)NoticeType);
		}
		if (SendTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(SendTime);
		}
		if (SenderPsnOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(SenderPsnOnlineId);
		}
		if (SenderPsnAccountId.Length != 0)
		{
			output.WriteRawTag((byte)74);
			output.WriteString(SenderPsnAccountId);
		}
		if (TitleId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(TitleId);
		}
		if (TitleExtraParam != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(TitleExtraParam);
		}
		if (SenderXboxOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteString(SenderXboxOnlineId);
		}
		if (SenderXboxAccountId.Length != 0)
		{
			output.WriteRawTag((byte)106);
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
		if (SenderId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SenderId);
		}
		if (SenderIcon != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SenderIcon);
		}
		if (SenderName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SenderName);
		}
		if (ChatContentType != ChatContentType.Text)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChatContentType);
		}
		if (Content.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Content);
		}
		if (NoticeType != ChatChannelNoticeType.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NoticeType);
		}
		if (SendTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SendTime);
		}
		if (SenderPsnOnlineId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SenderPsnOnlineId);
		}
		if (SenderPsnAccountId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SenderPsnAccountId);
		}
		if (TitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TitleId);
		}
		if (TitleExtraParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TitleExtraParam);
		}
		if (SenderXboxOnlineId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SenderXboxOnlineId);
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
	public void MergeFrom(ChannelChatMessageInfo other)
	{
		if (other != null)
		{
			if (other.SenderId != 0)
			{
				SenderId = other.SenderId;
			}
			if (other.SenderIcon != 0)
			{
				SenderIcon = other.SenderIcon;
			}
			if (other.SenderName.Length != 0)
			{
				SenderName = other.SenderName;
			}
			if (other.ChatContentType != ChatContentType.Text)
			{
				ChatContentType = other.ChatContentType;
			}
			if (other.Content.Length != 0)
			{
				Content = other.Content;
			}
			if (other.NoticeType != ChatChannelNoticeType.None)
			{
				NoticeType = other.NoticeType;
			}
			if (other.SendTime != 0L)
			{
				SendTime = other.SendTime;
			}
			if (other.SenderPsnOnlineId.Length != 0)
			{
				SenderPsnOnlineId = other.SenderPsnOnlineId;
			}
			if (other.SenderPsnAccountId.Length != 0)
			{
				SenderPsnAccountId = other.SenderPsnAccountId;
			}
			if (other.TitleId != 0)
			{
				TitleId = other.TitleId;
			}
			if (other.TitleExtraParam != 0)
			{
				TitleExtraParam = other.TitleExtraParam;
			}
			if (other.SenderXboxOnlineId.Length != 0)
			{
				SenderXboxOnlineId = other.SenderXboxOnlineId;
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
				SenderId = input.ReadInt32();
				break;
			case 16u:
				SenderIcon = input.ReadInt32();
				break;
			case 26u:
				SenderName = input.ReadString();
				break;
			case 32u:
				ChatContentType = (ChatContentType)input.ReadEnum();
				break;
			case 42u:
				Content = input.ReadString();
				break;
			case 48u:
				NoticeType = (ChatChannelNoticeType)input.ReadEnum();
				break;
			case 56u:
				SendTime = input.ReadInt64();
				break;
			case 66u:
				SenderPsnOnlineId = input.ReadString();
				break;
			case 74u:
				SenderPsnAccountId = input.ReadString();
				break;
			case 80u:
				TitleId = input.ReadInt32();
				break;
			case 88u:
				TitleExtraParam = input.ReadInt32();
				break;
			case 98u:
				SenderXboxOnlineId = input.ReadString();
				break;
			case 106u:
				SenderXboxAccountId = input.ReadString();
				break;
			}
		}
	}
}
