using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DollGrabRequest)]
public sealed class DollGrabRequest : IMessage<DollGrabRequest>, IMessage, IEquatable<DollGrabRequest>, IDeepCloneable<DollGrabRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIncIdFieldNumber = 8;

	private long entityIncId_;

	public const int ItemUniIdFieldNumber = 2;

	private int itemUniId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityIncId
	{
		get
		{
			return entityIncId_;
		}
		set
		{
			entityIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemUniId
	{
		get
		{
			return itemUniId_;
		}
		set
		{
			itemUniId_ = value;
		}
	}

	public static DollGrabRequest Create()
	{
		return new DollGrabRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollGrabRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollGrabRequest(DollGrabRequest other)
		: this()
	{
		entityIncId_ = other.entityIncId_;
		itemUniId_ = other.itemUniId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollGrabRequest Clone()
	{
		return new DollGrabRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DollGrabRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DollGrabRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityIncId != other.EntityIncId)
		{
			return false;
		}
		if (ItemUniId != other.ItemUniId)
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
		if (EntityIncId != 0L)
		{
			num ^= EntityIncId.GetHashCode();
		}
		if (ItemUniId != 0)
		{
			num ^= ItemUniId.GetHashCode();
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
		if (ItemUniId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ItemUniId);
		}
		if (EntityIncId != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(EntityIncId);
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
		if (EntityIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityIncId);
		}
		if (ItemUniId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemUniId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DollGrabRequest other)
	{
		if (other != null)
		{
			if (other.EntityIncId != 0L)
			{
				EntityIncId = other.EntityIncId;
			}
			if (other.ItemUniId != 0)
			{
				ItemUniId = other.ItemUniId;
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
			case 16u:
				ItemUniId = input.ReadInt32();
				break;
			case 64u:
				EntityIncId = input.ReadInt64();
				break;
			}
		}
	}
}
