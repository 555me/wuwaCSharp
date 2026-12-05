using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RewardGainingPanelInfo : IMessage<RewardGainingPanelInfo>, IMessage, IEquatable<RewardGainingPanelInfo>, IDeepCloneable<RewardGainingPanelInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GainingGroupIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_gainingGroupIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> gainingGroupIds_ = new RepeatedField<int>();

	public const int RefreshCostFieldNumber = 2;

	private int refreshCost_;

	public const int RemainRefreshTimesFieldNumber = 3;

	private int remainRefreshTimes_;

	public const int TotalRefreshTimesFieldNumber = 4;

	private int totalRefreshTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GainingGroupIds => gainingGroupIds_;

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
	public int RemainRefreshTimes
	{
		get
		{
			return remainRefreshTimes_;
		}
		set
		{
			remainRefreshTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalRefreshTimes
	{
		get
		{
			return totalRefreshTimes_;
		}
		set
		{
			totalRefreshTimes_ = value;
		}
	}

	public static RewardGainingPanelInfo Create()
	{
		return new RewardGainingPanelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RewardGainingPanelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RewardGainingPanelInfo(RewardGainingPanelInfo other)
		: this()
	{
		gainingGroupIds_ = other.gainingGroupIds_.Clone();
		refreshCost_ = other.refreshCost_;
		remainRefreshTimes_ = other.remainRefreshTimes_;
		totalRefreshTimes_ = other.totalRefreshTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RewardGainingPanelInfo Clone()
	{
		return new RewardGainingPanelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RewardGainingPanelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RewardGainingPanelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!gainingGroupIds_.Equals(other.gainingGroupIds_))
		{
			return false;
		}
		if (RefreshCost != other.RefreshCost)
		{
			return false;
		}
		if (RemainRefreshTimes != other.RemainRefreshTimes)
		{
			return false;
		}
		if (TotalRefreshTimes != other.TotalRefreshTimes)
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
		num ^= ((object)gainingGroupIds_).GetHashCode();
		if (RefreshCost != 0)
		{
			num ^= RefreshCost.GetHashCode();
		}
		if (RemainRefreshTimes != 0)
		{
			num ^= RemainRefreshTimes.GetHashCode();
		}
		if (TotalRefreshTimes != 0)
		{
			num ^= TotalRefreshTimes.GetHashCode();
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
		gainingGroupIds_.WriteTo(ref output, _repeated_gainingGroupIds_codec);
		if (RefreshCost != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RefreshCost);
		}
		if (RemainRefreshTimes != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RemainRefreshTimes);
		}
		if (TotalRefreshTimes != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TotalRefreshTimes);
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
		num += gainingGroupIds_.CalculateSize(_repeated_gainingGroupIds_codec);
		if (RefreshCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshCost);
		}
		if (RemainRefreshTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainRefreshTimes);
		}
		if (TotalRefreshTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalRefreshTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RewardGainingPanelInfo other)
	{
		if (other != null)
		{
			gainingGroupIds_.Add((IEnumerable<int>)other.gainingGroupIds_);
			if (other.RefreshCost != 0)
			{
				RefreshCost = other.RefreshCost;
			}
			if (other.RemainRefreshTimes != 0)
			{
				RemainRefreshTimes = other.RemainRefreshTimes;
			}
			if (other.TotalRefreshTimes != 0)
			{
				TotalRefreshTimes = other.TotalRefreshTimes;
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
			case 10u:
				gainingGroupIds_.AddEntriesFrom(ref input, _repeated_gainingGroupIds_codec);
				break;
			case 16u:
				RefreshCost = input.ReadInt32();
				break;
			case 24u:
				RemainRefreshTimes = input.ReadInt32();
				break;
			case 32u:
				TotalRefreshTimes = input.ReadInt32();
				break;
			}
		}
	}
}
