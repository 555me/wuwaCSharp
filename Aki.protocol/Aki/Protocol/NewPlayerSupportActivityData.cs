using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewPlayerSupportActivityData : IMessage<NewPlayerSupportActivityData>, IMessage, IEquatable<NewPlayerSupportActivityData>, IDeepCloneable<NewPlayerSupportActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TrialRoleInfoListFieldNumber = 1;

	private static readonly FieldCodec<NewTrialRoleInfo> _repeated_trialRoleInfoList_codec = FieldCodec.ForMessage<NewTrialRoleInfo>(10u, NewTrialRoleInfo.Parser);

	private readonly RepeatedField<NewTrialRoleInfo> trialRoleInfoList_ = new RepeatedField<NewTrialRoleInfo>();

	public const int ConditionTasksFieldNumber = 2;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(18u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	public const int CurUseTrialRoleIdFieldNumber = 3;

	private int curUseTrialRoleId_;

	public const int CurUseRoleInfoFieldNumber = 4;

	private roleInfo curUseRoleInfo_;

	public const int NewPlayerPoolFinalGachaRoleIdFieldNumber = 5;

	private int newPlayerPoolFinalGachaRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NewTrialRoleInfo> TrialRoleInfoList => trialRoleInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ConditionTasks => conditionTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurUseTrialRoleId
	{
		get
		{
			return curUseTrialRoleId_;
		}
		set
		{
			curUseTrialRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public roleInfo CurUseRoleInfo
	{
		get
		{
			return curUseRoleInfo_;
		}
		set
		{
			curUseRoleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NewPlayerPoolFinalGachaRoleId
	{
		get
		{
			return newPlayerPoolFinalGachaRoleId_;
		}
		set
		{
			newPlayerPoolFinalGachaRoleId_ = value;
		}
	}

	public static NewPlayerSupportActivityData Create()
	{
		return new NewPlayerSupportActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportActivityData(NewPlayerSupportActivityData other)
		: this()
	{
		trialRoleInfoList_ = other.trialRoleInfoList_.Clone();
		conditionTasks_ = other.conditionTasks_.Clone();
		curUseTrialRoleId_ = other.curUseTrialRoleId_;
		curUseRoleInfo_ = ((other.curUseRoleInfo_ != null) ? other.curUseRoleInfo_.Clone() : null);
		newPlayerPoolFinalGachaRoleId_ = other.newPlayerPoolFinalGachaRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportActivityData Clone()
	{
		return new NewPlayerSupportActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewPlayerSupportActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewPlayerSupportActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!trialRoleInfoList_.Equals(other.trialRoleInfoList_))
		{
			return false;
		}
		if (!conditionTasks_.Equals(other.conditionTasks_))
		{
			return false;
		}
		if (CurUseTrialRoleId != other.CurUseTrialRoleId)
		{
			return false;
		}
		if (!object.Equals(CurUseRoleInfo, other.CurUseRoleInfo))
		{
			return false;
		}
		if (NewPlayerPoolFinalGachaRoleId != other.NewPlayerPoolFinalGachaRoleId)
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
		num ^= ((object)trialRoleInfoList_).GetHashCode();
		num ^= ((object)conditionTasks_).GetHashCode();
		if (CurUseTrialRoleId != 0)
		{
			num ^= CurUseTrialRoleId.GetHashCode();
		}
		if (curUseRoleInfo_ != null)
		{
			num ^= CurUseRoleInfo.GetHashCode();
		}
		if (NewPlayerPoolFinalGachaRoleId != 0)
		{
			num ^= NewPlayerPoolFinalGachaRoleId.GetHashCode();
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
		trialRoleInfoList_.WriteTo(ref output, _repeated_trialRoleInfoList_codec);
		conditionTasks_.WriteTo(ref output, _repeated_conditionTasks_codec);
		if (CurUseTrialRoleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurUseTrialRoleId);
		}
		if (curUseRoleInfo_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)CurUseRoleInfo);
		}
		if (NewPlayerPoolFinalGachaRoleId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(NewPlayerPoolFinalGachaRoleId);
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
		num += trialRoleInfoList_.CalculateSize(_repeated_trialRoleInfoList_codec);
		num += conditionTasks_.CalculateSize(_repeated_conditionTasks_codec);
		if (CurUseTrialRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurUseTrialRoleId);
		}
		if (curUseRoleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurUseRoleInfo);
		}
		if (NewPlayerPoolFinalGachaRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewPlayerPoolFinalGachaRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewPlayerSupportActivityData other)
	{
		if (other == null)
		{
			return;
		}
		trialRoleInfoList_.Add((IEnumerable<NewTrialRoleInfo>)other.trialRoleInfoList_);
		conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
		if (other.CurUseTrialRoleId != 0)
		{
			CurUseTrialRoleId = other.CurUseTrialRoleId;
		}
		if (other.curUseRoleInfo_ != null)
		{
			if (curUseRoleInfo_ == null)
			{
				CurUseRoleInfo = new roleInfo();
			}
			CurUseRoleInfo.MergeFrom(other.CurUseRoleInfo);
		}
		if (other.NewPlayerPoolFinalGachaRoleId != 0)
		{
			NewPlayerPoolFinalGachaRoleId = other.NewPlayerPoolFinalGachaRoleId;
		}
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
				trialRoleInfoList_.AddEntriesFrom(ref input, _repeated_trialRoleInfoList_codec);
				break;
			case 18u:
				conditionTasks_.AddEntriesFrom(ref input, _repeated_conditionTasks_codec);
				break;
			case 24u:
				CurUseTrialRoleId = input.ReadInt32();
				break;
			case 34u:
				if (curUseRoleInfo_ == null)
				{
					CurUseRoleInfo = new roleInfo();
				}
				input.ReadMessage((IMessage)(object)CurUseRoleInfo);
				break;
			case 40u:
				NewPlayerPoolFinalGachaRoleId = input.ReadInt32();
				break;
			}
		}
	}
}
