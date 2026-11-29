using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CheckPublicResourceVersionRequest)]
public sealed class CheckPublicResourceVersionRequest : IMessage<CheckPublicResourceVersionRequest>, IMessage, IEquatable<CheckPublicResourceVersionRequest>, IDeepCloneable<CheckPublicResourceVersionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PublicResourceVersionInfoFieldNumber = 12;

	private PublicResourceVersionInfo publicResourceVersionInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicResourceVersionInfo PublicResourceVersionInfo
	{
		get
		{
			return publicResourceVersionInfo_;
		}
		set
		{
			publicResourceVersionInfo_ = value;
		}
	}

	public static CheckPublicResourceVersionRequest Create()
	{
		return new CheckPublicResourceVersionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheckPublicResourceVersionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheckPublicResourceVersionRequest(CheckPublicResourceVersionRequest other)
		: this()
	{
		publicResourceVersionInfo_ = ((other.publicResourceVersionInfo_ != null) ? other.publicResourceVersionInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheckPublicResourceVersionRequest Clone()
	{
		return new CheckPublicResourceVersionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CheckPublicResourceVersionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CheckPublicResourceVersionRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PublicResourceVersionInfo, other.PublicResourceVersionInfo))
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
		if (publicResourceVersionInfo_ != null)
		{
			num ^= PublicResourceVersionInfo.GetHashCode();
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
		if (publicResourceVersionInfo_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)PublicResourceVersionInfo);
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
		if (publicResourceVersionInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PublicResourceVersionInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CheckPublicResourceVersionRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.publicResourceVersionInfo_ != null)
		{
			if (publicResourceVersionInfo_ == null)
			{
				PublicResourceVersionInfo = new PublicResourceVersionInfo();
			}
			PublicResourceVersionInfo.MergeFrom(other.PublicResourceVersionInfo);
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (publicResourceVersionInfo_ == null)
			{
				PublicResourceVersionInfo = new PublicResourceVersionInfo();
			}
			input.ReadMessage((IMessage)(object)PublicResourceVersionInfo);
		}
	}
}
