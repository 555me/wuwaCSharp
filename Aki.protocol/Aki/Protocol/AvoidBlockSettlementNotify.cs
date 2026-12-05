using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AvoidBlockSettlementNotify)]
public sealed class AvoidBlockSettlementNotify : IMessage<AvoidBlockSettlementNotify>, IMessage, IEquatable<AvoidBlockSettlementNotify>, IDeepCloneable<AvoidBlockSettlementNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 12;

	private int instId_;

	public const int WinFieldNumber = 2;

	private bool win_;

	public const int IsFirstPassFieldNumber = 14;

	private bool isFirstPass_;

	public const int HistoryScoreFieldNumber = 9;

	private int historyScore_;

	public const int RewardItemMapFieldNumber = 8;

	private static readonly Codec<int, int> _map_rewardItemMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 66u);

	private readonly MapField<int, int> rewardItemMap_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Win
	{
		get
		{
			return win_;
		}
		set
		{
			win_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFirstPass
	{
		get
		{
			return isFirstPass_;
		}
		set
		{
			isFirstPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HistoryScore
	{
		get
		{
			return historyScore_;
		}
		set
		{
			historyScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> RewardItemMap => rewardItemMap_;

	public static AvoidBlockSettlementNotify Create()
	{
		return new AvoidBlockSettlementNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvoidBlockSettlementNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvoidBlockSettlementNotify(AvoidBlockSettlementNotify other)
		: this()
	{
		instId_ = other.instId_;
		win_ = other.win_;
		isFirstPass_ = other.isFirstPass_;
		historyScore_ = other.historyScore_;
		rewardItemMap_ = other.rewardItemMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvoidBlockSettlementNotify Clone()
	{
		return new AvoidBlockSettlementNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AvoidBlockSettlementNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AvoidBlockSettlementNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (Win != other.Win)
		{
			return false;
		}
		if (IsFirstPass != other.IsFirstPass)
		{
			return false;
		}
		if (HistoryScore != other.HistoryScore)
		{
			return false;
		}
		if (!RewardItemMap.Equals(other.RewardItemMap))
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (Win)
		{
			num ^= Win.GetHashCode();
		}
		if (IsFirstPass)
		{
			num ^= IsFirstPass.GetHashCode();
		}
		if (HistoryScore != 0)
		{
			num ^= HistoryScore.GetHashCode();
		}
		num ^= ((object)RewardItemMap).GetHashCode();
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
		if (Win)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Win);
		}
		rewardItemMap_.WriteTo(ref output, _map_rewardItemMap_codec);
		if (HistoryScore != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(HistoryScore);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(InstId);
		}
		if (IsFirstPass)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsFirstPass);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (Win)
		{
			num += 2;
		}
		if (IsFirstPass)
		{
			num += 2;
		}
		if (HistoryScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HistoryScore);
		}
		num += rewardItemMap_.CalculateSize(_map_rewardItemMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AvoidBlockSettlementNotify other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.Win)
			{
				Win = other.Win;
			}
			if (other.IsFirstPass)
			{
				IsFirstPass = other.IsFirstPass;
			}
			if (other.HistoryScore != 0)
			{
				HistoryScore = other.HistoryScore;
			}
			rewardItemMap_.MergeFrom((IDictionary<int, int>)other.rewardItemMap_);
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
			case 16u:
				Win = input.ReadBool();
				break;
			case 66u:
				rewardItemMap_.AddEntriesFrom(ref input, _map_rewardItemMap_codec);
				break;
			case 72u:
				HistoryScore = input.ReadInt32();
				break;
			case 96u:
				InstId = input.ReadInt32();
				break;
			case 112u:
				IsFirstPass = input.ReadBool();
				break;
			}
		}
	}
}
