using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BossRushLevelInfoNotify)]
public sealed class BossRushLevelInfoNotify : IMessage<BossRushLevelInfoNotify>, IMessage, IEquatable<BossRushLevelInfoNotify>, IDeepCloneable<BossRushLevelInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 8;

	private int activityId_;

	public const int BossRushLevelInfoFieldNumber = 9;

	private static readonly FieldCodec<BossRushLevelData> _repeated_bossRushLevelInfo_codec = FieldCodec.ForMessage<BossRushLevelData>(74u, BossRushLevelData.Parser);

	private readonly RepeatedField<BossRushLevelData> bossRushLevelInfo_ = new RepeatedField<BossRushLevelData>();

	public const int BossRushScoreScoreRewardInfoFieldNumber = 4;

	private static readonly FieldCodec<BossRushScoreRewardData> _repeated_bossRushScoreScoreRewardInfo_codec = FieldCodec.ForMessage<BossRushScoreRewardData>(34u, BossRushScoreRewardData.Parser);

	private readonly RepeatedField<BossRushScoreRewardData> bossRushScoreScoreRewardInfo_ = new RepeatedField<BossRushScoreRewardData>();

	public const int UnlockedBuffIndicesFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_unlockedBuffIndices_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> unlockedBuffIndices_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BossRushLevelData> BossRushLevelInfo => bossRushLevelInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BossRushScoreRewardData> BossRushScoreScoreRewardInfo => bossRushScoreScoreRewardInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedBuffIndices => unlockedBuffIndices_;

	public static BossRushLevelInfoNotify Create()
	{
		return new BossRushLevelInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushLevelInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushLevelInfoNotify(BossRushLevelInfoNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		bossRushLevelInfo_ = other.bossRushLevelInfo_.Clone();
		bossRushScoreScoreRewardInfo_ = other.bossRushScoreScoreRewardInfo_.Clone();
		unlockedBuffIndices_ = other.unlockedBuffIndices_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushLevelInfoNotify Clone()
	{
		return new BossRushLevelInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossRushLevelInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossRushLevelInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!bossRushLevelInfo_.Equals(other.bossRushLevelInfo_))
		{
			return false;
		}
		if (!bossRushScoreScoreRewardInfo_.Equals(other.bossRushScoreScoreRewardInfo_))
		{
			return false;
		}
		if (!unlockedBuffIndices_.Equals(other.unlockedBuffIndices_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= ((object)bossRushLevelInfo_).GetHashCode();
		num ^= ((object)bossRushScoreScoreRewardInfo_).GetHashCode();
		num ^= ((object)unlockedBuffIndices_).GetHashCode();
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
		bossRushScoreScoreRewardInfo_.WriteTo(ref output, _repeated_bossRushScoreScoreRewardInfo_codec);
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ActivityId);
		}
		bossRushLevelInfo_.WriteTo(ref output, _repeated_bossRushLevelInfo_codec);
		unlockedBuffIndices_.WriteTo(ref output, _repeated_unlockedBuffIndices_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += bossRushLevelInfo_.CalculateSize(_repeated_bossRushLevelInfo_codec);
		num += bossRushScoreScoreRewardInfo_.CalculateSize(_repeated_bossRushScoreScoreRewardInfo_codec);
		num += unlockedBuffIndices_.CalculateSize(_repeated_unlockedBuffIndices_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BossRushLevelInfoNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			bossRushLevelInfo_.Add((IEnumerable<BossRushLevelData>)other.bossRushLevelInfo_);
			bossRushScoreScoreRewardInfo_.Add((IEnumerable<BossRushScoreRewardData>)other.bossRushScoreScoreRewardInfo_);
			unlockedBuffIndices_.Add((IEnumerable<int>)other.unlockedBuffIndices_);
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
			case 34u:
				bossRushScoreScoreRewardInfo_.AddEntriesFrom(ref input, _repeated_bossRushScoreScoreRewardInfo_codec);
				break;
			case 64u:
				ActivityId = input.ReadInt32();
				break;
			case 74u:
				bossRushLevelInfo_.AddEntriesFrom(ref input, _repeated_bossRushLevelInfo_codec);
				break;
			case 112u:
			case 114u:
				unlockedBuffIndices_.AddEntriesFrom(ref input, _repeated_unlockedBuffIndices_codec);
				break;
			}
		}
	}
}
