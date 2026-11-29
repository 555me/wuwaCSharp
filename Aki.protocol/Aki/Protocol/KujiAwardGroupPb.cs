using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KujiAwardGroupPb : IMessage<KujiAwardGroupPb>, IMessage, IEquatable<KujiAwardGroupPb>, IDeepCloneable<KujiAwardGroupPb>, IBufferMessage
{
	private static readonly MessageParser<KujiAwardGroupPb> _parser = new MessageParser<KujiAwardGroupPb>((Func<KujiAwardGroupPb>)(() => new KujiAwardGroupPb()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int GroupRankFieldNumber = 2;

	private int groupRank_;

	public const int RewardedAmountFieldNumber = 3;

	private int rewardedAmount_;

	public const int AllAmountFieldNumber = 4;

	private int allAmount_;

	public const int PreItemMapFieldNumber = 5;

	private static readonly Codec<int, int> _map_preItemMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 42u);

	private readonly MapField<int, int> preItemMap_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KujiAwardGroupPb> Parser => _parser;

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
	public int GroupRank
	{
		get
		{
			return groupRank_;
		}
		set
		{
			groupRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardedAmount
	{
		get
		{
			return rewardedAmount_;
		}
		set
		{
			rewardedAmount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AllAmount
	{
		get
		{
			return allAmount_;
		}
		set
		{
			allAmount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> PreItemMap => preItemMap_;

	public static KujiAwardGroupPb Create()
	{
		return new KujiAwardGroupPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KujiAwardGroupPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KujiAwardGroupPb(KujiAwardGroupPb other)
		: this()
	{
		id_ = other.id_;
		groupRank_ = other.groupRank_;
		rewardedAmount_ = other.rewardedAmount_;
		allAmount_ = other.allAmount_;
		preItemMap_ = other.preItemMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KujiAwardGroupPb Clone()
	{
		return new KujiAwardGroupPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KujiAwardGroupPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KujiAwardGroupPb other)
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
		if (GroupRank != other.GroupRank)
		{
			return false;
		}
		if (RewardedAmount != other.RewardedAmount)
		{
			return false;
		}
		if (AllAmount != other.AllAmount)
		{
			return false;
		}
		if (!PreItemMap.Equals(other.PreItemMap))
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
		if (GroupRank != 0)
		{
			num ^= GroupRank.GetHashCode();
		}
		if (RewardedAmount != 0)
		{
			num ^= RewardedAmount.GetHashCode();
		}
		if (AllAmount != 0)
		{
			num ^= AllAmount.GetHashCode();
		}
		num ^= ((object)PreItemMap).GetHashCode();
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
		if (GroupRank != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(GroupRank);
		}
		if (RewardedAmount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RewardedAmount);
		}
		if (AllAmount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(AllAmount);
		}
		preItemMap_.WriteTo(ref output, _map_preItemMap_codec);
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
		if (GroupRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupRank);
		}
		if (RewardedAmount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardedAmount);
		}
		if (AllAmount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AllAmount);
		}
		num += preItemMap_.CalculateSize(_map_preItemMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KujiAwardGroupPb other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.GroupRank != 0)
			{
				GroupRank = other.GroupRank;
			}
			if (other.RewardedAmount != 0)
			{
				RewardedAmount = other.RewardedAmount;
			}
			if (other.AllAmount != 0)
			{
				AllAmount = other.AllAmount;
			}
			preItemMap_.MergeFrom((IDictionary<int, int>)other.preItemMap_);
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
				GroupRank = input.ReadInt32();
				break;
			case 24u:
				RewardedAmount = input.ReadInt32();
				break;
			case 32u:
				AllAmount = input.ReadInt32();
				break;
			case 42u:
				preItemMap_.AddEntriesFrom(ref input, _map_preItemMap_codec);
				break;
			}
		}
	}
}
