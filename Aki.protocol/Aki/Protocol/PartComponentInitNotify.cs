using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PartComponentInitNotify)]
public sealed class PartComponentInitNotify : IMessage<PartComponentInitNotify>, IMessage, IEquatable<PartComponentInitNotify>, IDeepCloneable<PartComponentInitNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 13;

	private long entityId_;

	public const int PartComponentFieldNumber = 15;

	private PartComponentPb partComponent_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartComponentPb PartComponent
	{
		get
		{
			return partComponent_;
		}
		set
		{
			partComponent_ = value;
		}
	}

	public static PartComponentInitNotify Create()
	{
		return new PartComponentInitNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartComponentInitNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartComponentInitNotify(PartComponentInitNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		partComponent_ = ((other.partComponent_ != null) ? other.partComponent_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartComponentInitNotify Clone()
	{
		return new PartComponentInitNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PartComponentInitNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PartComponentInitNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (!object.Equals(PartComponent, other.PartComponent))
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (partComponent_ != null)
		{
			num ^= PartComponent.GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(EntityId);
		}
		if (partComponent_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)PartComponent);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (partComponent_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PartComponent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PartComponentInitNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.partComponent_ != null)
		{
			if (partComponent_ == null)
			{
				PartComponent = new PartComponentPb();
			}
			PartComponent.MergeFrom(other.PartComponent);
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
			case 104u:
				EntityId = input.ReadInt64();
				break;
			case 122u:
				if (partComponent_ == null)
				{
					PartComponent = new PartComponentPb();
				}
				input.ReadMessage((IMessage)(object)PartComponent);
				break;
			}
		}
	}
}
