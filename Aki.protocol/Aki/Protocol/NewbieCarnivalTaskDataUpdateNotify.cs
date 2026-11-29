using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewbieCarnivalTaskDataUpdateNotify)]
public sealed class NewbieCarnivalTaskDataUpdateNotify : IMessage<NewbieCarnivalTaskDataUpdateNotify>, IMessage, IEquatable<NewbieCarnivalTaskDataUpdateNotify>, IDeepCloneable<NewbieCarnivalTaskDataUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityTaskDataFieldNumber = 15;

	private ActivityTaskData activityTaskData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityTaskData ActivityTaskData
	{
		get
		{
			return activityTaskData_;
		}
		set
		{
			activityTaskData_ = value;
		}
	}

	public static NewbieCarnivalTaskDataUpdateNotify Create()
	{
		return new NewbieCarnivalTaskDataUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCarnivalTaskDataUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCarnivalTaskDataUpdateNotify(NewbieCarnivalTaskDataUpdateNotify other)
		: this()
	{
		activityTaskData_ = ((other.activityTaskData_ != null) ? other.activityTaskData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCarnivalTaskDataUpdateNotify Clone()
	{
		return new NewbieCarnivalTaskDataUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewbieCarnivalTaskDataUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewbieCarnivalTaskDataUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ActivityTaskData, other.ActivityTaskData))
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
		if (activityTaskData_ != null)
		{
			num ^= ActivityTaskData.GetHashCode();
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
		if (activityTaskData_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)ActivityTaskData);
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
		if (activityTaskData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityTaskData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewbieCarnivalTaskDataUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.activityTaskData_ != null)
		{
			if (activityTaskData_ == null)
			{
				ActivityTaskData = new ActivityTaskData();
			}
			ActivityTaskData.MergeFrom(other.ActivityTaskData);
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (activityTaskData_ == null)
			{
				ActivityTaskData = new ActivityTaskData();
			}
			input.ReadMessage((IMessage)(object)ActivityTaskData);
		}
	}
}
