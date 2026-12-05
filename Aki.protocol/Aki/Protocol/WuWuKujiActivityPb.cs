using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class WuWuKujiActivityPb : IMessage<WuWuKujiActivityPb>, IMessage, IEquatable<WuWuKujiActivityPb>, IDeepCloneable<WuWuKujiActivityPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int KujiIdFieldNumber = 2;

	private int kujiId_;

	public const int KujiAwardGroupInfoFieldNumber = 3;

	private static readonly FieldCodec<KujiAwardGroupPb> _repeated_kujiAwardGroupInfo_codec = FieldCodec.ForMessage<KujiAwardGroupPb>(26u, KujiAwardGroupPb.Parser);

	private readonly RepeatedField<KujiAwardGroupPb> kujiAwardGroupInfo_ = new RepeatedField<KujiAwardGroupPb>();

	public const int CostItemIdFieldNumber = 4;

	private int costItemId_;

	public const int CostItemCountFieldNumber = 5;

	private int costItemCount_;

	public const int QuestFinishedCountFieldNumber = 6;

	private int questFinishedCount_;

	public const int QuestTotalCountFieldNumber = 7;

	private int questTotalCount_;

	public const int QuestIdFieldNumber = 8;

	private int questId_;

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
	public int KujiId
	{
		get
		{
			return kujiId_;
		}
		set
		{
			kujiId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KujiAwardGroupPb> KujiAwardGroupInfo => kujiAwardGroupInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CostItemId
	{
		get
		{
			return costItemId_;
		}
		set
		{
			costItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CostItemCount
	{
		get
		{
			return costItemCount_;
		}
		set
		{
			costItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuestFinishedCount
	{
		get
		{
			return questFinishedCount_;
		}
		set
		{
			questFinishedCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuestTotalCount
	{
		get
		{
			return questTotalCount_;
		}
		set
		{
			questTotalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuestId
	{
		get
		{
			return questId_;
		}
		set
		{
			questId_ = value;
		}
	}

	public static WuWuKujiActivityPb Create()
	{
		return new WuWuKujiActivityPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WuWuKujiActivityPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WuWuKujiActivityPb(WuWuKujiActivityPb other)
		: this()
	{
		activityId_ = other.activityId_;
		kujiId_ = other.kujiId_;
		kujiAwardGroupInfo_ = other.kujiAwardGroupInfo_.Clone();
		costItemId_ = other.costItemId_;
		costItemCount_ = other.costItemCount_;
		questFinishedCount_ = other.questFinishedCount_;
		questTotalCount_ = other.questTotalCount_;
		questId_ = other.questId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WuWuKujiActivityPb Clone()
	{
		return new WuWuKujiActivityPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WuWuKujiActivityPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WuWuKujiActivityPb other)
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
		if (KujiId != other.KujiId)
		{
			return false;
		}
		if (!kujiAwardGroupInfo_.Equals(other.kujiAwardGroupInfo_))
		{
			return false;
		}
		if (CostItemId != other.CostItemId)
		{
			return false;
		}
		if (CostItemCount != other.CostItemCount)
		{
			return false;
		}
		if (QuestFinishedCount != other.QuestFinishedCount)
		{
			return false;
		}
		if (QuestTotalCount != other.QuestTotalCount)
		{
			return false;
		}
		if (QuestId != other.QuestId)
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
		if (KujiId != 0)
		{
			num ^= KujiId.GetHashCode();
		}
		num ^= ((object)kujiAwardGroupInfo_).GetHashCode();
		if (CostItemId != 0)
		{
			num ^= CostItemId.GetHashCode();
		}
		if (CostItemCount != 0)
		{
			num ^= CostItemCount.GetHashCode();
		}
		if (QuestFinishedCount != 0)
		{
			num ^= QuestFinishedCount.GetHashCode();
		}
		if (QuestTotalCount != 0)
		{
			num ^= QuestTotalCount.GetHashCode();
		}
		if (QuestId != 0)
		{
			num ^= QuestId.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ActivityId);
		}
		if (KujiId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(KujiId);
		}
		kujiAwardGroupInfo_.WriteTo(ref output, _repeated_kujiAwardGroupInfo_codec);
		if (CostItemId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CostItemId);
		}
		if (CostItemCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(CostItemCount);
		}
		if (QuestFinishedCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(QuestFinishedCount);
		}
		if (QuestTotalCount != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(QuestTotalCount);
		}
		if (QuestId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(QuestId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (KujiId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KujiId);
		}
		num += kujiAwardGroupInfo_.CalculateSize(_repeated_kujiAwardGroupInfo_codec);
		if (CostItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostItemId);
		}
		if (CostItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostItemCount);
		}
		if (QuestFinishedCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestFinishedCount);
		}
		if (QuestTotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestTotalCount);
		}
		if (QuestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WuWuKujiActivityPb other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.KujiId != 0)
			{
				KujiId = other.KujiId;
			}
			kujiAwardGroupInfo_.Add((IEnumerable<KujiAwardGroupPb>)other.kujiAwardGroupInfo_);
			if (other.CostItemId != 0)
			{
				CostItemId = other.CostItemId;
			}
			if (other.CostItemCount != 0)
			{
				CostItemCount = other.CostItemCount;
			}
			if (other.QuestFinishedCount != 0)
			{
				QuestFinishedCount = other.QuestFinishedCount;
			}
			if (other.QuestTotalCount != 0)
			{
				QuestTotalCount = other.QuestTotalCount;
			}
			if (other.QuestId != 0)
			{
				QuestId = other.QuestId;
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
				ActivityId = input.ReadInt32();
				break;
			case 16u:
				KujiId = input.ReadInt32();
				break;
			case 26u:
				kujiAwardGroupInfo_.AddEntriesFrom(ref input, _repeated_kujiAwardGroupInfo_codec);
				break;
			case 32u:
				CostItemId = input.ReadInt32();
				break;
			case 40u:
				CostItemCount = input.ReadInt32();
				break;
			case 48u:
				QuestFinishedCount = input.ReadInt32();
				break;
			case 56u:
				QuestTotalCount = input.ReadInt32();
				break;
			case 64u:
				QuestId = input.ReadInt32();
				break;
			}
		}
	}
}
