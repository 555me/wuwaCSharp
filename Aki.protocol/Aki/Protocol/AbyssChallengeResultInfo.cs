using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AbyssChallengeResultInfo : IMessage<AbyssChallengeResultInfo>, IMessage, IEquatable<AbyssChallengeResultInfo>, IDeepCloneable<AbyssChallengeResultInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PassTimeFieldNumber = 1;

	private int passTime_;

	public const int MinPassTimeFieldNumber = 2;

	private int minPassTime_;

	public const int PlayerInfosFieldNumber = 3;

	private static readonly FieldCodec<AbyssChallengeResultPlayerInfo> _repeated_playerInfos_codec = FieldCodec.ForMessage<AbyssChallengeResultPlayerInfo>(26u, AbyssChallengeResultPlayerInfo.Parser);

	private readonly RepeatedField<AbyssChallengeResultPlayerInfo> playerInfos_ = new RepeatedField<AbyssChallengeResultPlayerInfo>();

	public const int SuccessFieldNumber = 4;

	private bool success_;

	public const int RewardItemsFieldNumber = 5;

	private static readonly FieldCodec<RewardItem> _repeated_rewardItems_codec = FieldCodec.ForMessage<RewardItem>(42u, RewardItem.Parser);

	private readonly RepeatedField<RewardItem> rewardItems_ = new RepeatedField<RewardItem>();

	public const int LikeRecordFieldNumber = 6;

	private static readonly FieldCodec<AbyssLikeRecord> _repeated_likeRecord_codec = FieldCodec.ForMessage<AbyssLikeRecord>(50u, AbyssLikeRecord.Parser);

	private readonly RepeatedField<AbyssLikeRecord> likeRecord_ = new RepeatedField<AbyssLikeRecord>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PassTime
	{
		get
		{
			return passTime_;
		}
		set
		{
			passTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinPassTime
	{
		get
		{
			return minPassTime_;
		}
		set
		{
			minPassTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssChallengeResultPlayerInfo> PlayerInfos => playerInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Success
	{
		get
		{
			return success_;
		}
		set
		{
			success_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RewardItem> RewardItems => rewardItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssLikeRecord> LikeRecord => likeRecord_;

	public static AbyssChallengeResultInfo Create()
	{
		return new AbyssChallengeResultInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeResultInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeResultInfo(AbyssChallengeResultInfo other)
		: this()
	{
		passTime_ = other.passTime_;
		minPassTime_ = other.minPassTime_;
		playerInfos_ = other.playerInfos_.Clone();
		success_ = other.success_;
		rewardItems_ = other.rewardItems_.Clone();
		likeRecord_ = other.likeRecord_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeResultInfo Clone()
	{
		return new AbyssChallengeResultInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssChallengeResultInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssChallengeResultInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PassTime != other.PassTime)
		{
			return false;
		}
		if (MinPassTime != other.MinPassTime)
		{
			return false;
		}
		if (!playerInfos_.Equals(other.playerInfos_))
		{
			return false;
		}
		if (Success != other.Success)
		{
			return false;
		}
		if (!rewardItems_.Equals(other.rewardItems_))
		{
			return false;
		}
		if (!likeRecord_.Equals(other.likeRecord_))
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
		if (PassTime != 0)
		{
			num ^= PassTime.GetHashCode();
		}
		if (MinPassTime != 0)
		{
			num ^= MinPassTime.GetHashCode();
		}
		num ^= ((object)playerInfos_).GetHashCode();
		if (Success)
		{
			num ^= Success.GetHashCode();
		}
		num ^= ((object)rewardItems_).GetHashCode();
		num ^= ((object)likeRecord_).GetHashCode();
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
		if (PassTime != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PassTime);
		}
		if (MinPassTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MinPassTime);
		}
		playerInfos_.WriteTo(ref output, _repeated_playerInfos_codec);
		if (Success)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(Success);
		}
		rewardItems_.WriteTo(ref output, _repeated_rewardItems_codec);
		likeRecord_.WriteTo(ref output, _repeated_likeRecord_codec);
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
		if (PassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassTime);
		}
		if (MinPassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinPassTime);
		}
		num += playerInfos_.CalculateSize(_repeated_playerInfos_codec);
		if (Success)
		{
			num += 2;
		}
		num += rewardItems_.CalculateSize(_repeated_rewardItems_codec);
		num += likeRecord_.CalculateSize(_repeated_likeRecord_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssChallengeResultInfo other)
	{
		if (other != null)
		{
			if (other.PassTime != 0)
			{
				PassTime = other.PassTime;
			}
			if (other.MinPassTime != 0)
			{
				MinPassTime = other.MinPassTime;
			}
			playerInfos_.Add((IEnumerable<AbyssChallengeResultPlayerInfo>)other.playerInfos_);
			if (other.Success)
			{
				Success = other.Success;
			}
			rewardItems_.Add((IEnumerable<RewardItem>)other.rewardItems_);
			likeRecord_.Add((IEnumerable<AbyssLikeRecord>)other.likeRecord_);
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
				PassTime = input.ReadInt32();
				break;
			case 16u:
				MinPassTime = input.ReadInt32();
				break;
			case 26u:
				playerInfos_.AddEntriesFrom(ref input, _repeated_playerInfos_codec);
				break;
			case 32u:
				Success = input.ReadBool();
				break;
			case 42u:
				rewardItems_.AddEntriesFrom(ref input, _repeated_rewardItems_codec);
				break;
			case 50u:
				likeRecord_.AddEntriesFrom(ref input, _repeated_likeRecord_codec);
				break;
			}
		}
	}
}
