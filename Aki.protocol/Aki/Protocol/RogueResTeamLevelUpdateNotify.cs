using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResTeamLevelUpdateNotify)]
public sealed class RogueResTeamLevelUpdateNotify : IMessage<RogueResTeamLevelUpdateNotify>, IMessage, IEquatable<RogueResTeamLevelUpdateNotify>, IDeepCloneable<RogueResTeamLevelUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TeamLevelFieldNumber = 13;

	private int teamLevel_;

	public const int RoleLevelFieldNumber = 15;

	private int roleLevel_;

	public const int EventTypeFieldNumber = 7;

	private int eventType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TeamLevel
	{
		get
		{
			return teamLevel_;
		}
		set
		{
			teamLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleLevel
	{
		get
		{
			return roleLevel_;
		}
		set
		{
			roleLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EventType
	{
		get
		{
			return eventType_;
		}
		set
		{
			eventType_ = value;
		}
	}

	public static RogueResTeamLevelUpdateNotify Create()
	{
		return new RogueResTeamLevelUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResTeamLevelUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResTeamLevelUpdateNotify(RogueResTeamLevelUpdateNotify other)
		: this()
	{
		teamLevel_ = other.teamLevel_;
		roleLevel_ = other.roleLevel_;
		eventType_ = other.eventType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResTeamLevelUpdateNotify Clone()
	{
		return new RogueResTeamLevelUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResTeamLevelUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResTeamLevelUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TeamLevel != other.TeamLevel)
		{
			return false;
		}
		if (RoleLevel != other.RoleLevel)
		{
			return false;
		}
		if (EventType != other.EventType)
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
		if (TeamLevel != 0)
		{
			num ^= TeamLevel.GetHashCode();
		}
		if (RoleLevel != 0)
		{
			num ^= RoleLevel.GetHashCode();
		}
		if (EventType != 0)
		{
			num ^= EventType.GetHashCode();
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
		if (EventType != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(EventType);
		}
		if (TeamLevel != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TeamLevel);
		}
		if (RoleLevel != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(RoleLevel);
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
		if (TeamLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamLevel);
		}
		if (RoleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleLevel);
		}
		if (EventType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResTeamLevelUpdateNotify other)
	{
		if (other != null)
		{
			if (other.TeamLevel != 0)
			{
				TeamLevel = other.TeamLevel;
			}
			if (other.RoleLevel != 0)
			{
				RoleLevel = other.RoleLevel;
			}
			if (other.EventType != 0)
			{
				EventType = other.EventType;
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
			case 56u:
				EventType = input.ReadInt32();
				break;
			case 104u:
				TeamLevel = input.ReadInt32();
				break;
			case 120u:
				RoleLevel = input.ReadInt32();
				break;
			}
		}
	}
}
