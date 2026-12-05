using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AvignonTaskNotify)]
public sealed class AvignonTaskNotify : IMessage<AvignonTaskNotify>, IMessage, IEquatable<AvignonTaskNotify>, IDeepCloneable<AvignonTaskNotify>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		ActivityTask = 15,
		UnLockStepId = 12
	}

	private UnknownFieldSet _unknownFields;

	public const int ActivityTaskFieldNumber = 15;

	public const int UnLockStepIdFieldNumber = 12;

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
	public ActivityTask ActivityTask
	{
		get
		{
			if (dataCase_ != DataOneofCase.ActivityTask)
			{
				return null;
			}
			return (ActivityTask)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ActivityTask : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnLockStepId
	{
		get
		{
			if (!HasUnLockStepId)
			{
				return 0;
			}
			return (int)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = DataOneofCase.UnLockStepId;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnLockStepId => dataCase_ == DataOneofCase.UnLockStepId;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static AvignonTaskNotify Create()
	{
		return new AvignonTaskNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvignonTaskNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvignonTaskNotify(AvignonTaskNotify other)
		: this()
	{
		switch (other.DataCase)
		{
		case DataOneofCase.ActivityTask:
			ActivityTask = other.ActivityTask.Clone();
			break;
		case DataOneofCase.UnLockStepId:
			UnLockStepId = other.UnLockStepId;
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvignonTaskNotify Clone()
	{
		return new AvignonTaskNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnLockStepId()
	{
		if (HasUnLockStepId)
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
		return Equals(other as AvignonTaskNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AvignonTaskNotify other)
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
		if (UnLockStepId != other.UnLockStepId)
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
		if (HasUnLockStepId)
		{
			num ^= UnLockStepId.GetHashCode();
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
		if (HasUnLockStepId)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(UnLockStepId);
		}
		if (dataCase_ == DataOneofCase.ActivityTask)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)ActivityTask);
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
		if (HasUnLockStepId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockStepId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AvignonTaskNotify other)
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
				ActivityTask = new ActivityTask();
			}
			ActivityTask.MergeFrom(other.ActivityTask);
			break;
		case DataOneofCase.UnLockStepId:
			UnLockStepId = other.UnLockStepId;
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
			case 96u:
				UnLockStepId = input.ReadInt32();
				break;
			case 122u:
			{
				ActivityTask activityTask = new ActivityTask();
				if (dataCase_ == DataOneofCase.ActivityTask)
				{
					activityTask.MergeFrom(ActivityTask);
				}
				input.ReadMessage((IMessage)(object)activityTask);
				ActivityTask = activityTask;
				break;
			}
			}
		}
	}
}
