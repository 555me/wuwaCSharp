using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MailBindInfoResponse)]
public sealed class MailBindInfoResponse : IMessage<MailBindInfoResponse>, IMessage, IEquatable<MailBindInfoResponse>, IDeepCloneable<MailBindInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MailBindInfoFieldNumber = 14;

	private MailBindInfo mailBindInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailBindInfo MailBindInfo
	{
		get
		{
			return mailBindInfo_;
		}
		set
		{
			mailBindInfo_ = value;
		}
	}

	public static MailBindInfoResponse Create()
	{
		return new MailBindInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailBindInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailBindInfoResponse(MailBindInfoResponse other)
		: this()
	{
		mailBindInfo_ = ((other.mailBindInfo_ != null) ? other.mailBindInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailBindInfoResponse Clone()
	{
		return new MailBindInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MailBindInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MailBindInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MailBindInfo, other.MailBindInfo))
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
		if (mailBindInfo_ != null)
		{
			num ^= MailBindInfo.GetHashCode();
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
		if (mailBindInfo_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)MailBindInfo);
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
		if (mailBindInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MailBindInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MailBindInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.mailBindInfo_ != null)
		{
			if (mailBindInfo_ == null)
			{
				MailBindInfo = new MailBindInfo();
			}
			MailBindInfo.MergeFrom(other.MailBindInfo);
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
			if (num != 114)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (mailBindInfo_ == null)
			{
				MailBindInfo = new MailBindInfo();
			}
			input.ReadMessage((IMessage)(object)MailBindInfo);
		}
	}
}
