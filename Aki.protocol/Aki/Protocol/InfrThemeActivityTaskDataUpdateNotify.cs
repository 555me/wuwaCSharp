using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InfrThemeActivityTaskDataUpdateNotify)]
public sealed class InfrThemeActivityTaskDataUpdateNotify : IMessage<InfrThemeActivityTaskDataUpdateNotify>, IMessage, IEquatable<InfrThemeActivityTaskDataUpdateNotify>, IDeepCloneable<InfrThemeActivityTaskDataUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityTaskFieldNumber = 10;

	private ActivityTask activityTask_;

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
			return activityTask_;
		}
		set
		{
			activityTask_ = value;
		}
	}

	public static InfrThemeActivityTaskDataUpdateNotify Create()
	{
		return new InfrThemeActivityTaskDataUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrThemeActivityTaskDataUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrThemeActivityTaskDataUpdateNotify(InfrThemeActivityTaskDataUpdateNotify other)
		: this()
	{
		activityTask_ = ((other.activityTask_ != null) ? other.activityTask_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrThemeActivityTaskDataUpdateNotify Clone()
	{
		return new InfrThemeActivityTaskDataUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrThemeActivityTaskDataUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrThemeActivityTaskDataUpdateNotify other)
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (activityTask_ != null)
		{
			num ^= ActivityTask.GetHashCode();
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
		if (activityTask_ != null)
		{
			output.WriteRawTag((byte)82);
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
		if (activityTask_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityTask);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrThemeActivityTaskDataUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.activityTask_ != null)
		{
			if (activityTask_ == null)
			{
				ActivityTask = new ActivityTask();
			}
			ActivityTask.MergeFrom(other.ActivityTask);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (activityTask_ == null)
			{
				ActivityTask = new ActivityTask();
			}
			input.ReadMessage((IMessage)(object)ActivityTask);
		}
	}
}
