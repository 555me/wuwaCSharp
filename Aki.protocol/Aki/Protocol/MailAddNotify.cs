using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MailAddNotify)]
public sealed class MailAddNotify : IMessage<MailAddNotify>, IMessage, IEquatable<MailAddNotify>, IDeepCloneable<MailAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NewMailFieldNumber = 3;

	private PbMailInfo newMail_;

	public const int ReasonFieldNumber = 7;

	private MailAddReason reason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbMailInfo NewMail
	{
		get
		{
			return newMail_;
		}
		set
		{
			newMail_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailAddReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	public static MailAddNotify Create()
	{
		return new MailAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailAddNotify(MailAddNotify other)
		: this()
	{
		newMail_ = ((other.newMail_ != null) ? other.newMail_.Clone() : null);
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailAddNotify Clone()
	{
		return new MailAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MailAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MailAddNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(NewMail, other.NewMail))
		{
			return false;
		}
		if (Reason != other.Reason)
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
		if (newMail_ != null)
		{
			num ^= NewMail.GetHashCode();
		}
		if (Reason != MailAddReason.Gm)
		{
			num ^= Reason.GetHashCode();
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
		if (newMail_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)NewMail);
		}
		if (Reason != MailAddReason.Gm)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)Reason);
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
		if (newMail_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewMail);
		}
		if (Reason != MailAddReason.Gm)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MailAddNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.newMail_ != null)
		{
			if (newMail_ == null)
			{
				NewMail = new PbMailInfo();
			}
			NewMail.MergeFrom(other.NewMail);
		}
		if (other.Reason != MailAddReason.Gm)
		{
			Reason = other.Reason;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 26u:
				if (newMail_ == null)
				{
					NewMail = new PbMailInfo();
				}
				input.ReadMessage((IMessage)(object)NewMail);
				break;
			case 56u:
				Reason = (MailAddReason)input.ReadEnum();
				break;
			}
		}
	}
}
