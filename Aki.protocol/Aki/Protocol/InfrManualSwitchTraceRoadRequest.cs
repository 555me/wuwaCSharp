using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InfrManualSwitchTraceRoadRequest)]
public sealed class InfrManualSwitchTraceRoadRequest : IMessage<InfrManualSwitchTraceRoadRequest>, IMessage, IEquatable<InfrManualSwitchTraceRoadRequest>, IDeepCloneable<InfrManualSwitchTraceRoadRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoadIdFieldNumber = 13;

	private int roadId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoadId
	{
		get
		{
			return roadId_;
		}
		set
		{
			roadId_ = value;
		}
	}

	public static InfrManualSwitchTraceRoadRequest Create()
	{
		return new InfrManualSwitchTraceRoadRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrManualSwitchTraceRoadRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrManualSwitchTraceRoadRequest(InfrManualSwitchTraceRoadRequest other)
		: this()
	{
		roadId_ = other.roadId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrManualSwitchTraceRoadRequest Clone()
	{
		return new InfrManualSwitchTraceRoadRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrManualSwitchTraceRoadRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrManualSwitchTraceRoadRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoadId != other.RoadId)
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
		if (RoadId != 0)
		{
			num ^= RoadId.GetHashCode();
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
		if (RoadId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(RoadId);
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
		if (RoadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoadId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrManualSwitchTraceRoadRequest other)
	{
		if (other != null)
		{
			if (other.RoadId != 0)
			{
				RoadId = other.RoadId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			if (num != 104)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				RoadId = input.ReadInt32();
			}
		}
	}
}
