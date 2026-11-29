using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SpringFestivalUpdateNotify)]
public sealed class SpringFestivalUpdateNotify : IMessage<SpringFestivalUpdateNotify>, IMessage, IEquatable<SpringFestivalUpdateNotify>, IDeepCloneable<SpringFestivalUpdateNotify>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		FunctionId = 2,
		Task = 15,
		SkipEntry = 6,
		JokerLevelInfos = 9
	}

	private UnknownFieldSet _unknownFields;

	public const int FunctionIdFieldNumber = 2;

	public const int TaskFieldNumber = 15;

	public const int SkipEntryFieldNumber = 6;

	public const int JokerLevelInfosFieldNumber = 9;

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
	public SpringSkipEntry SkipEntry
	{
		get
		{
			if (dataCase_ != DataOneofCase.SkipEntry)
			{
				return null;
			}
			return (SpringSkipEntry)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SkipEntry : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GuessJokerLevelInfoArray JokerLevelInfos
	{
		get
		{
			if (dataCase_ != DataOneofCase.JokerLevelInfos)
			{
				return null;
			}
			return (GuessJokerLevelInfoArray)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.JokerLevelInfos : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static SpringFestivalUpdateNotify Create()
	{
		return new SpringFestivalUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalUpdateNotify(SpringFestivalUpdateNotify other)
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
		case DataOneofCase.SkipEntry:
			SkipEntry = other.SkipEntry.Clone();
			break;
		case DataOneofCase.JokerLevelInfos:
			JokerLevelInfos = other.JokerLevelInfos.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalUpdateNotify Clone()
	{
		return new SpringFestivalUpdateNotify(this);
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
		return Equals(other as SpringFestivalUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SpringFestivalUpdateNotify other)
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
		if (!object.Equals(SkipEntry, other.SkipEntry))
		{
			return false;
		}
		if (!object.Equals(JokerLevelInfos, other.JokerLevelInfos))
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
		if (dataCase_ == DataOneofCase.SkipEntry)
		{
			num ^= SkipEntry.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.JokerLevelInfos)
		{
			num ^= JokerLevelInfos.GetHashCode();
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
		if (HasFunctionId)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FunctionId);
		}
		if (dataCase_ == DataOneofCase.SkipEntry)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)SkipEntry);
		}
		if (dataCase_ == DataOneofCase.JokerLevelInfos)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)JokerLevelInfos);
		}
		if (dataCase_ == DataOneofCase.Task)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)Task);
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
		if (dataCase_ == DataOneofCase.SkipEntry)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkipEntry);
		}
		if (dataCase_ == DataOneofCase.JokerLevelInfos)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)JokerLevelInfos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SpringFestivalUpdateNotify other)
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
		case DataOneofCase.SkipEntry:
			if (SkipEntry == null)
			{
				SkipEntry = new SpringSkipEntry();
			}
			SkipEntry.MergeFrom(other.SkipEntry);
			break;
		case DataOneofCase.JokerLevelInfos:
			if (JokerLevelInfos == null)
			{
				JokerLevelInfos = new GuessJokerLevelInfoArray();
			}
			JokerLevelInfos.MergeFrom(other.JokerLevelInfos);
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
			case 16u:
				FunctionId = input.ReadInt32();
				break;
			case 50u:
			{
				SpringSkipEntry springSkipEntry = new SpringSkipEntry();
				if (dataCase_ == DataOneofCase.SkipEntry)
				{
					springSkipEntry.MergeFrom(SkipEntry);
				}
				input.ReadMessage((IMessage)(object)springSkipEntry);
				SkipEntry = springSkipEntry;
				break;
			}
			case 74u:
			{
				GuessJokerLevelInfoArray guessJokerLevelInfoArray = new GuessJokerLevelInfoArray();
				if (dataCase_ == DataOneofCase.JokerLevelInfos)
				{
					guessJokerLevelInfoArray.MergeFrom(JokerLevelInfos);
				}
				input.ReadMessage((IMessage)(object)guessJokerLevelInfoArray);
				JokerLevelInfos = guessJokerLevelInfoArray;
				break;
			}
			case 122u:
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
			}
		}
	}
}
