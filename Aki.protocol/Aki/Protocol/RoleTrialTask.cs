using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTrialTask : IMessage<RoleTrialTask>, IMessage, IEquatable<RoleTrialTask>, IDeepCloneable<RoleTrialTask>, IBufferMessage
{
	private static readonly MessageParser<RoleTrialTask> _parser = new MessageParser<RoleTrialTask>((Func<RoleTrialTask>)(() => new RoleTrialTask()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int ChallengeStateFieldNumber = 2;

	private ChallengeState challengeState_;

	public const int BeginOpenTimeFieldNumber = 5;

	private long beginOpenTime_;

	public const int EndOpenTimeFieldNumber = 6;

	private long endOpenTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTrialTask> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChallengeState ChallengeState
	{
		get
		{
			return challengeState_;
		}
		set
		{
			challengeState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginOpenTime
	{
		get
		{
			return beginOpenTime_;
		}
		set
		{
			beginOpenTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndOpenTime
	{
		get
		{
			return endOpenTime_;
		}
		set
		{
			endOpenTime_ = value;
		}
	}

	public static RoleTrialTask Create()
	{
		return new RoleTrialTask();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialTask()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialTask(RoleTrialTask other)
		: this()
	{
		roleId_ = other.roleId_;
		challengeState_ = other.challengeState_;
		beginOpenTime_ = other.beginOpenTime_;
		endOpenTime_ = other.endOpenTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialTask Clone()
	{
		return new RoleTrialTask(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTrialTask);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTrialTask other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (ChallengeState != other.ChallengeState)
		{
			return false;
		}
		if (BeginOpenTime != other.BeginOpenTime)
		{
			return false;
		}
		if (EndOpenTime != other.EndOpenTime)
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (ChallengeState != ChallengeState.Running)
		{
			num ^= ChallengeState.GetHashCode();
		}
		if (BeginOpenTime != 0L)
		{
			num ^= BeginOpenTime.GetHashCode();
		}
		if (EndOpenTime != 0L)
		{
			num ^= EndOpenTime.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		if (ChallengeState != ChallengeState.Running)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ChallengeState);
		}
		if (BeginOpenTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(BeginOpenTime);
		}
		if (EndOpenTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(EndOpenTime);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (ChallengeState != ChallengeState.Running)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChallengeState);
		}
		if (BeginOpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginOpenTime);
		}
		if (EndOpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndOpenTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTrialTask other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.ChallengeState != ChallengeState.Running)
			{
				ChallengeState = other.ChallengeState;
			}
			if (other.BeginOpenTime != 0L)
			{
				BeginOpenTime = other.BeginOpenTime;
			}
			if (other.EndOpenTime != 0L)
			{
				EndOpenTime = other.EndOpenTime;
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
			case 8u:
				RoleId = input.ReadInt32();
				break;
			case 16u:
				ChallengeState = (ChallengeState)input.ReadEnum();
				break;
			case 40u:
				BeginOpenTime = input.ReadInt64();
				break;
			case 48u:
				EndOpenTime = input.ReadInt64();
				break;
			}
		}
	}
}
