using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GravityFlipUpdateTypeNotify)]
public sealed class GravityFlipUpdateTypeNotify : IMessage<GravityFlipUpdateTypeNotify>, IMessage, IEquatable<GravityFlipUpdateTypeNotify>, IDeepCloneable<GravityFlipUpdateTypeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 8;

	private long entityId_;

	public const int NewGravityFlipTypeFieldNumber = 15;

	private GravityFlipType newGravityFlipType_;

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
	public GravityFlipType NewGravityFlipType
	{
		get
		{
			return newGravityFlipType_;
		}
		set
		{
			newGravityFlipType_ = value;
		}
	}

	public static GravityFlipUpdateTypeNotify Create()
	{
		return new GravityFlipUpdateTypeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipUpdateTypeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipUpdateTypeNotify(GravityFlipUpdateTypeNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		newGravityFlipType_ = other.newGravityFlipType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipUpdateTypeNotify Clone()
	{
		return new GravityFlipUpdateTypeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GravityFlipUpdateTypeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GravityFlipUpdateTypeNotify other)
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
		if (NewGravityFlipType != other.NewGravityFlipType)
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
		if (NewGravityFlipType != GravityFlipType.GravityUp)
		{
			num ^= NewGravityFlipType.GetHashCode();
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
			output.WriteRawTag((byte)64);
			output.WriteInt64(EntityId);
		}
		if (NewGravityFlipType != GravityFlipType.GravityUp)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)NewGravityFlipType);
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
		if (NewGravityFlipType != GravityFlipType.GravityUp)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NewGravityFlipType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GravityFlipUpdateTypeNotify other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.NewGravityFlipType != GravityFlipType.GravityUp)
			{
				NewGravityFlipType = other.NewGravityFlipType;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 64u:
				EntityId = input.ReadInt64();
				break;
			case 120u:
				NewGravityFlipType = (GravityFlipType)input.ReadEnum();
				break;
			}
		}
	}
}
