using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EdgeRunnerActivityInfo : IMessage<EdgeRunnerActivityInfo>, IMessage, IEquatable<EdgeRunnerActivityInfo>, IDeepCloneable<EdgeRunnerActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EdgeRunnerFunctionIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_edgeRunnerFunctionIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> edgeRunnerFunctionIds_ = new RepeatedField<int>();

	public const int RewardScoreIdFieldNumber = 2;

	private int rewardScoreId_;

	public const int EdgeRunnerLordGymPassRecordsFieldNumber = 3;

	private static readonly FieldCodec<EdgeRunnerLordGymPassRecord> _repeated_edgeRunnerLordGymPassRecords_codec = FieldCodec.ForMessage<EdgeRunnerLordGymPassRecord>(26u, EdgeRunnerLordGymPassRecord.Parser);

	private readonly RepeatedField<EdgeRunnerLordGymPassRecord> edgeRunnerLordGymPassRecords_ = new RepeatedField<EdgeRunnerLordGymPassRecord>();

	public const int ConditionTasksFieldNumber = 4;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(34u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	public const int PreUnlockIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_preUnlockIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> preUnlockIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EdgeRunnerFunctionIds => edgeRunnerFunctionIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardScoreId
	{
		get
		{
			return rewardScoreId_;
		}
		set
		{
			rewardScoreId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EdgeRunnerLordGymPassRecord> EdgeRunnerLordGymPassRecords => edgeRunnerLordGymPassRecords_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ConditionTasks => conditionTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PreUnlockIds => preUnlockIds_;

	public static EdgeRunnerActivityInfo Create()
	{
		return new EdgeRunnerActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerActivityInfo(EdgeRunnerActivityInfo other)
		: this()
	{
		edgeRunnerFunctionIds_ = other.edgeRunnerFunctionIds_.Clone();
		rewardScoreId_ = other.rewardScoreId_;
		edgeRunnerLordGymPassRecords_ = other.edgeRunnerLordGymPassRecords_.Clone();
		conditionTasks_ = other.conditionTasks_.Clone();
		preUnlockIds_ = other.preUnlockIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerActivityInfo Clone()
	{
		return new EdgeRunnerActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EdgeRunnerActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EdgeRunnerActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!edgeRunnerFunctionIds_.Equals(other.edgeRunnerFunctionIds_))
		{
			return false;
		}
		if (RewardScoreId != other.RewardScoreId)
		{
			return false;
		}
		if (!edgeRunnerLordGymPassRecords_.Equals(other.edgeRunnerLordGymPassRecords_))
		{
			return false;
		}
		if (!conditionTasks_.Equals(other.conditionTasks_))
		{
			return false;
		}
		if (!preUnlockIds_.Equals(other.preUnlockIds_))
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
		num ^= ((object)edgeRunnerFunctionIds_).GetHashCode();
		if (RewardScoreId != 0)
		{
			num ^= RewardScoreId.GetHashCode();
		}
		num ^= ((object)edgeRunnerLordGymPassRecords_).GetHashCode();
		num ^= ((object)conditionTasks_).GetHashCode();
		num ^= ((object)preUnlockIds_).GetHashCode();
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
		edgeRunnerFunctionIds_.WriteTo(ref output, _repeated_edgeRunnerFunctionIds_codec);
		if (RewardScoreId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RewardScoreId);
		}
		edgeRunnerLordGymPassRecords_.WriteTo(ref output, _repeated_edgeRunnerLordGymPassRecords_codec);
		conditionTasks_.WriteTo(ref output, _repeated_conditionTasks_codec);
		preUnlockIds_.WriteTo(ref output, _repeated_preUnlockIds_codec);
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
		num += edgeRunnerFunctionIds_.CalculateSize(_repeated_edgeRunnerFunctionIds_codec);
		if (RewardScoreId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardScoreId);
		}
		num += edgeRunnerLordGymPassRecords_.CalculateSize(_repeated_edgeRunnerLordGymPassRecords_codec);
		num += conditionTasks_.CalculateSize(_repeated_conditionTasks_codec);
		num += preUnlockIds_.CalculateSize(_repeated_preUnlockIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EdgeRunnerActivityInfo other)
	{
		if (other != null)
		{
			edgeRunnerFunctionIds_.Add((IEnumerable<int>)other.edgeRunnerFunctionIds_);
			if (other.RewardScoreId != 0)
			{
				RewardScoreId = other.RewardScoreId;
			}
			edgeRunnerLordGymPassRecords_.Add((IEnumerable<EdgeRunnerLordGymPassRecord>)other.edgeRunnerLordGymPassRecords_);
			conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
			preUnlockIds_.Add((IEnumerable<int>)other.preUnlockIds_);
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
				edgeRunnerFunctionIds_.AddEntriesFrom(ref input, _repeated_edgeRunnerFunctionIds_codec);
				break;
			case 16u:
				RewardScoreId = input.ReadInt32();
				break;
			case 26u:
				edgeRunnerLordGymPassRecords_.AddEntriesFrom(ref input, _repeated_edgeRunnerLordGymPassRecords_codec);
				break;
			case 34u:
				conditionTasks_.AddEntriesFrom(ref input, _repeated_conditionTasks_codec);
				break;
			case 40u:
			case 42u:
				preUnlockIds_.AddEntriesFrom(ref input, _repeated_preUnlockIds_codec);
				break;
			}
		}
	}
}
