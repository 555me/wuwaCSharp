using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FishingActivityInfo : IMessage<FishingActivityInfo>, IMessage, IEquatable<FishingActivityInfo>, IDeepCloneable<FishingActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LimitActivityTasksFieldNumber = 1;

	private static readonly FieldCodec<ActivityTask> _repeated_limitActivityTasks_codec = FieldCodec.ForMessage<ActivityTask>(10u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> limitActivityTasks_ = new RepeatedField<ActivityTask>();

	public const int MilestoneRewardedFieldNumber = 2;

	private static readonly Codec<int, SignState> _map_milestoneRewarded_codec = new Codec<int, SignState>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForEnum<SignState>(16u, (Func<SignState, int>)((SignState x) => (int)x), (Func<int, SignState>)((int x) => (SignState)x), SignState.Lock), 18u);

	private readonly MapField<int, SignState> milestoneRewarded_ = new MapField<int, SignState>();

	public const int LimitedStartTimeFieldNumber = 3;

	private long limitedStartTime_;

	public const int LimitedEndTimeFieldNumber = 4;

	private long limitedEndTime_;

	public const int MilestoneItemNumFieldNumber = 5;

	private int milestoneItemNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> LimitActivityTasks => limitActivityTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, SignState> MilestoneRewarded => milestoneRewarded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitedStartTime
	{
		get
		{
			return limitedStartTime_;
		}
		set
		{
			limitedStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitedEndTime
	{
		get
		{
			return limitedEndTime_;
		}
		set
		{
			limitedEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MilestoneItemNum
	{
		get
		{
			return milestoneItemNum_;
		}
		set
		{
			milestoneItemNum_ = value;
		}
	}

	public static FishingActivityInfo Create()
	{
		return new FishingActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingActivityInfo(FishingActivityInfo other)
		: this()
	{
		limitActivityTasks_ = other.limitActivityTasks_.Clone();
		milestoneRewarded_ = other.milestoneRewarded_.Clone();
		limitedStartTime_ = other.limitedStartTime_;
		limitedEndTime_ = other.limitedEndTime_;
		milestoneItemNum_ = other.milestoneItemNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingActivityInfo Clone()
	{
		return new FishingActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!limitActivityTasks_.Equals(other.limitActivityTasks_))
		{
			return false;
		}
		if (!MilestoneRewarded.Equals(other.MilestoneRewarded))
		{
			return false;
		}
		if (LimitedStartTime != other.LimitedStartTime)
		{
			return false;
		}
		if (LimitedEndTime != other.LimitedEndTime)
		{
			return false;
		}
		if (MilestoneItemNum != other.MilestoneItemNum)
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
		num ^= ((object)limitActivityTasks_).GetHashCode();
		num ^= ((object)MilestoneRewarded).GetHashCode();
		if (LimitedStartTime != 0L)
		{
			num ^= LimitedStartTime.GetHashCode();
		}
		if (LimitedEndTime != 0L)
		{
			num ^= LimitedEndTime.GetHashCode();
		}
		if (MilestoneItemNum != 0)
		{
			num ^= MilestoneItemNum.GetHashCode();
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
		limitActivityTasks_.WriteTo(ref output, _repeated_limitActivityTasks_codec);
		milestoneRewarded_.WriteTo(ref output, _map_milestoneRewarded_codec);
		if (LimitedStartTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(LimitedStartTime);
		}
		if (LimitedEndTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(LimitedEndTime);
		}
		if (MilestoneItemNum != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(MilestoneItemNum);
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
		num += limitActivityTasks_.CalculateSize(_repeated_limitActivityTasks_codec);
		num += milestoneRewarded_.CalculateSize(_map_milestoneRewarded_codec);
		if (LimitedStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitedStartTime);
		}
		if (LimitedEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitedEndTime);
		}
		if (MilestoneItemNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MilestoneItemNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingActivityInfo other)
	{
		if (other != null)
		{
			limitActivityTasks_.Add((IEnumerable<ActivityTask>)other.limitActivityTasks_);
			milestoneRewarded_.MergeFrom((IDictionary<int, SignState>)other.milestoneRewarded_);
			if (other.LimitedStartTime != 0L)
			{
				LimitedStartTime = other.LimitedStartTime;
			}
			if (other.LimitedEndTime != 0L)
			{
				LimitedEndTime = other.LimitedEndTime;
			}
			if (other.MilestoneItemNum != 0)
			{
				MilestoneItemNum = other.MilestoneItemNum;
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
			case 10u:
				limitActivityTasks_.AddEntriesFrom(ref input, _repeated_limitActivityTasks_codec);
				break;
			case 18u:
				milestoneRewarded_.AddEntriesFrom(ref input, _map_milestoneRewarded_codec);
				break;
			case 24u:
				LimitedStartTime = input.ReadInt64();
				break;
			case 32u:
				LimitedEndTime = input.ReadInt64();
				break;
			case 40u:
				MilestoneItemNum = input.ReadInt32();
				break;
			}
		}
	}
}
