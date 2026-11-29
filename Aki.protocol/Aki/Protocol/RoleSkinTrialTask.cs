using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleSkinTrialTask : IMessage<RoleSkinTrialTask>, IMessage, IEquatable<RoleSkinTrialTask>, IDeepCloneable<RoleSkinTrialTask>, IBufferMessage
{
	private static readonly MessageParser<RoleSkinTrialTask> _parser = new MessageParser<RoleSkinTrialTask>((Func<RoleSkinTrialTask>)(() => new RoleSkinTrialTask()));

	private UnknownFieldSet _unknownFields;

	public const int RoleSkinTrialInfoIdFieldNumber = 1;

	private int roleSkinTrialInfoId_;

	public const int ChallengeStateFieldNumber = 2;

	private ChallengeState challengeState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleSkinTrialTask> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleSkinTrialInfoId
	{
		get
		{
			return roleSkinTrialInfoId_;
		}
		set
		{
			roleSkinTrialInfoId_ = value;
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

	public static RoleSkinTrialTask Create()
	{
		return new RoleSkinTrialTask();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinTrialTask()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinTrialTask(RoleSkinTrialTask other)
		: this()
	{
		roleSkinTrialInfoId_ = other.roleSkinTrialInfoId_;
		challengeState_ = other.challengeState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinTrialTask Clone()
	{
		return new RoleSkinTrialTask(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleSkinTrialTask);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleSkinTrialTask other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleSkinTrialInfoId != other.RoleSkinTrialInfoId)
		{
			return false;
		}
		if (ChallengeState != other.ChallengeState)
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
		if (RoleSkinTrialInfoId != 0)
		{
			num ^= RoleSkinTrialInfoId.GetHashCode();
		}
		if (ChallengeState != ChallengeState.Running)
		{
			num ^= ChallengeState.GetHashCode();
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
		if (RoleSkinTrialInfoId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleSkinTrialInfoId);
		}
		if (ChallengeState != ChallengeState.Running)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ChallengeState);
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
		if (RoleSkinTrialInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleSkinTrialInfoId);
		}
		if (ChallengeState != ChallengeState.Running)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChallengeState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleSkinTrialTask other)
	{
		if (other != null)
		{
			if (other.RoleSkinTrialInfoId != 0)
			{
				RoleSkinTrialInfoId = other.RoleSkinTrialInfoId;
			}
			if (other.ChallengeState != ChallengeState.Running)
			{
				ChallengeState = other.ChallengeState;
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
				RoleSkinTrialInfoId = input.ReadInt32();
				break;
			case 16u:
				ChallengeState = (ChallengeState)input.ReadEnum();
				break;
			}
		}
	}
}
