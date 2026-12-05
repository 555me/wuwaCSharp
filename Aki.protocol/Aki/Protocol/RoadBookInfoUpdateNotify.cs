using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoadBookInfoUpdateNotify)]
public sealed class RoadBookInfoUpdateNotify : IMessage<RoadBookInfoUpdateNotify>, IMessage, IEquatable<RoadBookInfoUpdateNotify>, IDeepCloneable<RoadBookInfoUpdateNotify>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		ActivityTask = 4,
		UnLockMonsterId = 14,
		UnLockArea = 3,
		MotorcycleLevel = 11,
		UnlockTask = 12
	}

	private UnknownFieldSet _unknownFields;

	public const int ActivityTaskFieldNumber = 4;

	public const int UnLockMonsterIdFieldNumber = 14;

	public const int UnLockAreaFieldNumber = 3;

	public const int MotorcycleLevelFieldNumber = 11;

	public const int UnlockTaskFieldNumber = 12;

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
	public RoadBookMotorcycleInfo MotorcycleLevel
	{
		get
		{
			if (dataCase_ != DataOneofCase.MotorcycleLevel)
			{
				return null;
			}
			return (RoadBookMotorcycleInfo)data_;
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

	public static RoadBookInfoUpdateNotify Create()
	{
		return new RoadBookInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadBookInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadBookInfoUpdateNotify(RoadBookInfoUpdateNotify other)
		: this()
	{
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
	public RoadBookInfoUpdateNotify Clone()
	{
		return new RoadBookInfoUpdateNotify(this);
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
		return Equals(other as RoadBookInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoadBookInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (HasUnLockArea)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(UnLockArea);
		}
		if (dataCase_ == DataOneofCase.ActivityTask)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)ActivityTask);
		}
		if (dataCase_ == DataOneofCase.MotorcycleLevel)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)MotorcycleLevel);
		}
		if (HasUnlockTask)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(UnlockTask);
		}
		if (HasUnLockMonsterId)
		{
			output.WriteRawTag((byte)112);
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
	public void MergeFrom(RoadBookInfoUpdateNotify other)
	{
		if (other == null)
		{
			return;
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
				MotorcycleLevel = new RoadBookMotorcycleInfo();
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
			case 24u:
				UnLockArea = input.ReadInt32();
				break;
			case 34u:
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
			case 90u:
			{
				RoadBookMotorcycleInfo roadBookMotorcycleInfo = new RoadBookMotorcycleInfo();
				if (dataCase_ == DataOneofCase.MotorcycleLevel)
				{
					roadBookMotorcycleInfo.MergeFrom(MotorcycleLevel);
				}
				input.ReadMessage((IMessage)(object)roadBookMotorcycleInfo);
				MotorcycleLevel = roadBookMotorcycleInfo;
				break;
			}
			case 96u:
				UnlockTask = input.ReadInt32();
				break;
			case 112u:
				UnLockMonsterId = input.ReadInt32();
				break;
			}
		}
	}
}
