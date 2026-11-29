using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoItemRewardPanelPbData : IMessage<KurotatoItemRewardPanelPbData>, IMessage, IEquatable<KurotatoItemRewardPanelPbData>, IDeepCloneable<KurotatoItemRewardPanelPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RewardItemDatasFieldNumber = 1;

	private static readonly FieldCodec<KurotatoItemRewardPbData> _repeated_rewardItemDatas_codec = FieldCodec.ForMessage<KurotatoItemRewardPbData>(10u, KurotatoItemRewardPbData.Parser);

	private readonly RepeatedField<KurotatoItemRewardPbData> rewardItemDatas_ = new RepeatedField<KurotatoItemRewardPbData>();

	public const int RefreshCostFieldNumber = 2;

	private int refreshCost_;

	public const int RewardIndexFieldNumber = 3;

	private int rewardIndex_;

	public const int TotalRewardCountFieldNumber = 4;

	private int totalRewardCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KurotatoItemRewardPbData> RewardItemDatas => rewardItemDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshCost
	{
		get
		{
			return refreshCost_;
		}
		set
		{
			refreshCost_ = value;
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
	public int TotalRewardCount
	{
		get
		{
			return totalRewardCount_;
		}
		set
		{
			totalRewardCount_ = value;
		}
	}

	public static KurotatoItemRewardPanelPbData Create()
	{
		return new KurotatoItemRewardPanelPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoItemRewardPanelPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoItemRewardPanelPbData(KurotatoItemRewardPanelPbData other)
		: this()
	{
		rewardItemDatas_ = other.rewardItemDatas_.Clone();
		refreshCost_ = other.refreshCost_;
		rewardIndex_ = other.rewardIndex_;
		totalRewardCount_ = other.totalRewardCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoItemRewardPanelPbData Clone()
	{
		return new KurotatoItemRewardPanelPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoItemRewardPanelPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoItemRewardPanelPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rewardItemDatas_.Equals(other.rewardItemDatas_))
		{
			return false;
		}
		if (RefreshCost != other.RefreshCost)
		{
			return false;
		}
		if (RewardIndex != other.RewardIndex)
		{
			return false;
		}
		if (TotalRewardCount != other.TotalRewardCount)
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
		num ^= ((object)rewardItemDatas_).GetHashCode();
		if (RefreshCost != 0)
		{
			num ^= RefreshCost.GetHashCode();
		}
		if (RewardIndex != 0)
		{
			num ^= RewardIndex.GetHashCode();
		}
		if (TotalRewardCount != 0)
		{
			num ^= TotalRewardCount.GetHashCode();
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
		rewardItemDatas_.WriteTo(ref output, _repeated_rewardItemDatas_codec);
		if (RefreshCost != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RefreshCost);
		}
		if (RewardIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RewardIndex);
		}
		if (TotalRewardCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TotalRewardCount);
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
		num += rewardItemDatas_.CalculateSize(_repeated_rewardItemDatas_codec);
		if (RefreshCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshCost);
		}
		if (RewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIndex);
		}
		if (TotalRewardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalRewardCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoItemRewardPanelPbData other)
	{
		if (other != null)
		{
			rewardItemDatas_.Add((IEnumerable<KurotatoItemRewardPbData>)other.rewardItemDatas_);
			if (other.RefreshCost != 0)
			{
				RefreshCost = other.RefreshCost;
			}
			if (other.RewardIndex != 0)
			{
				RewardIndex = other.RewardIndex;
			}
			if (other.TotalRewardCount != 0)
			{
				TotalRewardCount = other.TotalRewardCount;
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
				rewardItemDatas_.AddEntriesFrom(ref input, _repeated_rewardItemDatas_codec);
				break;
			case 16u:
				RefreshCost = input.ReadInt32();
				break;
			case 24u:
				RewardIndex = input.ReadInt32();
				break;
			case 32u:
				TotalRewardCount = input.ReadInt32();
				break;
			}
		}
	}
}
