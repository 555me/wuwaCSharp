using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EntityRewardItemPb : IMessage<EntityRewardItemPb>, IMessage, IEquatable<EntityRewardItemPb>, IDeepCloneable<EntityRewardItemPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HasCountFieldNumber = 1;

	private int hasCount_;

	public const int NextResetTimeFieldNumber = 2;

	private long nextResetTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HasCount
	{
		get
		{
			return hasCount_;
		}
		set
		{
			hasCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NextResetTime
	{
		get
		{
			return nextResetTime_;
		}
		set
		{
			nextResetTime_ = value;
		}
	}

	public static EntityRewardItemPb Create()
	{
		return new EntityRewardItemPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityRewardItemPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityRewardItemPb(EntityRewardItemPb other)
		: this()
	{
		hasCount_ = other.hasCount_;
		nextResetTime_ = other.nextResetTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityRewardItemPb Clone()
	{
		return new EntityRewardItemPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityRewardItemPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityRewardItemPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HasCount != other.HasCount)
		{
			return false;
		}
		if (NextResetTime != other.NextResetTime)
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
		if (HasCount != 0)
		{
			num ^= HasCount.GetHashCode();
		}
		if (NextResetTime != 0L)
		{
			num ^= NextResetTime.GetHashCode();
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
		if (HasCount != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(HasCount);
		}
		if (NextResetTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(NextResetTime);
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
		if (HasCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HasCount);
		}
		if (NextResetTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextResetTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityRewardItemPb other)
	{
		if (other != null)
		{
			if (other.HasCount != 0)
			{
				HasCount = other.HasCount;
			}
			if (other.NextResetTime != 0L)
			{
				NextResetTime = other.NextResetTime;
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
			case 8u:
				HasCount = input.ReadInt32();
				break;
			case 16u:
				NextResetTime = input.ReadInt64();
				break;
			}
		}
	}
}
