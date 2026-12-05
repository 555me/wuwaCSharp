using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ClientCurrentRoleReportRequest)]
public sealed class ClientCurrentRoleReportRequest : IMessage<ClientCurrentRoleReportRequest>, IMessage, IEquatable<ClientCurrentRoleReportRequest>, IDeepCloneable<ClientCurrentRoleReportRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 15;

	private int playerId_;

	public const int CurrentRoleIdFieldNumber = 5;

	private int currentRoleId_;

	public const int CurrentEntityIdFieldNumber = 13;

	private long currentEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrentRoleId
	{
		get
		{
			return currentRoleId_;
		}
		set
		{
			currentRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurrentEntityId
	{
		get
		{
			return currentEntityId_;
		}
		set
		{
			currentEntityId_ = value;
		}
	}

	public static ClientCurrentRoleReportRequest Create()
	{
		return new ClientCurrentRoleReportRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientCurrentRoleReportRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientCurrentRoleReportRequest(ClientCurrentRoleReportRequest other)
		: this()
	{
		playerId_ = other.playerId_;
		currentRoleId_ = other.currentRoleId_;
		currentEntityId_ = other.currentEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientCurrentRoleReportRequest Clone()
	{
		return new ClientCurrentRoleReportRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ClientCurrentRoleReportRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ClientCurrentRoleReportRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (CurrentRoleId != other.CurrentRoleId)
		{
			return false;
		}
		if (CurrentEntityId != other.CurrentEntityId)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (CurrentRoleId != 0)
		{
			num ^= CurrentRoleId.GetHashCode();
		}
		if (CurrentEntityId != 0L)
		{
			num ^= CurrentEntityId.GetHashCode();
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
		if (CurrentRoleId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(CurrentRoleId);
		}
		if (CurrentEntityId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(CurrentEntityId);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(PlayerId);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (CurrentRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentRoleId);
		}
		if (CurrentEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurrentEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ClientCurrentRoleReportRequest other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.CurrentRoleId != 0)
			{
				CurrentRoleId = other.CurrentRoleId;
			}
			if (other.CurrentEntityId != 0L)
			{
				CurrentEntityId = other.CurrentEntityId;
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
				CurrentRoleId = input.ReadInt32();
				break;
			case 104u:
				CurrentEntityId = input.ReadInt64();
				break;
			case 120u:
				PlayerId = input.ReadInt32();
				break;
			}
		}
	}
}
