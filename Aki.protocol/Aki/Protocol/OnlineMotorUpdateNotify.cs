using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.OnlineMotorUpdateNotify)]
public sealed class OnlineMotorUpdateNotify : IMessage<OnlineMotorUpdateNotify>, IMessage, IEquatable<OnlineMotorUpdateNotify>, IDeepCloneable<OnlineMotorUpdateNotify>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		LevelInfo = 12,
		ActivityTasks = 8
	}

	private UnknownFieldSet _unknownFields;

	public const int LevelInfoFieldNumber = 12;

	public const int ActivityTasksFieldNumber = 8;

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
	public OnlineMotorLevelInfo LevelInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.LevelInfo)
			{
				return null;
			}
			return (OnlineMotorLevelInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.LevelInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorTaskUpdate ActivityTasks
	{
		get
		{
			if (dataCase_ != DataOneofCase.ActivityTasks)
			{
				return null;
			}
			return (OnlineMotorTaskUpdate)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ActivityTasks : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static OnlineMotorUpdateNotify Create()
	{
		return new OnlineMotorUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorUpdateNotify(OnlineMotorUpdateNotify other)
		: this()
	{
		switch (other.DataCase)
		{
		case DataOneofCase.LevelInfo:
			LevelInfo = other.LevelInfo.Clone();
			break;
		case DataOneofCase.ActivityTasks:
			ActivityTasks = other.ActivityTasks.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorUpdateNotify Clone()
	{
		return new OnlineMotorUpdateNotify(this);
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
		return Equals(other as OnlineMotorUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OnlineMotorUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(LevelInfo, other.LevelInfo))
		{
			return false;
		}
		if (!object.Equals(ActivityTasks, other.ActivityTasks))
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
		if (dataCase_ == DataOneofCase.LevelInfo)
		{
			num ^= LevelInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ActivityTasks)
		{
			num ^= ActivityTasks.GetHashCode();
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
		if (dataCase_ == DataOneofCase.ActivityTasks)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)ActivityTasks);
		}
		if (dataCase_ == DataOneofCase.LevelInfo)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)LevelInfo);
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
		if (dataCase_ == DataOneofCase.LevelInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LevelInfo);
		}
		if (dataCase_ == DataOneofCase.ActivityTasks)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityTasks);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OnlineMotorUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.LevelInfo:
			if (LevelInfo == null)
			{
				LevelInfo = new OnlineMotorLevelInfo();
			}
			LevelInfo.MergeFrom(other.LevelInfo);
			break;
		case DataOneofCase.ActivityTasks:
			if (ActivityTasks == null)
			{
				ActivityTasks = new OnlineMotorTaskUpdate();
			}
			ActivityTasks.MergeFrom(other.ActivityTasks);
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
			case 66u:
			{
				OnlineMotorTaskUpdate onlineMotorTaskUpdate = new OnlineMotorTaskUpdate();
				if (dataCase_ == DataOneofCase.ActivityTasks)
				{
					onlineMotorTaskUpdate.MergeFrom(ActivityTasks);
				}
				input.ReadMessage((IMessage)(object)onlineMotorTaskUpdate);
				ActivityTasks = onlineMotorTaskUpdate;
				break;
			}
			case 98u:
			{
				OnlineMotorLevelInfo onlineMotorLevelInfo = new OnlineMotorLevelInfo();
				if (dataCase_ == DataOneofCase.LevelInfo)
				{
					onlineMotorLevelInfo.MergeFrom(LevelInfo);
				}
				input.ReadMessage((IMessage)(object)onlineMotorLevelInfo);
				LevelInfo = onlineMotorLevelInfo;
				break;
			}
			}
		}
	}
}
