using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GachaAccumulateRewardInfo : IMessage<GachaAccumulateRewardInfo>, IMessage, IEquatable<GachaAccumulateRewardInfo>, IDeepCloneable<GachaAccumulateRewardInfo>, IBufferMessage
{
	private static readonly MessageParser<GachaAccumulateRewardInfo> _parser = new MessageParser<GachaAccumulateRewardInfo>((Func<GachaAccumulateRewardInfo>)(() => new GachaAccumulateRewardInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int GroupIdFieldNumber = 2;

	private int groupId_;

	public const int GachaNumFieldNumber = 3;

	private int gachaNum_;

	public const int RewardContentFieldNumber = 4;

	private static readonly Codec<int, int> _map_rewardContent_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 34u);

	private readonly MapField<int, int> rewardContent_ = new MapField<int, int>();

	public const int StatusFieldNumber = 5;

	private int status_;

	public const int IsBigRewardFieldNumber = 6;

	private bool isBigReward_;

	public const int CycleCountFieldNumber = 7;

	private int cycleCount_;

	public const int CycleRewardedTimesFieldNumber = 8;

	private int cycleRewardedTimes_;

	public const int IsPreViewFieldNumber = 9;

	private bool isPreView_;

	public const int NeedAutoOpenTipsFieldNumber = 10;

	private bool needAutoOpenTips_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GachaAccumulateRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GroupId
	{
		get
		{
			return groupId_;
		}
		set
		{
			groupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GachaNum
	{
		get
		{
			return gachaNum_;
		}
		set
		{
			gachaNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> RewardContent => rewardContent_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBigReward
	{
		get
		{
			return isBigReward_;
		}
		set
		{
			isBigReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CycleCount
	{
		get
		{
			return cycleCount_;
		}
		set
		{
			cycleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CycleRewardedTimes
	{
		get
		{
			return cycleRewardedTimes_;
		}
		set
		{
			cycleRewardedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPreView
	{
		get
		{
			return isPreView_;
		}
		set
		{
			isPreView_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedAutoOpenTips
	{
		get
		{
			return needAutoOpenTips_;
		}
		set
		{
			needAutoOpenTips_ = value;
		}
	}

	public static GachaAccumulateRewardInfo Create()
	{
		return new GachaAccumulateRewardInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateRewardInfo(GachaAccumulateRewardInfo other)
		: this()
	{
		id_ = other.id_;
		groupId_ = other.groupId_;
		gachaNum_ = other.gachaNum_;
		rewardContent_ = other.rewardContent_.Clone();
		status_ = other.status_;
		isBigReward_ = other.isBigReward_;
		cycleCount_ = other.cycleCount_;
		cycleRewardedTimes_ = other.cycleRewardedTimes_;
		isPreView_ = other.isPreView_;
		needAutoOpenTips_ = other.needAutoOpenTips_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateRewardInfo Clone()
	{
		return new GachaAccumulateRewardInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaAccumulateRewardInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaAccumulateRewardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (GroupId != other.GroupId)
		{
			return false;
		}
		if (GachaNum != other.GachaNum)
		{
			return false;
		}
		if (!RewardContent.Equals(other.RewardContent))
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (IsBigReward != other.IsBigReward)
		{
			return false;
		}
		if (CycleCount != other.CycleCount)
		{
			return false;
		}
		if (CycleRewardedTimes != other.CycleRewardedTimes)
		{
			return false;
		}
		if (IsPreView != other.IsPreView)
		{
			return false;
		}
		if (NeedAutoOpenTips != other.NeedAutoOpenTips)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (GachaNum != 0)
		{
			num ^= GachaNum.GetHashCode();
		}
		num ^= ((object)RewardContent).GetHashCode();
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (IsBigReward)
		{
			num ^= IsBigReward.GetHashCode();
		}
		if (CycleCount != 0)
		{
			num ^= CycleCount.GetHashCode();
		}
		if (CycleRewardedTimes != 0)
		{
			num ^= CycleRewardedTimes.GetHashCode();
		}
		if (IsPreView)
		{
			num ^= IsPreView.GetHashCode();
		}
		if (NeedAutoOpenTips)
		{
			num ^= NeedAutoOpenTips.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (GroupId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(GroupId);
		}
		if (GachaNum != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(GachaNum);
		}
		rewardContent_.WriteTo(ref output, _map_rewardContent_codec);
		if (Status != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Status);
		}
		if (IsBigReward)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsBigReward);
		}
		if (CycleCount != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(CycleCount);
		}
		if (CycleRewardedTimes != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CycleRewardedTimes);
		}
		if (IsPreView)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsPreView);
		}
		if (NeedAutoOpenTips)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(NeedAutoOpenTips);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (GachaNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GachaNum);
		}
		num += rewardContent_.CalculateSize(_map_rewardContent_codec);
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (IsBigReward)
		{
			num += 2;
		}
		if (CycleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CycleCount);
		}
		if (CycleRewardedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CycleRewardedTimes);
		}
		if (IsPreView)
		{
			num += 2;
		}
		if (NeedAutoOpenTips)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaAccumulateRewardInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.GroupId != 0)
			{
				GroupId = other.GroupId;
			}
			if (other.GachaNum != 0)
			{
				GachaNum = other.GachaNum;
			}
			rewardContent_.MergeFrom((IDictionary<int, int>)other.rewardContent_);
			if (other.Status != 0)
			{
				Status = other.Status;
			}
			if (other.IsBigReward)
			{
				IsBigReward = other.IsBigReward;
			}
			if (other.CycleCount != 0)
			{
				CycleCount = other.CycleCount;
			}
			if (other.CycleRewardedTimes != 0)
			{
				CycleRewardedTimes = other.CycleRewardedTimes;
			}
			if (other.IsPreView)
			{
				IsPreView = other.IsPreView;
			}
			if (other.NeedAutoOpenTips)
			{
				NeedAutoOpenTips = other.NeedAutoOpenTips;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				GroupId = input.ReadInt32();
				break;
			case 24u:
				GachaNum = input.ReadInt32();
				break;
			case 34u:
				rewardContent_.AddEntriesFrom(ref input, _map_rewardContent_codec);
				break;
			case 40u:
				Status = input.ReadInt32();
				break;
			case 48u:
				IsBigReward = input.ReadBool();
				break;
			case 56u:
				CycleCount = input.ReadInt32();
				break;
			case 64u:
				CycleRewardedTimes = input.ReadInt32();
				break;
			case 72u:
				IsPreView = input.ReadBool();
				break;
			case 80u:
				NeedAutoOpenTips = input.ReadBool();
				break;
			}
		}
	}
}
