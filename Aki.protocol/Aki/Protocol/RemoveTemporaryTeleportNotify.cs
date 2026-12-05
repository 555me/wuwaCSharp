using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RemoveTemporaryTeleportNotify)]
public sealed class RemoveTemporaryTeleportNotify : IMessage<RemoveTemporaryTeleportNotify>, IMessage, IEquatable<RemoveTemporaryTeleportNotify>, IDeepCloneable<RemoveTemporaryTeleportNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TemporaryTeleportIdFieldNumber = 11;

	private long temporaryTeleportId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TemporaryTeleportId
	{
		get
		{
			return temporaryTeleportId_;
		}
		set
		{
			temporaryTeleportId_ = value;
		}
	}

	public static RemoveTemporaryTeleportNotify Create()
	{
		return new RemoveTemporaryTeleportNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveTemporaryTeleportNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveTemporaryTeleportNotify(RemoveTemporaryTeleportNotify other)
		: this()
	{
		temporaryTeleportId_ = other.temporaryTeleportId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveTemporaryTeleportNotify Clone()
	{
		return new RemoveTemporaryTeleportNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RemoveTemporaryTeleportNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RemoveTemporaryTeleportNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TemporaryTeleportId != other.TemporaryTeleportId)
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
		if (TemporaryTeleportId != 0L)
		{
			num ^= TemporaryTeleportId.GetHashCode();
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
		if (TemporaryTeleportId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(TemporaryTeleportId);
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
		if (TemporaryTeleportId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TemporaryTeleportId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RemoveTemporaryTeleportNotify other)
	{
		if (other != null)
		{
			if (other.TemporaryTeleportId != 0L)
			{
				TemporaryTeleportId = other.TemporaryTeleportId;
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
			if (num != 88)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				TemporaryTeleportId = input.ReadInt64();
			}
		}
	}
}
