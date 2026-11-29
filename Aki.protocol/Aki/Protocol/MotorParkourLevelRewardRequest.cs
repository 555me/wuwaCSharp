using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorParkourLevelRewardRequest)]
public sealed class MotorParkourLevelRewardRequest : IMessage<MotorParkourLevelRewardRequest>, IMessage, IEquatable<MotorParkourLevelRewardRequest>, IDeepCloneable<MotorParkourLevelRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorParkourIdFieldNumber = 5;

	private int motorParkourId_;

	public const int RewardIdxsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_rewardIdxs_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> rewardIdxs_ = new RepeatedField<int>();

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
	public RepeatedField<int> RewardIdxs => rewardIdxs_;

	public static MotorParkourLevelRewardRequest Create()
	{
		return new MotorParkourLevelRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourLevelRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourLevelRewardRequest(MotorParkourLevelRewardRequest other)
		: this()
	{
		motorParkourId_ = other.motorParkourId_;
		rewardIdxs_ = other.rewardIdxs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourLevelRewardRequest Clone()
	{
		return new MotorParkourLevelRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorParkourLevelRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorParkourLevelRewardRequest other)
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
		if (!rewardIdxs_.Equals(other.rewardIdxs_))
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
		num ^= ((object)rewardIdxs_).GetHashCode();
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
			output.WriteRawTag((byte)40);
			output.WriteInt32(MotorParkourId);
		}
		rewardIdxs_.WriteTo(ref output, _repeated_rewardIdxs_codec);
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
		num += rewardIdxs_.CalculateSize(_repeated_rewardIdxs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorParkourLevelRewardRequest other)
	{
		if (other != null)
		{
			if (other.MotorParkourId != 0)
			{
				MotorParkourId = other.MotorParkourId;
			}
			rewardIdxs_.Add((IEnumerable<int>)other.rewardIdxs_);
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
				MotorParkourId = input.ReadInt32();
				break;
			case 96u:
			case 98u:
				rewardIdxs_.AddEntriesFrom(ref input, _repeated_rewardIdxs_codec);
				break;
			}
		}
	}
}
