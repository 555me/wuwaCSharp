using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ActivityLinkagePageData : IMessage<ActivityLinkagePageData>, IMessage, IEquatable<ActivityLinkagePageData>, IDeepCloneable<ActivityLinkagePageData>, IBufferMessage
{
	private static readonly MessageParser<ActivityLinkagePageData> _parser = new MessageParser<ActivityLinkagePageData>((Func<ActivityLinkagePageData>)(() => new ActivityLinkagePageData()));

	private UnknownFieldSet _unknownFields;

	public const int PageActivityIdFieldNumber = 1;

	private int pageActivityId_;

	public const int EndTimeFieldNumber = 2;

	private long endTime_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ActivityLinkageReward> _repeated_rewards_codec = FieldCodec.ForMessage<ActivityLinkageReward>(26u, ActivityLinkageReward.Parser);

	private readonly RepeatedField<ActivityLinkageReward> rewards_ = new RepeatedField<ActivityLinkageReward>();

	public const int ReceiveFieldNumber = 4;

	private bool receive_;

	public const int StartTimeFieldNumber = 5;

	private long startTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ActivityLinkagePageData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PageActivityId
	{
		get
		{
			return pageActivityId_;
		}
		set
		{
			pageActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityLinkageReward> Rewards => rewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Receive
	{
		get
		{
			return receive_;
		}
		set
		{
			receive_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	public static ActivityLinkagePageData Create()
	{
		return new ActivityLinkagePageData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityLinkagePageData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityLinkagePageData(ActivityLinkagePageData other)
		: this()
	{
		pageActivityId_ = other.pageActivityId_;
		endTime_ = other.endTime_;
		rewards_ = other.rewards_.Clone();
		receive_ = other.receive_;
		startTime_ = other.startTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityLinkagePageData Clone()
	{
		return new ActivityLinkagePageData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityLinkagePageData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActivityLinkagePageData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PageActivityId != other.PageActivityId)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (!rewards_.Equals(other.rewards_))
		{
			return false;
		}
		if (Receive != other.Receive)
		{
			return false;
		}
		if (StartTime != other.StartTime)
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
		if (PageActivityId != 0)
		{
			num ^= PageActivityId.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		num ^= ((object)rewards_).GetHashCode();
		if (Receive)
		{
			num ^= Receive.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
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
		if (PageActivityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PageActivityId);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(EndTime);
		}
		rewards_.WriteTo(ref output, _repeated_rewards_codec);
		if (Receive)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(Receive);
		}
		if (StartTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(StartTime);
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
		if (PageActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PageActivityId);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		num += rewards_.CalculateSize(_repeated_rewards_codec);
		if (Receive)
		{
			num += 2;
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActivityLinkagePageData other)
	{
		if (other != null)
		{
			if (other.PageActivityId != 0)
			{
				PageActivityId = other.PageActivityId;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			rewards_.Add((IEnumerable<ActivityLinkageReward>)other.rewards_);
			if (other.Receive)
			{
				Receive = other.Receive;
			}
			if (other.StartTime != 0L)
			{
				StartTime = other.StartTime;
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
				PageActivityId = input.ReadInt32();
				break;
			case 16u:
				EndTime = input.ReadInt64();
				break;
			case 26u:
				rewards_.AddEntriesFrom(ref input, _repeated_rewards_codec);
				break;
			case 32u:
				Receive = input.ReadBool();
				break;
			case 40u:
				StartTime = input.ReadInt64();
				break;
			}
		}
	}
}
