using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AcceptInviteJoinWorldRequest)]
public sealed class AcceptInviteJoinWorldRequest : IMessage<AcceptInviteJoinWorldRequest>, IMessage, IEquatable<AcceptInviteJoinWorldRequest>, IDeepCloneable<AcceptInviteJoinWorldRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HostIdFieldNumber = 5;

	private int hostId_;

	public const int AcceptFieldNumber = 13;

	private bool accept_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HostId
	{
		get
		{
			return hostId_;
		}
		set
		{
			hostId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Accept
	{
		get
		{
			return accept_;
		}
		set
		{
			accept_ = value;
		}
	}

	public static AcceptInviteJoinWorldRequest Create()
	{
		return new AcceptInviteJoinWorldRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AcceptInviteJoinWorldRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AcceptInviteJoinWorldRequest(AcceptInviteJoinWorldRequest other)
		: this()
	{
		hostId_ = other.hostId_;
		accept_ = other.accept_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AcceptInviteJoinWorldRequest Clone()
	{
		return new AcceptInviteJoinWorldRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AcceptInviteJoinWorldRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AcceptInviteJoinWorldRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HostId != other.HostId)
		{
			return false;
		}
		if (Accept != other.Accept)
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
		if (HostId != 0)
		{
			num ^= HostId.GetHashCode();
		}
		if (Accept)
		{
			num ^= Accept.GetHashCode();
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
		if (HostId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(HostId);
		}
		if (Accept)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(Accept);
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
		if (HostId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HostId);
		}
		if (Accept)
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
	public void MergeFrom(AcceptInviteJoinWorldRequest other)
	{
		if (other != null)
		{
			if (other.HostId != 0)
			{
				HostId = other.HostId;
			}
			if (other.Accept)
			{
				Accept = other.Accept;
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
			case 40u:
				HostId = input.ReadInt32();
				break;
			case 104u:
				Accept = input.ReadBool();
				break;
			}
		}
	}
}
