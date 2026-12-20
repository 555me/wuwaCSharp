using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EncircleChallengeCompleteRequest)]
public sealed class EncircleChallengeCompleteRequest : IMessage<EncircleChallengeCompleteRequest>, IMessage, IEquatable<EncircleChallengeCompleteRequest>, IDeepCloneable<EncircleChallengeCompleteRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 11;

	private int challengeId_;

	public const int StepFieldNumber = 2;

	private int step_;

	public const int ResultFieldNumber = 4;

	private int result_;

	public const int ReducedDifficultyFieldNumber = 1;

	private bool reducedDifficulty_;

	public const int GameSecondsFieldNumber = 14;

	private int gameSeconds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Step
	{
		get
		{
			return step_;
		}
		set
		{
			step_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ReducedDifficulty
	{
		get
		{
			return reducedDifficulty_;
		}
		set
		{
			reducedDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GameSeconds
	{
		get
		{
			return gameSeconds_;
		}
		set
		{
			gameSeconds_ = value;
		}
	}

	public static EncircleChallengeCompleteRequest Create()
	{
		return new EncircleChallengeCompleteRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EncircleChallengeCompleteRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EncircleChallengeCompleteRequest(EncircleChallengeCompleteRequest other)
		: this()
	{
		challengeId_ = other.challengeId_;
		step_ = other.step_;
		result_ = other.result_;
		reducedDifficulty_ = other.reducedDifficulty_;
		gameSeconds_ = other.gameSeconds_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EncircleChallengeCompleteRequest Clone()
	{
		return new EncircleChallengeCompleteRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EncircleChallengeCompleteRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EncircleChallengeCompleteRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (Step != other.Step)
		{
			return false;
		}
		if (Result != other.Result)
		{
			return false;
		}
		if (ReducedDifficulty != other.ReducedDifficulty)
		{
			return false;
		}
		if (GameSeconds != other.GameSeconds)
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (Step != 0)
		{
			num ^= Step.GetHashCode();
		}
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ReducedDifficulty)
		{
			num ^= ReducedDifficulty.GetHashCode();
		}
		if (GameSeconds != 0)
		{
			num ^= GameSeconds.GetHashCode();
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
		if (ReducedDifficulty)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(ReducedDifficulty);
		}
		if (Step != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Step);
		}
		if (Result != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Result);
		}
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ChallengeId);
		}
		if (GameSeconds != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(GameSeconds);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (Step != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Step);
		}
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ReducedDifficulty)
		{
			num += 2;
		}
		if (GameSeconds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameSeconds);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EncircleChallengeCompleteRequest other)
	{
		if (other != null)
		{
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.Step != 0)
			{
				Step = other.Step;
			}
			if (other.Result != 0)
			{
				Result = other.Result;
			}
			if (other.ReducedDifficulty)
			{
				ReducedDifficulty = other.ReducedDifficulty;
			}
			if (other.GameSeconds != 0)
			{
				GameSeconds = other.GameSeconds;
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
				ReducedDifficulty = input.ReadBool();
				break;
			case 16u:
				Step = input.ReadInt32();
				break;
			case 32u:
				Result = input.ReadInt32();
				break;
			case 88u:
				ChallengeId = input.ReadInt32();
				break;
			case 112u:
				GameSeconds = input.ReadInt32();
				break;
			}
		}
	}
}
