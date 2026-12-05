using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ScratchCardRoundInfo : IMessage<ScratchCardRoundInfo>, IMessage, IEquatable<ScratchCardRoundInfo>, IDeepCloneable<ScratchCardRoundInfo>, IBufferMessage
{
	private static readonly MessageParser<ScratchCardRoundInfo> _parser = new MessageParser<ScratchCardRoundInfo>((Func<ScratchCardRoundInfo>)(() => new ScratchCardRoundInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoundIdFieldNumber = 1;

	private int roundId_;

	public const int UnlockTimeFieldNumber = 2;

	private long unlockTime_;

	public const int RewardIdsFieldNumber = 3;

	private static readonly Codec<int, ScratchCardRewardData> _map_rewardIds_codec = new Codec<int, ScratchCardRewardData>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<ScratchCardRewardData>(18u, ScratchCardRewardData.Parser), 26u);

	private readonly MapField<int, ScratchCardRewardData> rewardIds_ = new MapField<int, ScratchCardRewardData>();

	public const int LeftRewardItemFieldNumber = 4;

	private static readonly Codec<int, int> _map_leftRewardItem_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 34u);

	private readonly MapField<int, int> leftRewardItem_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ScratchCardRoundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundId
	{
		get
		{
			return roundId_;
		}
		set
		{
			roundId_ = value;
		}
	}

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
	public MapField<int, ScratchCardRewardData> RewardIds => rewardIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> LeftRewardItem => leftRewardItem_;

	public static ScratchCardRoundInfo Create()
	{
		return new ScratchCardRoundInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScratchCardRoundInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScratchCardRoundInfo(ScratchCardRoundInfo other)
		: this()
	{
		roundId_ = other.roundId_;
		unlockTime_ = other.unlockTime_;
		rewardIds_ = other.rewardIds_.Clone();
		leftRewardItem_ = other.leftRewardItem_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScratchCardRoundInfo Clone()
	{
		return new ScratchCardRoundInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ScratchCardRoundInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ScratchCardRoundInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoundId != other.RoundId)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (!RewardIds.Equals(other.RewardIds))
		{
			return false;
		}
		if (!LeftRewardItem.Equals(other.LeftRewardItem))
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
		if (RoundId != 0)
		{
			num ^= RoundId.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		num ^= ((object)RewardIds).GetHashCode();
		num ^= ((object)LeftRewardItem).GetHashCode();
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
		if (RoundId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoundId);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(UnlockTime);
		}
		rewardIds_.WriteTo(ref output, _map_rewardIds_codec);
		leftRewardItem_.WriteTo(ref output, _map_leftRewardItem_codec);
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
		if (RoundId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundId);
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		num += rewardIds_.CalculateSize(_map_rewardIds_codec);
		num += leftRewardItem_.CalculateSize(_map_leftRewardItem_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ScratchCardRoundInfo other)
	{
		if (other != null)
		{
			if (other.RoundId != 0)
			{
				RoundId = other.RoundId;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			rewardIds_.MergeFrom((IDictionary<int, ScratchCardRewardData>)other.rewardIds_);
			leftRewardItem_.MergeFrom((IDictionary<int, int>)other.leftRewardItem_);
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
				RoundId = input.ReadInt32();
				break;
			case 16u:
				UnlockTime = input.ReadInt64();
				break;
			case 26u:
				rewardIds_.AddEntriesFrom(ref input, _map_rewardIds_codec);
				break;
			case 34u:
				leftRewardItem_.AddEntriesFrom(ref input, _map_leftRewardItem_codec);
				break;
			}
		}
	}
}
