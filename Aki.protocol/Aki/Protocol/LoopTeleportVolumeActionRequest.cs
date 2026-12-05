using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LoopTeleportVolumeActionRequest)]
public sealed class LoopTeleportVolumeActionRequest : IMessage<LoopTeleportVolumeActionRequest>, IMessage, IEquatable<LoopTeleportVolumeActionRequest>, IDeepCloneable<LoopTeleportVolumeActionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int VolumeIdFieldNumber = 12;

	private int volumeId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int VolumeId
	{
		get
		{
			return volumeId_;
		}
		set
		{
			volumeId_ = value;
		}
	}

	public static LoopTeleportVolumeActionRequest Create()
	{
		return new LoopTeleportVolumeActionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoopTeleportVolumeActionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoopTeleportVolumeActionRequest(LoopTeleportVolumeActionRequest other)
		: this()
	{
		volumeId_ = other.volumeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoopTeleportVolumeActionRequest Clone()
	{
		return new LoopTeleportVolumeActionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LoopTeleportVolumeActionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LoopTeleportVolumeActionRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (VolumeId != other.VolumeId)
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
		if (VolumeId != 0)
		{
			num ^= VolumeId.GetHashCode();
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
		if (VolumeId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(VolumeId);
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
		if (VolumeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VolumeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LoopTeleportVolumeActionRequest other)
	{
		if (other != null)
		{
			if (other.VolumeId != 0)
			{
				VolumeId = other.VolumeId;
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
			if (num != 96)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				VolumeId = input.ReadInt32();
			}
		}
	}
}
