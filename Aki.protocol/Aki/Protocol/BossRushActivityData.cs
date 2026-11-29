using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BossRushActivityData : IMessage<BossRushActivityData>, IMessage, IEquatable<BossRushActivityData>, IDeepCloneable<BossRushActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BossRushLevelInfoFieldNumber = 1;

	private static readonly FieldCodec<BossRushLevelData> _repeated_bossRushLevelInfo_codec = FieldCodec.ForMessage<BossRushLevelData>(10u, BossRushLevelData.Parser);

	private readonly RepeatedField<BossRushLevelData> bossRushLevelInfo_ = new RepeatedField<BossRushLevelData>();

	public const int BossRushScoreScoreRewardInfoFieldNumber = 2;

	private static readonly FieldCodec<BossRushScoreRewardData> _repeated_bossRushScoreScoreRewardInfo_codec = FieldCodec.ForMessage<BossRushScoreRewardData>(18u, BossRushScoreRewardData.Parser);

	private readonly RepeatedField<BossRushScoreRewardData> bossRushScoreScoreRewardInfo_ = new RepeatedField<BossRushScoreRewardData>();

	public const int UnlockedBuffIndicesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockedBuffIndices_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockedBuffIndices_ = new RepeatedField<int>();

	public const int ActivityTasksFieldNumber = 4;

	private static readonly FieldCodec<ActivityTask> _repeated_activityTasks_codec = FieldCodec.ForMessage<ActivityTask>(34u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> activityTasks_ = new RepeatedField<ActivityTask>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BossRushLevelData> BossRushLevelInfo => bossRushLevelInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BossRushScoreRewardData> BossRushScoreScoreRewardInfo => bossRushScoreScoreRewardInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedBuffIndices => unlockedBuffIndices_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> ActivityTasks => activityTasks_;

	public static BossRushActivityData Create()
	{
		return new BossRushActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushActivityData(BossRushActivityData other)
		: this()
	{
		bossRushLevelInfo_ = other.bossRushLevelInfo_.Clone();
		bossRushScoreScoreRewardInfo_ = other.bossRushScoreScoreRewardInfo_.Clone();
		unlockedBuffIndices_ = other.unlockedBuffIndices_.Clone();
		activityTasks_ = other.activityTasks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushActivityData Clone()
	{
		return new BossRushActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossRushActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossRushActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (!activityTasks_.Equals(other.activityTasks_))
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
		num ^= ((object)bossRushLevelInfo_).GetHashCode();
		num ^= ((object)bossRushScoreScoreRewardInfo_).GetHashCode();
		num ^= ((object)unlockedBuffIndices_).GetHashCode();
		num ^= ((object)activityTasks_).GetHashCode();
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
		bossRushLevelInfo_.WriteTo(ref output, _repeated_bossRushLevelInfo_codec);
		bossRushScoreScoreRewardInfo_.WriteTo(ref output, _repeated_bossRushScoreScoreRewardInfo_codec);
		unlockedBuffIndices_.WriteTo(ref output, _repeated_unlockedBuffIndices_codec);
		activityTasks_.WriteTo(ref output, _repeated_activityTasks_codec);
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
		num += bossRushLevelInfo_.CalculateSize(_repeated_bossRushLevelInfo_codec);
		num += bossRushScoreScoreRewardInfo_.CalculateSize(_repeated_bossRushScoreScoreRewardInfo_codec);
		num += unlockedBuffIndices_.CalculateSize(_repeated_unlockedBuffIndices_codec);
		num += activityTasks_.CalculateSize(_repeated_activityTasks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BossRushActivityData other)
	{
		if (other != null)
		{
			bossRushLevelInfo_.Add((IEnumerable<BossRushLevelData>)other.bossRushLevelInfo_);
			bossRushScoreScoreRewardInfo_.Add((IEnumerable<BossRushScoreRewardData>)other.bossRushScoreScoreRewardInfo_);
			unlockedBuffIndices_.Add((IEnumerable<int>)other.unlockedBuffIndices_);
			activityTasks_.Add((IEnumerable<ActivityTask>)other.activityTasks_);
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
			case 10u:
				bossRushLevelInfo_.AddEntriesFrom(ref input, _repeated_bossRushLevelInfo_codec);
				break;
			case 18u:
				bossRushScoreScoreRewardInfo_.AddEntriesFrom(ref input, _repeated_bossRushScoreScoreRewardInfo_codec);
				break;
			case 24u:
			case 26u:
				unlockedBuffIndices_.AddEntriesFrom(ref input, _repeated_unlockedBuffIndices_codec);
				break;
			case 34u:
				activityTasks_.AddEntriesFrom(ref input, _repeated_activityTasks_codec);
				break;
			}
		}
	}
}
