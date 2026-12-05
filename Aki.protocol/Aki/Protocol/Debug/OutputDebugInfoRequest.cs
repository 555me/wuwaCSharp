using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Debug;

[NetMessage(EMessageId.OutputDebugInfoRequest)]
public sealed class OutputDebugInfoRequest : IMessage<OutputDebugInfoRequest>, IMessage, IEquatable<OutputDebugInfoRequest>, IDeepCloneable<OutputDebugInfoRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ClientInfoFieldNumber = 13;

	private string clientInfo_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ClientInfo
	{
		get
		{
			return clientInfo_;
		}
		set
		{
			clientInfo_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static OutputDebugInfoRequest Create()
	{
		return new OutputDebugInfoRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OutputDebugInfoRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OutputDebugInfoRequest(OutputDebugInfoRequest other)
		: this()
	{
		clientInfo_ = other.clientInfo_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OutputDebugInfoRequest Clone()
	{
		return new OutputDebugInfoRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OutputDebugInfoRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OutputDebugInfoRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ClientInfo != other.ClientInfo)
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
		if (ClientInfo.Length != 0)
		{
			num ^= ClientInfo.GetHashCode();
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
		if (ClientInfo.Length != 0)
		{
			output.WriteRawTag((byte)106);
			output.WriteString(ClientInfo);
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
		if (ClientInfo.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClientInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OutputDebugInfoRequest other)
	{
		if (other != null)
		{
			if (other.ClientInfo.Length != 0)
			{
				ClientInfo = other.ClientInfo;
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				ClientInfo = input.ReadString();
			}
		}
	}
}
