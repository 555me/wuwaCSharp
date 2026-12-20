using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TowerRewardRequest)]
public sealed class TowerRewardRequest : IMessage<TowerRewardRequest>, IMessage, IEquatable<TowerRewardRequest>, IDeepCloneable<TowerRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DifficultyFieldNumber = 15;

	private int difficulty_;

	public const int RewardIndexFieldNumber = 3;

	private int rewardIndex_;

	public const int RewardIndexListFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_rewardIndexList_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> rewardIndexList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Difficulty
	{
		get
		{
			return difficulty_;
		}
		set
		{
			difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardIndex
	{
		get
		{
			return rewardIndex_;
		}
		set
		{
			rewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardIndexList => rewardIndexList_;

	public static TowerRewardRequest Create()
	{
		return new TowerRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerRewardRequest(TowerRewardRequest other)
		: this()
	{
		difficulty_ = other.difficulty_;
		rewardIndex_ = other.rewardIndex_;
		rewardIndexList_ = other.rewardIndexList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerRewardRequest Clone()
	{
		return new TowerRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Difficulty != other.Difficulty)
		{
			return false;
		}
		if (RewardIndex != other.RewardIndex)
		{
			return false;
		}
		if (!rewardIndexList_.Equals(other.rewardIndexList_))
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
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (RewardIndex != 0)
		{
			num ^= RewardIndex.GetHashCode();
		}
		num ^= ((object)rewardIndexList_).GetHashCode();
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
		if (RewardIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RewardIndex);
		}
		rewardIndexList_.WriteTo(ref output, _repeated_rewardIndexList_codec);
		if (Difficulty != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(Difficulty);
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
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (RewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIndex);
		}
		num += rewardIndexList_.CalculateSize(_repeated_rewardIndexList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerRewardRequest other)
	{
		if (other != null)
		{
			if (other.Difficulty != 0)
			{
				Difficulty = other.Difficulty;
			}
			if (other.RewardIndex != 0)
			{
				RewardIndex = other.RewardIndex;
			}
			rewardIndexList_.Add((IEnumerable<int>)other.rewardIndexList_);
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
				RewardIndex = input.ReadInt32();
				break;
			case 96u:
			case 98u:
				rewardIndexList_.AddEntriesFrom(ref input, _repeated_rewardIndexList_codec);
				break;
			case 120u:
				Difficulty = input.ReadInt32();
				break;
			}
		}
	}
}
