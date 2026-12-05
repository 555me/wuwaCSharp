using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ConnectorConnectEntityNotify)]
public sealed class ConnectorConnectEntityNotify : IMessage<ConnectorConnectEntityNotify>, IMessage, IEquatable<ConnectorConnectEntityNotify>, IDeepCloneable<ConnectorConnectEntityNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConnectEntityInfosFieldNumber = 11;

	private static readonly FieldCodec<ConnectEntityInfo> _repeated_connectEntityInfos_codec = FieldCodec.ForMessage<ConnectEntityInfo>(90u, ConnectEntityInfo.Parser);

	private readonly RepeatedField<ConnectEntityInfo> connectEntityInfos_ = new RepeatedField<ConnectEntityInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConnectEntityInfo> ConnectEntityInfos => connectEntityInfos_;

	public static ConnectorConnectEntityNotify Create()
	{
		return new ConnectorConnectEntityNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectorConnectEntityNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectorConnectEntityNotify(ConnectorConnectEntityNotify other)
		: this()
	{
		connectEntityInfos_ = other.connectEntityInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectorConnectEntityNotify Clone()
	{
		return new ConnectorConnectEntityNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConnectorConnectEntityNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConnectorConnectEntityNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!connectEntityInfos_.Equals(other.connectEntityInfos_))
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
		num ^= ((object)connectEntityInfos_).GetHashCode();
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
		connectEntityInfos_.WriteTo(ref output, _repeated_connectEntityInfos_codec);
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
		num += connectEntityInfos_.CalculateSize(_repeated_connectEntityInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConnectorConnectEntityNotify other)
	{
		if (other != null)
		{
			connectEntityInfos_.Add((IEnumerable<ConnectEntityInfo>)other.connectEntityInfos_);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				connectEntityInfos_.AddEntriesFrom(ref input, _repeated_connectEntityInfos_codec);
			}
		}
	}
}
