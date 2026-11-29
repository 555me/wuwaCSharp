using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TeamChallengeRequest)]
public sealed class TeamChallengeRequest : IMessage<TeamChallengeRequest>, IMessage, IEquatable<TeamChallengeRequest>, IDeepCloneable<TeamChallengeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 15;

	private int instId_;

	public const int IsInviteTeammateFieldNumber = 2;

	private bool isInviteTeammate_;

	public const int InstEnterIdFieldNumber = 7;

	private int instEnterId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsInviteTeammate
	{
		get
		{
			return isInviteTeammate_;
		}
		set
		{
			isInviteTeammate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstEnterId
	{
		get
		{
			return instEnterId_;
		}
		set
		{
			instEnterId_ = value;
		}
	}

	public static TeamChallengeRequest Create()
	{
		return new TeamChallengeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamChallengeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamChallengeRequest(TeamChallengeRequest other)
		: this()
	{
		instId_ = other.instId_;
		isInviteTeammate_ = other.isInviteTeammate_;
		instEnterId_ = other.instEnterId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamChallengeRequest Clone()
	{
		return new TeamChallengeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeamChallengeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeamChallengeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (IsInviteTeammate != other.IsInviteTeammate)
		{
			return false;
		}
		if (InstEnterId != other.InstEnterId)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (IsInviteTeammate)
		{
			num ^= IsInviteTeammate.GetHashCode();
		}
		if (InstEnterId != 0)
		{
			num ^= InstEnterId.GetHashCode();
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
		if (IsInviteTeammate)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsInviteTeammate);
		}
		if (InstEnterId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(InstEnterId);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)120);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (IsInviteTeammate)
		{
			num += 2;
		}
		if (InstEnterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstEnterId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeamChallengeRequest other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.IsInviteTeammate)
			{
				IsInviteTeammate = other.IsInviteTeammate;
			}
			if (other.InstEnterId != 0)
			{
				InstEnterId = other.InstEnterId;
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
			case 16u:
				IsInviteTeammate = input.ReadBool();
				break;
			case 56u:
				InstEnterId = input.ReadInt32();
				break;
			case 120u:
				InstId = input.ReadInt32();
				break;
			}
		}
	}
}
