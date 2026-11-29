using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PbMailInfo : IMessage<PbMailInfo>, IMessage, IEquatable<PbMailInfo>, IDeepCloneable<PbMailInfo>, IBufferMessage
{
	private static readonly MessageParser<PbMailInfo> _parser = new MessageParser<PbMailInfo>((Func<PbMailInfo>)(() => new PbMailInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private string id_ = "";

	public const int ReceivedTimeFieldNumber = 2;

	private long receivedTime_;

	public const int ReadTimeFieldNumber = 3;

	private long readTime_;

	public const int StateFieldNumber = 4;

	private int state_;

	public const int LevelFieldNumber = 5;

	private MailLevel level_;

	public const int TitleFieldNumber = 6;

	private string title_ = "";

	public const int ContentFieldNumber = 7;

	private string content_ = "";

	public const int SenderFieldNumber = 8;

	private string sender_ = "";

	public const int ValidTimeFieldNumber = 9;

	private int validTime_;

	public const int ReadValidTimeFieldNumber = 10;

	private int readValidTime_;

	public const int AttachmentsFieldNumber = 11;

	private static readonly FieldCodec<PbMailAttachment> _repeated_attachments_codec = FieldCodec.ForMessage<PbMailAttachment>(90u, PbMailAttachment.Parser);

	private readonly RepeatedField<PbMailAttachment> attachments_ = new RepeatedField<PbMailAttachment>();

	public const int ConfigIdFieldNumber = 12;

	private int configId_;

	public const int ExpiryTimeFieldNumber = 13;

	private long expiryTime_;

	public const int IsIntervalMailFieldNumber = 14;

	private bool isIntervalMail_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PbMailInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ReceivedTime
	{
		get
		{
			return receivedTime_;
		}
		set
		{
			receivedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ReadTime
	{
		get
		{
			return readTime_;
		}
		set
		{
			readTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailLevel Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Title
	{
		get
		{
			return title_;
		}
		set
		{
			title_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public string Sender
	{
		get
		{
			return sender_;
		}
		set
		{
			sender_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ValidTime
	{
		get
		{
			return validTime_;
		}
		set
		{
			validTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReadValidTime
	{
		get
		{
			return readValidTime_;
		}
		set
		{
			readValidTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PbMailAttachment> Attachments => attachments_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ExpiryTime
	{
		get
		{
			return expiryTime_;
		}
		set
		{
			expiryTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsIntervalMail
	{
		get
		{
			return isIntervalMail_;
		}
		set
		{
			isIntervalMail_ = value;
		}
	}

	public static PbMailInfo Create()
	{
		return new PbMailInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbMailInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbMailInfo(PbMailInfo other)
		: this()
	{
		id_ = other.id_;
		receivedTime_ = other.receivedTime_;
		readTime_ = other.readTime_;
		state_ = other.state_;
		level_ = other.level_;
		title_ = other.title_;
		content_ = other.content_;
		sender_ = other.sender_;
		validTime_ = other.validTime_;
		readValidTime_ = other.readValidTime_;
		attachments_ = other.attachments_.Clone();
		configId_ = other.configId_;
		expiryTime_ = other.expiryTime_;
		isIntervalMail_ = other.isIntervalMail_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbMailInfo Clone()
	{
		return new PbMailInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PbMailInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PbMailInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (ReceivedTime != other.ReceivedTime)
		{
			return false;
		}
		if (ReadTime != other.ReadTime)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (Title != other.Title)
		{
			return false;
		}
		if (Content != other.Content)
		{
			return false;
		}
		if (Sender != other.Sender)
		{
			return false;
		}
		if (ValidTime != other.ValidTime)
		{
			return false;
		}
		if (ReadValidTime != other.ReadValidTime)
		{
			return false;
		}
		if (!attachments_.Equals(other.attachments_))
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (ExpiryTime != other.ExpiryTime)
		{
			return false;
		}
		if (IsIntervalMail != other.IsIntervalMail)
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
		if (Id.Length != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (ReceivedTime != 0L)
		{
			num ^= ReceivedTime.GetHashCode();
		}
		if (ReadTime != 0L)
		{
			num ^= ReadTime.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (Level != MailLevel.None)
		{
			num ^= Level.GetHashCode();
		}
		if (Title.Length != 0)
		{
			num ^= Title.GetHashCode();
		}
		if (Content.Length != 0)
		{
			num ^= Content.GetHashCode();
		}
		if (Sender.Length != 0)
		{
			num ^= Sender.GetHashCode();
		}
		if (ValidTime != 0)
		{
			num ^= ValidTime.GetHashCode();
		}
		if (ReadValidTime != 0)
		{
			num ^= ReadValidTime.GetHashCode();
		}
		num ^= ((object)attachments_).GetHashCode();
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (ExpiryTime != 0L)
		{
			num ^= ExpiryTime.GetHashCode();
		}
		if (IsIntervalMail)
		{
			num ^= IsIntervalMail.GetHashCode();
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
		if (Id.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(Id);
		}
		if (ReceivedTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(ReceivedTime);
		}
		if (ReadTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(ReadTime);
		}
		if (State != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(State);
		}
		if (Level != MailLevel.None)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)Level);
		}
		if (Title.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(Title);
		}
		if (Content.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(Content);
		}
		if (Sender.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(Sender);
		}
		if (ValidTime != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ValidTime);
		}
		if (ReadValidTime != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(ReadValidTime);
		}
		attachments_.WriteTo(ref output, _repeated_attachments_codec);
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ConfigId);
		}
		if (ExpiryTime != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(ExpiryTime);
		}
		if (IsIntervalMail)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsIntervalMail);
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
		if (Id.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Id);
		}
		if (ReceivedTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ReceivedTime);
		}
		if (ReadTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ReadTime);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (Level != MailLevel.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Level);
		}
		if (Title.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Title);
		}
		if (Content.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Content);
		}
		if (Sender.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Sender);
		}
		if (ValidTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ValidTime);
		}
		if (ReadValidTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReadValidTime);
		}
		num += attachments_.CalculateSize(_repeated_attachments_codec);
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (ExpiryTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpiryTime);
		}
		if (IsIntervalMail)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PbMailInfo other)
	{
		if (other != null)
		{
			if (other.Id.Length != 0)
			{
				Id = other.Id;
			}
			if (other.ReceivedTime != 0L)
			{
				ReceivedTime = other.ReceivedTime;
			}
			if (other.ReadTime != 0L)
			{
				ReadTime = other.ReadTime;
			}
			if (other.State != 0)
			{
				State = other.State;
			}
			if (other.Level != MailLevel.None)
			{
				Level = other.Level;
			}
			if (other.Title.Length != 0)
			{
				Title = other.Title;
			}
			if (other.Content.Length != 0)
			{
				Content = other.Content;
			}
			if (other.Sender.Length != 0)
			{
				Sender = other.Sender;
			}
			if (other.ValidTime != 0)
			{
				ValidTime = other.ValidTime;
			}
			if (other.ReadValidTime != 0)
			{
				ReadValidTime = other.ReadValidTime;
			}
			attachments_.Add((IEnumerable<PbMailAttachment>)other.attachments_);
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.ExpiryTime != 0L)
			{
				ExpiryTime = other.ExpiryTime;
			}
			if (other.IsIntervalMail)
			{
				IsIntervalMail = other.IsIntervalMail;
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
			case 10u:
				Id = input.ReadString();
				break;
			case 16u:
				ReceivedTime = input.ReadInt64();
				break;
			case 24u:
				ReadTime = input.ReadInt64();
				break;
			case 32u:
				State = input.ReadInt32();
				break;
			case 40u:
				Level = (MailLevel)input.ReadEnum();
				break;
			case 50u:
				Title = input.ReadString();
				break;
			case 58u:
				Content = input.ReadString();
				break;
			case 66u:
				Sender = input.ReadString();
				break;
			case 72u:
				ValidTime = input.ReadInt32();
				break;
			case 80u:
				ReadValidTime = input.ReadInt32();
				break;
			case 90u:
				attachments_.AddEntriesFrom(ref input, _repeated_attachments_codec);
				break;
			case 96u:
				ConfigId = input.ReadInt32();
				break;
			case 104u:
				ExpiryTime = input.ReadInt64();
				break;
			case 112u:
				IsIntervalMail = input.ReadBool();
				break;
			}
		}
	}
}
