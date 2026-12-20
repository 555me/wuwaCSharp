using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FsmNotifyLevelPlayEventRequest)]
public sealed class FsmNotifyLevelPlayEventRequest : IMessage<FsmNotifyLevelPlayEventRequest>, IMessage, IEquatable<FsmNotifyLevelPlayEventRequest>, IDeepCloneable<FsmNotifyLevelPlayEventRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIncIdFieldNumber = 15;

	private int entityIncId_;

	public const int TagIdFieldNumber = 8;

	private int tagId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityIncId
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
	public int TagId
	{
		get
		{
			return tagId_;
		}
		set
		{
			tagId_ = value;
		}
	}

	public static FsmNotifyLevelPlayEventRequest Create()
	{
		return new FsmNotifyLevelPlayEventRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmNotifyLevelPlayEventRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmNotifyLevelPlayEventRequest(FsmNotifyLevelPlayEventRequest other)
		: this()
	{
		entityIncId_ = other.entityIncId_;
		tagId_ = other.tagId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmNotifyLevelPlayEventRequest Clone()
	{
		return new FsmNotifyLevelPlayEventRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FsmNotifyLevelPlayEventRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FsmNotifyLevelPlayEventRequest other)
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
		if (TagId != other.TagId)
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
		if (EntityIncId != 0)
		{
			num ^= EntityIncId.GetHashCode();
		}
		if (TagId != 0)
		{
			num ^= TagId.GetHashCode();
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
		if (TagId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(TagId);
		}
		if (EntityIncId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(EntityIncId);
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
		if (EntityIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityIncId);
		}
		if (TagId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TagId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FsmNotifyLevelPlayEventRequest other)
	{
		if (other != null)
		{
			if (other.EntityIncId != 0)
			{
				EntityIncId = other.EntityIncId;
			}
			if (other.TagId != 0)
			{
				TagId = other.TagId;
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
				TagId = input.ReadInt32();
				break;
			case 120u:
				EntityIncId = input.ReadInt32();
				break;
			}
		}
	}
}
