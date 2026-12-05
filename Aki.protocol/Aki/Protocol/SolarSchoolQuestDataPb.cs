using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolQuestDataPb : IMessage<SolarSchoolQuestDataPb>, IMessage, IEquatable<SolarSchoolQuestDataPb>, IDeepCloneable<SolarSchoolQuestDataPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int QuestListFieldNumber = 1;

	private static readonly FieldCodec<SolarSchoolOneQuestPb> _repeated_questList_codec = FieldCodec.ForMessage<SolarSchoolOneQuestPb>(10u, SolarSchoolOneQuestPb.Parser);

	private readonly RepeatedField<SolarSchoolOneQuestPb> questList_ = new RepeatedField<SolarSchoolOneQuestPb>();

	public const int CompletedNodeBitFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_completedNodeBit_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> completedNodeBit_ = new RepeatedField<long>();

	public const int PendingNodeIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_pendingNodeId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> pendingNodeId_ = new RepeatedField<int>();

	public const int RewardedSolarSchoolQuestBitFieldNumber = 4;

	private long rewardedSolarSchoolQuestBit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolOneQuestPb> QuestList => questList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> CompletedNodeBit => completedNodeBit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PendingNodeId => pendingNodeId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RewardedSolarSchoolQuestBit
	{
		get
		{
			return rewardedSolarSchoolQuestBit_;
		}
		set
		{
			rewardedSolarSchoolQuestBit_ = value;
		}
	}

	public static SolarSchoolQuestDataPb Create()
	{
		return new SolarSchoolQuestDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolQuestDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolQuestDataPb(SolarSchoolQuestDataPb other)
		: this()
	{
		questList_ = other.questList_.Clone();
		completedNodeBit_ = other.completedNodeBit_.Clone();
		pendingNodeId_ = other.pendingNodeId_.Clone();
		rewardedSolarSchoolQuestBit_ = other.rewardedSolarSchoolQuestBit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolQuestDataPb Clone()
	{
		return new SolarSchoolQuestDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolQuestDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolQuestDataPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!questList_.Equals(other.questList_))
		{
			return false;
		}
		if (!completedNodeBit_.Equals(other.completedNodeBit_))
		{
			return false;
		}
		if (!pendingNodeId_.Equals(other.pendingNodeId_))
		{
			return false;
		}
		if (RewardedSolarSchoolQuestBit != other.RewardedSolarSchoolQuestBit)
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
		num ^= ((object)questList_).GetHashCode();
		num ^= ((object)completedNodeBit_).GetHashCode();
		num ^= ((object)pendingNodeId_).GetHashCode();
		if (RewardedSolarSchoolQuestBit != 0L)
		{
			num ^= RewardedSolarSchoolQuestBit.GetHashCode();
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
		questList_.WriteTo(ref output, _repeated_questList_codec);
		completedNodeBit_.WriteTo(ref output, _repeated_completedNodeBit_codec);
		pendingNodeId_.WriteTo(ref output, _repeated_pendingNodeId_codec);
		if (RewardedSolarSchoolQuestBit != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(RewardedSolarSchoolQuestBit);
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
		num += questList_.CalculateSize(_repeated_questList_codec);
		num += completedNodeBit_.CalculateSize(_repeated_completedNodeBit_codec);
		num += pendingNodeId_.CalculateSize(_repeated_pendingNodeId_codec);
		if (RewardedSolarSchoolQuestBit != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RewardedSolarSchoolQuestBit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolQuestDataPb other)
	{
		if (other != null)
		{
			questList_.Add((IEnumerable<SolarSchoolOneQuestPb>)other.questList_);
			completedNodeBit_.Add((IEnumerable<long>)other.completedNodeBit_);
			pendingNodeId_.Add((IEnumerable<int>)other.pendingNodeId_);
			if (other.RewardedSolarSchoolQuestBit != 0L)
			{
				RewardedSolarSchoolQuestBit = other.RewardedSolarSchoolQuestBit;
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
				questList_.AddEntriesFrom(ref input, _repeated_questList_codec);
				break;
			case 16u:
			case 18u:
				completedNodeBit_.AddEntriesFrom(ref input, _repeated_completedNodeBit_codec);
				break;
			case 24u:
			case 26u:
				pendingNodeId_.AddEntriesFrom(ref input, _repeated_pendingNodeId_codec);
				break;
			case 32u:
				RewardedSolarSchoolQuestBit = input.ReadInt64();
				break;
			}
		}
	}
}
