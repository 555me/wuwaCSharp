using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EdgeRunnerUpdateNotify)]
public sealed class EdgeRunnerUpdateNotify : IMessage<EdgeRunnerUpdateNotify>, IMessage, IEquatable<EdgeRunnerUpdateNotify>, IDeepCloneable<EdgeRunnerUpdateNotify>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		FunctionId = 5,
		Task = 1
	}

	private UnknownFieldSet _unknownFields;

	public const int FunctionIdFieldNumber = 5;

	public const int TaskFieldNumber = 1;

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
	public int FunctionId
	{
		get
		{
			if (!HasFunctionId)
			{
				return 0;
			}
			return (int)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = DataOneofCase.FunctionId;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFunctionId => dataCase_ == DataOneofCase.FunctionId;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTask Task
	{
		get
		{
			if (dataCase_ != DataOneofCase.Task)
			{
				return null;
			}
			return (ConditionTask)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Task : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static EdgeRunnerUpdateNotify Create()
	{
		return new EdgeRunnerUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerUpdateNotify(EdgeRunnerUpdateNotify other)
		: this()
	{
		switch (other.DataCase)
		{
		case DataOneofCase.FunctionId:
			FunctionId = other.FunctionId;
			break;
		case DataOneofCase.Task:
			Task = other.Task.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerUpdateNotify Clone()
	{
		return new EdgeRunnerUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFunctionId()
	{
		if (HasFunctionId)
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
		return Equals(other as EdgeRunnerUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EdgeRunnerUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FunctionId != other.FunctionId)
		{
			return false;
		}
		if (!object.Equals(Task, other.Task))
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
		if (HasFunctionId)
		{
			num ^= FunctionId.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Task)
		{
			num ^= Task.GetHashCode();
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
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Task);
		}
		if (HasFunctionId)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(FunctionId);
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
		if (HasFunctionId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FunctionId);
		}
		if (dataCase_ == DataOneofCase.Task)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Task);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EdgeRunnerUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.FunctionId:
			FunctionId = other.FunctionId;
			break;
		case DataOneofCase.Task:
			if (Task == null)
			{
				Task = new ConditionTask();
			}
			Task.MergeFrom(other.Task);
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
				ConditionTask conditionTask = new ConditionTask();
				if (dataCase_ == DataOneofCase.Task)
				{
					conditionTask.MergeFrom(Task);
				}
				input.ReadMessage((IMessage)(object)conditionTask);
				Task = conditionTask;
				break;
			}
			case 40u:
				FunctionId = input.ReadInt32();
				break;
			}
		}
	}
}
