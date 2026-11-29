using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ArchipelagoInfoUpdateNotify)]
public sealed class ArchipelagoInfoUpdateNotify : IMessage<ArchipelagoInfoUpdateNotify>, IMessage, IEquatable<ArchipelagoInfoUpdateNotify>, IDeepCloneable<ArchipelagoInfoUpdateNotify>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		ActivityTask = 8,
		UnLockMonsterId = 10,
		UnLockArea = 3,
		MotorcycleLevel = 1,
		UnlockTask = 5
	}

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 6;

	private int activityId_;

	public const int ActivityTaskFieldNumber = 8;

	public const int UnLockMonsterIdFieldNumber = 10;

	public const int UnLockAreaFieldNumber = 3;

	public const int MotorcycleLevelFieldNumber = 1;

	public const int UnlockTaskFieldNumber = 5;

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
	public ConditionTask ActivityTask
	{
		get
		{
			if (dataCase_ != DataOneofCase.ActivityTask)
			{
				return null;
			}
			return (ConditionTask)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ActivityTask : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnLockMonsterId
	{
		get
		{
			if (!HasUnLockMonsterId)
			{
				return 0;
			}
			return (int)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = DataOneofCase.UnLockMonsterId;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnLockMonsterId => dataCase_ == DataOneofCase.UnLockMonsterId;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnLockArea
	{
		get
		{
			if (!HasUnLockArea)
			{
				return 0;
			}
			return (int)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = DataOneofCase.UnLockArea;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnLockArea => dataCase_ == DataOneofCase.UnLockArea;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArchipelagoMotorcycleInfo MotorcycleLevel
	{
		get
		{
			if (dataCase_ != DataOneofCase.MotorcycleLevel)
			{
				return null;
			}
			return (ArchipelagoMotorcycleInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MotorcycleLevel : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnlockTask
	{
		get
		{
			if (!HasUnlockTask)
			{
				return 0;
			}
			return (int)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = DataOneofCase.UnlockTask;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnlockTask => dataCase_ == DataOneofCase.UnlockTask;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static ArchipelagoInfoUpdateNotify Create()
	{
		return new ArchipelagoInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArchipelagoInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArchipelagoInfoUpdateNotify(ArchipelagoInfoUpdateNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		switch (other.DataCase)
		{
		case DataOneofCase.ActivityTask:
			ActivityTask = other.ActivityTask.Clone();
			break;
		case DataOneofCase.UnLockMonsterId:
			UnLockMonsterId = other.UnLockMonsterId;
			break;
		case DataOneofCase.UnLockArea:
			UnLockArea = other.UnLockArea;
			break;
		case DataOneofCase.MotorcycleLevel:
			MotorcycleLevel = other.MotorcycleLevel.Clone();
			break;
		case DataOneofCase.UnlockTask:
			UnlockTask = other.UnlockTask;
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArchipelagoInfoUpdateNotify Clone()
	{
		return new ArchipelagoInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnLockMonsterId()
	{
		if (HasUnLockMonsterId)
		{
			ClearData();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnLockArea()
	{
		if (HasUnLockArea)
		{
			ClearData();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnlockTask()
	{
		if (HasUnlockTask)
		{
			ClearData();
		}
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
		return Equals(other as ArchipelagoInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ArchipelagoInfoUpdateNotify other)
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
		if (!object.Equals(ActivityTask, other.ActivityTask))
		{
			return false;
		}
		if (UnLockMonsterId != other.UnLockMonsterId)
		{
			return false;
		}
		if (UnLockArea != other.UnLockArea)
		{
			return false;
		}
		if (!object.Equals(MotorcycleLevel, other.MotorcycleLevel))
		{
			return false;
		}
		if (UnlockTask != other.UnlockTask)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ActivityTask)
		{
			num ^= ActivityTask.GetHashCode();
		}
		if (HasUnLockMonsterId)
		{
			num ^= UnLockMonsterId.GetHashCode();
		}
		if (HasUnLockArea)
		{
			num ^= UnLockArea.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MotorcycleLevel)
		{
			num ^= MotorcycleLevel.GetHashCode();
		}
		if (HasUnlockTask)
		{
			num ^= UnlockTask.GetHashCode();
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
		if (dataCase_ == DataOneofCase.MotorcycleLevel)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)MotorcycleLevel);
		}
		if (HasUnLockArea)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(UnLockArea);
		}
		if (HasUnlockTask)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(UnlockTask);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ActivityId);
		}
		if (dataCase_ == DataOneofCase.ActivityTask)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)ActivityTask);
		}
		if (HasUnLockMonsterId)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(UnLockMonsterId);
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
		if (dataCase_ == DataOneofCase.ActivityTask)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityTask);
		}
		if (HasUnLockMonsterId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockMonsterId);
		}
		if (HasUnLockArea)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockArea);
		}
		if (dataCase_ == DataOneofCase.MotorcycleLevel)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorcycleLevel);
		}
		if (HasUnlockTask)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockTask);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ArchipelagoInfoUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.ActivityTask:
			if (ActivityTask == null)
			{
				ActivityTask = new ConditionTask();
			}
			ActivityTask.MergeFrom(other.ActivityTask);
			break;
		case DataOneofCase.UnLockMonsterId:
			UnLockMonsterId = other.UnLockMonsterId;
			break;
		case DataOneofCase.UnLockArea:
			UnLockArea = other.UnLockArea;
			break;
		case DataOneofCase.MotorcycleLevel:
			if (MotorcycleLevel == null)
			{
				MotorcycleLevel = new ArchipelagoMotorcycleInfo();
			}
			MotorcycleLevel.MergeFrom(other.MotorcycleLevel);
			break;
		case DataOneofCase.UnlockTask:
			UnlockTask = other.UnlockTask;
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
			case 10u:
			{
				ArchipelagoMotorcycleInfo archipelagoMotorcycleInfo = new ArchipelagoMotorcycleInfo();
				if (dataCase_ == DataOneofCase.MotorcycleLevel)
				{
					archipelagoMotorcycleInfo.MergeFrom(MotorcycleLevel);
				}
				input.ReadMessage((IMessage)(object)archipelagoMotorcycleInfo);
				MotorcycleLevel = archipelagoMotorcycleInfo;
				break;
			}
			case 24u:
				UnLockArea = input.ReadInt32();
				break;
			case 40u:
				UnlockTask = input.ReadInt32();
				break;
			case 48u:
				ActivityId = input.ReadInt32();
				break;
			case 66u:
			{
				ConditionTask conditionTask = new ConditionTask();
				if (dataCase_ == DataOneofCase.ActivityTask)
				{
					conditionTask.MergeFrom(ActivityTask);
				}
				input.ReadMessage((IMessage)(object)conditionTask);
				ActivityTask = conditionTask;
				break;
			}
			case 80u:
				UnLockMonsterId = input.ReadInt32();
				break;
			}
		}
	}
}
