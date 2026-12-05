using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BuffStackCountRequest)]
public sealed class BuffStackCountRequest : IMessage<BuffStackCountRequest>, IMessage, IEquatable<BuffStackCountRequest>, IDeepCloneable<BuffStackCountRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HandleIdFieldNumber = 11;

	private int handleId_;

	public const int NewStackCountFieldNumber = 9;

	private int newStackCount_;

	public const int IsPrematureRemovalFieldNumber = 3;

	private bool isPrematureRemoval_;

	public const int InstigatorIdFieldNumber = 15;

	private long instigatorId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandleId
	{
		get
		{
			return handleId_;
		}
		set
		{
			handleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NewStackCount
	{
		get
		{
			return newStackCount_;
		}
		set
		{
			newStackCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPrematureRemoval
	{
		get
		{
			return isPrematureRemoval_;
		}
		set
		{
			isPrematureRemoval_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InstigatorId
	{
		get
		{
			return instigatorId_;
		}
		set
		{
			instigatorId_ = value;
		}
	}

	public static BuffStackCountRequest Create()
	{
		return new BuffStackCountRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountRequest(BuffStackCountRequest other)
		: this()
	{
		handleId_ = other.handleId_;
		newStackCount_ = other.newStackCount_;
		isPrematureRemoval_ = other.isPrematureRemoval_;
		instigatorId_ = other.instigatorId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountRequest Clone()
	{
		return new BuffStackCountRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BuffStackCountRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BuffStackCountRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HandleId != other.HandleId)
		{
			return false;
		}
		if (NewStackCount != other.NewStackCount)
		{
			return false;
		}
		if (IsPrematureRemoval != other.IsPrematureRemoval)
		{
			return false;
		}
		if (InstigatorId != other.InstigatorId)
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
		if (HandleId != 0)
		{
			num ^= HandleId.GetHashCode();
		}
		if (NewStackCount != 0)
		{
			num ^= NewStackCount.GetHashCode();
		}
		if (IsPrematureRemoval)
		{
			num ^= IsPrematureRemoval.GetHashCode();
		}
		if (InstigatorId != 0L)
		{
			num ^= InstigatorId.GetHashCode();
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
		if (IsPrematureRemoval)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsPrematureRemoval);
		}
		if (NewStackCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(NewStackCount);
		}
		if (HandleId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(HandleId);
		}
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(InstigatorId);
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
		if (HandleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandleId);
		}
		if (NewStackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewStackCount);
		}
		if (IsPrematureRemoval)
		{
			num += 2;
		}
		if (InstigatorId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstigatorId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BuffStackCountRequest other)
	{
		if (other != null)
		{
			if (other.HandleId != 0)
			{
				HandleId = other.HandleId;
			}
			if (other.NewStackCount != 0)
			{
				NewStackCount = other.NewStackCount;
			}
			if (other.IsPrematureRemoval)
			{
				IsPrematureRemoval = other.IsPrematureRemoval;
			}
			if (other.InstigatorId != 0L)
			{
				InstigatorId = other.InstigatorId;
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
			case 24u:
				IsPrematureRemoval = input.ReadBool();
				break;
			case 72u:
				NewStackCount = input.ReadInt32();
				break;
			case 88u:
				HandleId = input.ReadInt32();
				break;
			case 120u:
				InstigatorId = input.ReadInt64();
				break;
			}
		}
	}
}
