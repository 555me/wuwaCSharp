using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchUpdatePlayerInfoNotify)]
public sealed class FloroRanchUpdatePlayerInfoNotify : IMessage<FloroRanchUpdatePlayerInfoNotify>, IMessage, IEquatable<FloroRanchUpdatePlayerInfoNotify>, IDeepCloneable<FloroRanchUpdatePlayerInfoNotify>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		UnlockCard = 10,
		UnlockToy = 6,
		UnlockSkill = 12,
		Task = 2,
		RaceUnLockInfo = 13,
		FloroSubInsInfo = 14,
		ConditionTask = 11,
		SubInfHistory = 9,
		InsLockInfo = 8
	}

	private UnknownFieldSet _unknownFields;

	public const int FloroCfgTypeFieldNumber = 5;

	private FloroConfigType floroCfgType_;

	public const int ActivityIdFieldNumber = 7;

	private int activityId_;

	public const int UnlockCardFieldNumber = 10;

	public const int UnlockToyFieldNumber = 6;

	public const int UnlockSkillFieldNumber = 12;

	public const int TaskFieldNumber = 2;

	public const int RaceUnLockInfoFieldNumber = 13;

	public const int FloroSubInsInfoFieldNumber = 14;

	public const int ConditionTaskFieldNumber = 11;

	public const int SubInfHistoryFieldNumber = 9;

	public const int InsLockInfoFieldNumber = 8;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroConfigType FloroCfgType
	{
		get
		{
			return floroCfgType_;
		}
		set
		{
			floroCfgType_ = value;
		}
	}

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
	public FloroUnLockInfo UnlockCard
	{
		get
		{
			if (dataCase_ != DataOneofCase.UnlockCard)
			{
				return null;
			}
			return (FloroUnLockInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.UnlockCard : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroUnLockInfo UnlockToy
	{
		get
		{
			if (dataCase_ != DataOneofCase.UnlockToy)
			{
				return null;
			}
			return (FloroUnLockInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.UnlockToy : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroUnLockInfo UnlockSkill
	{
		get
		{
			if (dataCase_ != DataOneofCase.UnlockSkill)
			{
				return null;
			}
			return (FloroUnLockInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.UnlockSkill : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityTask Task
	{
		get
		{
			if (dataCase_ != DataOneofCase.Task)
			{
				return null;
			}
			return (ActivityTask)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Task : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroUnLockInfo RaceUnLockInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.RaceUnLockInfo)
			{
				return null;
			}
			return (FloroUnLockInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RaceUnLockInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroSubInsInfo FloroSubInsInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.FloroSubInsInfo)
			{
				return null;
			}
			return (FloroSubInsInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FloroSubInsInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTask ConditionTask
	{
		get
		{
			if (dataCase_ != DataOneofCase.ConditionTask)
			{
				return null;
			}
			return (ConditionTask)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ConditionTask : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchSubInsRecord SubInfHistory
	{
		get
		{
			if (dataCase_ != DataOneofCase.SubInfHistory)
			{
				return null;
			}
			return (FloroRanchSubInsRecord)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SubInfHistory : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroUnLockInfo InsLockInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.InsLockInfo)
			{
				return null;
			}
			return (FloroUnLockInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.InsLockInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static FloroRanchUpdatePlayerInfoNotify Create()
	{
		return new FloroRanchUpdatePlayerInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchUpdatePlayerInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchUpdatePlayerInfoNotify(FloroRanchUpdatePlayerInfoNotify other)
		: this()
	{
		floroCfgType_ = other.floroCfgType_;
		activityId_ = other.activityId_;
		switch (other.DataCase)
		{
		case DataOneofCase.UnlockCard:
			UnlockCard = other.UnlockCard.Clone();
			break;
		case DataOneofCase.UnlockToy:
			UnlockToy = other.UnlockToy.Clone();
			break;
		case DataOneofCase.UnlockSkill:
			UnlockSkill = other.UnlockSkill.Clone();
			break;
		case DataOneofCase.Task:
			Task = other.Task.Clone();
			break;
		case DataOneofCase.RaceUnLockInfo:
			RaceUnLockInfo = other.RaceUnLockInfo.Clone();
			break;
		case DataOneofCase.FloroSubInsInfo:
			FloroSubInsInfo = other.FloroSubInsInfo.Clone();
			break;
		case DataOneofCase.ConditionTask:
			ConditionTask = other.ConditionTask.Clone();
			break;
		case DataOneofCase.SubInfHistory:
			SubInfHistory = other.SubInfHistory.Clone();
			break;
		case DataOneofCase.InsLockInfo:
			InsLockInfo = other.InsLockInfo.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchUpdatePlayerInfoNotify Clone()
	{
		return new FloroRanchUpdatePlayerInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchUpdatePlayerInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchUpdatePlayerInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FloroCfgType != other.FloroCfgType)
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!object.Equals(UnlockCard, other.UnlockCard))
		{
			return false;
		}
		if (!object.Equals(UnlockToy, other.UnlockToy))
		{
			return false;
		}
		if (!object.Equals(UnlockSkill, other.UnlockSkill))
		{
			return false;
		}
		if (!object.Equals(Task, other.Task))
		{
			return false;
		}
		if (!object.Equals(RaceUnLockInfo, other.RaceUnLockInfo))
		{
			return false;
		}
		if (!object.Equals(FloroSubInsInfo, other.FloroSubInsInfo))
		{
			return false;
		}
		if (!object.Equals(ConditionTask, other.ConditionTask))
		{
			return false;
		}
		if (!object.Equals(SubInfHistory, other.SubInfHistory))
		{
			return false;
		}
		if (!object.Equals(InsLockInfo, other.InsLockInfo))
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (FloroCfgType != FloroConfigType.FloroCard)
		{
			num ^= FloroCfgType.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.UnlockCard)
		{
			num ^= UnlockCard.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.UnlockToy)
		{
			num ^= UnlockToy.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.UnlockSkill)
		{
			num ^= UnlockSkill.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Task)
		{
			num ^= Task.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RaceUnLockInfo)
		{
			num ^= RaceUnLockInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FloroSubInsInfo)
		{
			num ^= FloroSubInsInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ConditionTask)
		{
			num ^= ConditionTask.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SubInfHistory)
		{
			num ^= SubInfHistory.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.InsLockInfo)
		{
			num ^= InsLockInfo.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (dataCase_ == DataOneofCase.Task)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Task);
		}
		if (FloroCfgType != FloroConfigType.FloroCard)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)FloroCfgType);
		}
		if (dataCase_ == DataOneofCase.UnlockToy)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)UnlockToy);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ActivityId);
		}
		if (dataCase_ == DataOneofCase.InsLockInfo)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)InsLockInfo);
		}
		if (dataCase_ == DataOneofCase.SubInfHistory)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)SubInfHistory);
		}
		if (dataCase_ == DataOneofCase.UnlockCard)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)UnlockCard);
		}
		if (dataCase_ == DataOneofCase.ConditionTask)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)ConditionTask);
		}
		if (dataCase_ == DataOneofCase.UnlockSkill)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)UnlockSkill);
		}
		if (dataCase_ == DataOneofCase.RaceUnLockInfo)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)RaceUnLockInfo);
		}
		if (dataCase_ == DataOneofCase.FloroSubInsInfo)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)FloroSubInsInfo);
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
		if (FloroCfgType != FloroConfigType.FloroCard)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FloroCfgType);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (dataCase_ == DataOneofCase.UnlockCard)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UnlockCard);
		}
		if (dataCase_ == DataOneofCase.UnlockToy)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UnlockToy);
		}
		if (dataCase_ == DataOneofCase.UnlockSkill)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UnlockSkill);
		}
		if (dataCase_ == DataOneofCase.Task)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Task);
		}
		if (dataCase_ == DataOneofCase.RaceUnLockInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RaceUnLockInfo);
		}
		if (dataCase_ == DataOneofCase.FloroSubInsInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FloroSubInsInfo);
		}
		if (dataCase_ == DataOneofCase.ConditionTask)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ConditionTask);
		}
		if (dataCase_ == DataOneofCase.SubInfHistory)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SubInfHistory);
		}
		if (dataCase_ == DataOneofCase.InsLockInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InsLockInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchUpdatePlayerInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.FloroCfgType != FloroConfigType.FloroCard)
		{
			FloroCfgType = other.FloroCfgType;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.UnlockCard:
			if (UnlockCard == null)
			{
				UnlockCard = new FloroUnLockInfo();
			}
			UnlockCard.MergeFrom(other.UnlockCard);
			break;
		case DataOneofCase.UnlockToy:
			if (UnlockToy == null)
			{
				UnlockToy = new FloroUnLockInfo();
			}
			UnlockToy.MergeFrom(other.UnlockToy);
			break;
		case DataOneofCase.UnlockSkill:
			if (UnlockSkill == null)
			{
				UnlockSkill = new FloroUnLockInfo();
			}
			UnlockSkill.MergeFrom(other.UnlockSkill);
			break;
		case DataOneofCase.Task:
			if (Task == null)
			{
				Task = new ActivityTask();
			}
			Task.MergeFrom(other.Task);
			break;
		case DataOneofCase.RaceUnLockInfo:
			if (RaceUnLockInfo == null)
			{
				RaceUnLockInfo = new FloroUnLockInfo();
			}
			RaceUnLockInfo.MergeFrom(other.RaceUnLockInfo);
			break;
		case DataOneofCase.FloroSubInsInfo:
			if (FloroSubInsInfo == null)
			{
				FloroSubInsInfo = new FloroSubInsInfo();
			}
			FloroSubInsInfo.MergeFrom(other.FloroSubInsInfo);
			break;
		case DataOneofCase.ConditionTask:
			if (ConditionTask == null)
			{
				ConditionTask = new ConditionTask();
			}
			ConditionTask.MergeFrom(other.ConditionTask);
			break;
		case DataOneofCase.SubInfHistory:
			if (SubInfHistory == null)
			{
				SubInfHistory = new FloroRanchSubInsRecord();
			}
			SubInfHistory.MergeFrom(other.SubInfHistory);
			break;
		case DataOneofCase.InsLockInfo:
			if (InsLockInfo == null)
			{
				InsLockInfo = new FloroUnLockInfo();
			}
			InsLockInfo.MergeFrom(other.InsLockInfo);
			break;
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
			case 18u:
			{
				ActivityTask activityTask = new ActivityTask();
				if (dataCase_ == DataOneofCase.Task)
				{
					activityTask.MergeFrom(Task);
				}
				input.ReadMessage((IMessage)(object)activityTask);
				Task = activityTask;
				break;
			}
			case 40u:
				FloroCfgType = (FloroConfigType)input.ReadEnum();
				break;
			case 50u:
			{
				FloroUnLockInfo floroUnLockInfo4 = new FloroUnLockInfo();
				if (dataCase_ == DataOneofCase.UnlockToy)
				{
					floroUnLockInfo4.MergeFrom(UnlockToy);
				}
				input.ReadMessage((IMessage)(object)floroUnLockInfo4);
				UnlockToy = floroUnLockInfo4;
				break;
			}
			case 56u:
				ActivityId = input.ReadInt32();
				break;
			case 66u:
			{
				FloroUnLockInfo floroUnLockInfo5 = new FloroUnLockInfo();
				if (dataCase_ == DataOneofCase.InsLockInfo)
				{
					floroUnLockInfo5.MergeFrom(InsLockInfo);
				}
				input.ReadMessage((IMessage)(object)floroUnLockInfo5);
				InsLockInfo = floroUnLockInfo5;
				break;
			}
			case 74u:
			{
				FloroRanchSubInsRecord floroRanchSubInsRecord = new FloroRanchSubInsRecord();
				if (dataCase_ == DataOneofCase.SubInfHistory)
				{
					floroRanchSubInsRecord.MergeFrom(SubInfHistory);
				}
				input.ReadMessage((IMessage)(object)floroRanchSubInsRecord);
				SubInfHistory = floroRanchSubInsRecord;
				break;
			}
			case 82u:
			{
				FloroUnLockInfo floroUnLockInfo = new FloroUnLockInfo();
				if (dataCase_ == DataOneofCase.UnlockCard)
				{
					floroUnLockInfo.MergeFrom(UnlockCard);
				}
				input.ReadMessage((IMessage)(object)floroUnLockInfo);
				UnlockCard = floroUnLockInfo;
				break;
			}
			case 90u:
			{
				ConditionTask conditionTask = new ConditionTask();
				if (dataCase_ == DataOneofCase.ConditionTask)
				{
					conditionTask.MergeFrom(ConditionTask);
				}
				input.ReadMessage((IMessage)(object)conditionTask);
				ConditionTask = conditionTask;
				break;
			}
			case 98u:
			{
				FloroUnLockInfo floroUnLockInfo3 = new FloroUnLockInfo();
				if (dataCase_ == DataOneofCase.UnlockSkill)
				{
					floroUnLockInfo3.MergeFrom(UnlockSkill);
				}
				input.ReadMessage((IMessage)(object)floroUnLockInfo3);
				UnlockSkill = floroUnLockInfo3;
				break;
			}
			case 106u:
			{
				FloroUnLockInfo floroUnLockInfo2 = new FloroUnLockInfo();
				if (dataCase_ == DataOneofCase.RaceUnLockInfo)
				{
					floroUnLockInfo2.MergeFrom(RaceUnLockInfo);
				}
				input.ReadMessage((IMessage)(object)floroUnLockInfo2);
				RaceUnLockInfo = floroUnLockInfo2;
				break;
			}
			case 114u:
			{
				FloroSubInsInfo floroSubInsInfo = new FloroSubInsInfo();
				if (dataCase_ == DataOneofCase.FloroSubInsInfo)
				{
					floroSubInsInfo.MergeFrom(FloroSubInsInfo);
				}
				input.ReadMessage((IMessage)(object)floroSubInsInfo);
				FloroSubInsInfo = floroSubInsInfo;
				break;
			}
			}
		}
	}
}
