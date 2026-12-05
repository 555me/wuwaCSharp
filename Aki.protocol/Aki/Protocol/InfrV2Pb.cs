using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InfrV2Pb : IMessage<InfrV2Pb>, IMessage, IEquatable<InfrV2Pb>, IDeepCloneable<InfrV2Pb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FireInfoFieldNumber = 1;

	private InfrV2FirePb fireInfo_;

	public const int TreeInfoFieldNumber = 2;

	private InfrV2TreePb treeInfo_;

	public const int RewardScoreIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_rewardScoreIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> rewardScoreIds_ = new RepeatedField<int>();

	public const int ConditionTasksFieldNumber = 4;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(34u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	public const int TreeFinishCondFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_treeFinishCond_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> treeFinishCond_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2FirePb FireInfo
	{
		get
		{
			return fireInfo_;
		}
		set
		{
			fireInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2TreePb TreeInfo
	{
		get
		{
			return treeInfo_;
		}
		set
		{
			treeInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardScoreIds => rewardScoreIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ConditionTasks => conditionTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TreeFinishCond => treeFinishCond_;

	public static InfrV2Pb Create()
	{
		return new InfrV2Pb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2Pb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2Pb(InfrV2Pb other)
		: this()
	{
		fireInfo_ = ((other.fireInfo_ != null) ? other.fireInfo_.Clone() : null);
		treeInfo_ = ((other.treeInfo_ != null) ? other.treeInfo_.Clone() : null);
		rewardScoreIds_ = other.rewardScoreIds_.Clone();
		conditionTasks_ = other.conditionTasks_.Clone();
		treeFinishCond_ = other.treeFinishCond_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2Pb Clone()
	{
		return new InfrV2Pb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrV2Pb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrV2Pb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FireInfo, other.FireInfo))
		{
			return false;
		}
		if (!object.Equals(TreeInfo, other.TreeInfo))
		{
			return false;
		}
		if (!rewardScoreIds_.Equals(other.rewardScoreIds_))
		{
			return false;
		}
		if (!conditionTasks_.Equals(other.conditionTasks_))
		{
			return false;
		}
		if (!treeFinishCond_.Equals(other.treeFinishCond_))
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
		if (fireInfo_ != null)
		{
			num ^= FireInfo.GetHashCode();
		}
		if (treeInfo_ != null)
		{
			num ^= TreeInfo.GetHashCode();
		}
		num ^= ((object)rewardScoreIds_).GetHashCode();
		num ^= ((object)conditionTasks_).GetHashCode();
		num ^= ((object)treeFinishCond_).GetHashCode();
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
		if (fireInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)FireInfo);
		}
		if (treeInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)TreeInfo);
		}
		rewardScoreIds_.WriteTo(ref output, _repeated_rewardScoreIds_codec);
		conditionTasks_.WriteTo(ref output, _repeated_conditionTasks_codec);
		treeFinishCond_.WriteTo(ref output, _repeated_treeFinishCond_codec);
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
		if (fireInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FireInfo);
		}
		if (treeInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TreeInfo);
		}
		num += rewardScoreIds_.CalculateSize(_repeated_rewardScoreIds_codec);
		num += conditionTasks_.CalculateSize(_repeated_conditionTasks_codec);
		num += treeFinishCond_.CalculateSize(_repeated_treeFinishCond_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrV2Pb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.fireInfo_ != null)
		{
			if (fireInfo_ == null)
			{
				FireInfo = new InfrV2FirePb();
			}
			FireInfo.MergeFrom(other.FireInfo);
		}
		if (other.treeInfo_ != null)
		{
			if (treeInfo_ == null)
			{
				TreeInfo = new InfrV2TreePb();
			}
			TreeInfo.MergeFrom(other.TreeInfo);
		}
		rewardScoreIds_.Add((IEnumerable<int>)other.rewardScoreIds_);
		conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
		treeFinishCond_.Add((IEnumerable<int>)other.treeFinishCond_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (fireInfo_ == null)
				{
					FireInfo = new InfrV2FirePb();
				}
				input.ReadMessage((IMessage)(object)FireInfo);
				break;
			case 18u:
				if (treeInfo_ == null)
				{
					TreeInfo = new InfrV2TreePb();
				}
				input.ReadMessage((IMessage)(object)TreeInfo);
				break;
			case 24u:
			case 26u:
				rewardScoreIds_.AddEntriesFrom(ref input, _repeated_rewardScoreIds_codec);
				break;
			case 34u:
				conditionTasks_.AddEntriesFrom(ref input, _repeated_conditionTasks_codec);
				break;
			case 40u:
			case 42u:
				treeFinishCond_.AddEntriesFrom(ref input, _repeated_treeFinishCond_codec);
				break;
			}
		}
	}
}
