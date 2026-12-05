using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorParkourLevelInfo : IMessage<MotorParkourLevelInfo>, IMessage, IEquatable<MotorParkourLevelInfo>, IDeepCloneable<MotorParkourLevelInfo>, IBufferMessage
{
	private static readonly MessageParser<MotorParkourLevelInfo> _parser = new MessageParser<MotorParkourLevelInfo>((Func<MotorParkourLevelInfo>)(() => new MotorParkourLevelInfo()));

	private UnknownFieldSet _unknownFields;

	public const int MotorParkourIdFieldNumber = 1;

	private int motorParkourId_;

	public const int RewardStatesFieldNumber = 2;

	private static readonly FieldCodec<MotorParkourRewardState> _repeated_rewardStates_codec = FieldCodec.ForEnum<MotorParkourRewardState>(18u, (Func<MotorParkourRewardState, int>)((MotorParkourRewardState x) => (int)x), (Func<int, MotorParkourRewardState>)((int x) => (MotorParkourRewardState)x));

	private readonly RepeatedField<MotorParkourRewardState> rewardStates_ = new RepeatedField<MotorParkourRewardState>();

	public const int UnlockTimeFieldNumber = 3;

	private long unlockTime_;

	public const int BestPassTimeFieldNumber = 4;

	private int bestPassTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorParkourLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MotorParkourId
	{
		get
		{
			return motorParkourId_;
		}
		set
		{
			motorParkourId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorParkourRewardState> RewardStates => rewardStates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BestPassTime
	{
		get
		{
			return bestPassTime_;
		}
		set
		{
			bestPassTime_ = value;
		}
	}

	public static MotorParkourLevelInfo Create()
	{
		return new MotorParkourLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourLevelInfo(MotorParkourLevelInfo other)
		: this()
	{
		motorParkourId_ = other.motorParkourId_;
		rewardStates_ = other.rewardStates_.Clone();
		unlockTime_ = other.unlockTime_;
		bestPassTime_ = other.bestPassTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourLevelInfo Clone()
	{
		return new MotorParkourLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorParkourLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorParkourLevelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MotorParkourId != other.MotorParkourId)
		{
			return false;
		}
		if (!rewardStates_.Equals(other.rewardStates_))
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (BestPassTime != other.BestPassTime)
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
		if (MotorParkourId != 0)
		{
			num ^= MotorParkourId.GetHashCode();
		}
		num ^= ((object)rewardStates_).GetHashCode();
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (BestPassTime != 0)
		{
			num ^= BestPassTime.GetHashCode();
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
		if (MotorParkourId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MotorParkourId);
		}
		rewardStates_.WriteTo(ref output, _repeated_rewardStates_codec);
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(UnlockTime);
		}
		if (BestPassTime != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BestPassTime);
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
		if (MotorParkourId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MotorParkourId);
		}
		num += rewardStates_.CalculateSize(_repeated_rewardStates_codec);
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (BestPassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestPassTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorParkourLevelInfo other)
	{
		if (other != null)
		{
			if (other.MotorParkourId != 0)
			{
				MotorParkourId = other.MotorParkourId;
			}
			rewardStates_.Add((IEnumerable<MotorParkourRewardState>)other.rewardStates_);
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.BestPassTime != 0)
			{
				BestPassTime = other.BestPassTime;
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
				MotorParkourId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				rewardStates_.AddEntriesFrom(ref input, _repeated_rewardStates_codec);
				break;
			case 24u:
				UnlockTime = input.ReadInt64();
				break;
			case 32u:
				BestPassTime = input.ReadInt32();
				break;
			}
		}
	}
}
