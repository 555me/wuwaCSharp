using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTowerTimerDataUpdateNotify)]
public sealed class RoleTowerTimerDataUpdateNotify : IMessage<RoleTowerTimerDataUpdateNotify>, IMessage, IEquatable<RoleTowerTimerDataUpdateNotify>, IDeepCloneable<RoleTowerTimerDataUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TimeDataFieldNumber = 4;

	private RoleTowerTimerData timeData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTimerData TimeData
	{
		get
		{
			return timeData_;
		}
		set
		{
			timeData_ = value;
		}
	}

	public static RoleTowerTimerDataUpdateNotify Create()
	{
		return new RoleTowerTimerDataUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTimerDataUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTimerDataUpdateNotify(RoleTowerTimerDataUpdateNotify other)
		: this()
	{
		timeData_ = ((other.timeData_ != null) ? other.timeData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTimerDataUpdateNotify Clone()
	{
		return new RoleTowerTimerDataUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerTimerDataUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerTimerDataUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TimeData, other.TimeData))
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
		if (timeData_ != null)
		{
			num ^= TimeData.GetHashCode();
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
		if (timeData_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)TimeData);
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
		if (timeData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TimeData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerTimerDataUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.timeData_ != null)
		{
			if (timeData_ == null)
			{
				TimeData = new RoleTowerTimerData();
			}
			TimeData.MergeFrom(other.TimeData);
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
			if (num != 34)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (timeData_ == null)
			{
				TimeData = new RoleTowerTimerData();
			}
			input.ReadMessage((IMessage)(object)TimeData);
		}
	}
}
