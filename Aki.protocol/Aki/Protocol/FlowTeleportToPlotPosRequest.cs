using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlowTeleportToPlotPosRequest)]
public sealed class FlowTeleportToPlotPosRequest : IMessage<FlowTeleportToPlotPosRequest>, IMessage, IEquatable<FlowTeleportToPlotPosRequest>, IDeepCloneable<FlowTeleportToPlotPosRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlowIncIdFieldNumber = 8;

	private long flowIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FlowIncId
	{
		get
		{
			return flowIncId_;
		}
		set
		{
			flowIncId_ = value;
		}
	}

	public static FlowTeleportToPlotPosRequest Create()
	{
		return new FlowTeleportToPlotPosRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowTeleportToPlotPosRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowTeleportToPlotPosRequest(FlowTeleportToPlotPosRequest other)
		: this()
	{
		flowIncId_ = other.flowIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowTeleportToPlotPosRequest Clone()
	{
		return new FlowTeleportToPlotPosRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowTeleportToPlotPosRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowTeleportToPlotPosRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FlowIncId != other.FlowIncId)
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
		if (FlowIncId != 0L)
		{
			num ^= FlowIncId.GetHashCode();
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
		if (FlowIncId != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(FlowIncId);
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
		if (FlowIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FlowIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlowTeleportToPlotPosRequest other)
	{
		if (other != null)
		{
			if (other.FlowIncId != 0L)
			{
				FlowIncId = other.FlowIncId;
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
			if (num != 64)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				FlowIncId = input.ReadInt64();
			}
		}
	}
}
