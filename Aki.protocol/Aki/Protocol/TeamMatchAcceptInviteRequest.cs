using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TeamMatchAcceptInviteRequest)]
public sealed class TeamMatchAcceptInviteRequest : IMessage<TeamMatchAcceptInviteRequest>, IMessage, IEquatable<TeamMatchAcceptInviteRequest>, IDeepCloneable<TeamMatchAcceptInviteRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AcceptResultFieldNumber = 3;

	private EMatchAcceptInviteResult acceptResult_;

	public const int HostIdFieldNumber = 10;

	private int hostId_;

	public const int InstIdFieldNumber = 13;

	private int instId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMatchAcceptInviteResult AcceptResult
	{
		get
		{
			return acceptResult_;
		}
		set
		{
			acceptResult_ = value;
		}
	}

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
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	public static TeamMatchAcceptInviteRequest Create()
	{
		return new TeamMatchAcceptInviteRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamMatchAcceptInviteRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamMatchAcceptInviteRequest(TeamMatchAcceptInviteRequest other)
		: this()
	{
		acceptResult_ = other.acceptResult_;
		hostId_ = other.hostId_;
		instId_ = other.instId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamMatchAcceptInviteRequest Clone()
	{
		return new TeamMatchAcceptInviteRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeamMatchAcceptInviteRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeamMatchAcceptInviteRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AcceptResult != other.AcceptResult)
		{
			return false;
		}
		if (HostId != other.HostId)
		{
			return false;
		}
		if (InstId != other.InstId)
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
		if (AcceptResult != EMatchAcceptInviteResult.Accept)
		{
			num ^= AcceptResult.GetHashCode();
		}
		if (HostId != 0)
		{
			num ^= HostId.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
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
		if (AcceptResult != EMatchAcceptInviteResult.Accept)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)AcceptResult);
		}
		if (HostId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(HostId);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(InstId);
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
		if (AcceptResult != EMatchAcceptInviteResult.Accept)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AcceptResult);
		}
		if (HostId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HostId);
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeamMatchAcceptInviteRequest other)
	{
		if (other != null)
		{
			if (other.AcceptResult != EMatchAcceptInviteResult.Accept)
			{
				AcceptResult = other.AcceptResult;
			}
			if (other.HostId != 0)
			{
				HostId = other.HostId;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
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
			case 24u:
				AcceptResult = (EMatchAcceptInviteResult)input.ReadEnum();
				break;
			case 80u:
				HostId = input.ReadInt32();
				break;
			case 104u:
				InstId = input.ReadInt32();
				break;
			}
		}
	}
}
