using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ConnectorConnectEntityRequest)]
public sealed class ConnectorConnectEntityRequest : IMessage<ConnectorConnectEntityRequest>, IMessage, IEquatable<ConnectorConnectEntityRequest>, IDeepCloneable<ConnectorConnectEntityRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConnectEntityInfoFieldNumber = 11;

	private ConnectEntityInfo connectEntityInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectEntityInfo ConnectEntityInfo
	{
		get
		{
			return connectEntityInfo_;
		}
		set
		{
			connectEntityInfo_ = value;
		}
	}

	public static ConnectorConnectEntityRequest Create()
	{
		return new ConnectorConnectEntityRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectorConnectEntityRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectorConnectEntityRequest(ConnectorConnectEntityRequest other)
		: this()
	{
		connectEntityInfo_ = ((other.connectEntityInfo_ != null) ? other.connectEntityInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectorConnectEntityRequest Clone()
	{
		return new ConnectorConnectEntityRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConnectorConnectEntityRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConnectorConnectEntityRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ConnectEntityInfo, other.ConnectEntityInfo))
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
		if (connectEntityInfo_ != null)
		{
			num ^= ConnectEntityInfo.GetHashCode();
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
		if (connectEntityInfo_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)ConnectEntityInfo);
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
		if (connectEntityInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ConnectEntityInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConnectorConnectEntityRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.connectEntityInfo_ != null)
		{
			if (connectEntityInfo_ == null)
			{
				ConnectEntityInfo = new ConnectEntityInfo();
			}
			ConnectEntityInfo.MergeFrom(other.ConnectEntityInfo);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (connectEntityInfo_ == null)
			{
				ConnectEntityInfo = new ConnectEntityInfo();
			}
			input.ReadMessage((IMessage)(object)ConnectEntityInfo);
		}
	}
}
