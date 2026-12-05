using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.OnlineMotorActivityLevelRequest)]
public sealed class OnlineMotorActivityLevelRequest : IMessage<OnlineMotorActivityLevelRequest>, IMessage, IEquatable<OnlineMotorActivityLevelRequest>, IDeepCloneable<OnlineMotorActivityLevelRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RewardIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_rewardIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> rewardIds_ = new RepeatedField<int>();

	public const int RewardTypeFieldNumber = 3;

	private OnlineMotorRewardType rewardType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardIds => rewardIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorRewardType RewardType
	{
		get
		{
			return rewardType_;
		}
		set
		{
			rewardType_ = value;
		}
	}

	public static OnlineMotorActivityLevelRequest Create()
	{
		return new OnlineMotorActivityLevelRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorActivityLevelRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorActivityLevelRequest(OnlineMotorActivityLevelRequest other)
		: this()
	{
		rewardIds_ = other.rewardIds_.Clone();
		rewardType_ = other.rewardType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorActivityLevelRequest Clone()
	{
		return new OnlineMotorActivityLevelRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OnlineMotorActivityLevelRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OnlineMotorActivityLevelRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rewardIds_.Equals(other.rewardIds_))
		{
			return false;
		}
		if (RewardType != other.RewardType)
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
		num ^= ((object)rewardIds_).GetHashCode();
		if (RewardType != OnlineMotorRewardType.LevelReward)
		{
			num ^= RewardType.GetHashCode();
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
		if (RewardType != OnlineMotorRewardType.LevelReward)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)RewardType);
		}
		rewardIds_.WriteTo(ref output, _repeated_rewardIds_codec);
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
		num += rewardIds_.CalculateSize(_repeated_rewardIds_codec);
		if (RewardType != OnlineMotorRewardType.LevelReward)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RewardType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OnlineMotorActivityLevelRequest other)
	{
		if (other != null)
		{
			rewardIds_.Add((IEnumerable<int>)other.rewardIds_);
			if (other.RewardType != OnlineMotorRewardType.LevelReward)
			{
				RewardType = other.RewardType;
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
				RewardType = (OnlineMotorRewardType)input.ReadEnum();
				break;
			case 40u:
			case 42u:
				rewardIds_.AddEntriesFrom(ref input, _repeated_rewardIds_codec);
				break;
			}
		}
	}
}
