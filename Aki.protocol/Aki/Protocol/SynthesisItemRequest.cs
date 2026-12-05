using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SynthesisItemRequest)]
public sealed class SynthesisItemRequest : IMessage<SynthesisItemRequest>, IMessage, IEquatable<SynthesisItemRequest>, IDeepCloneable<SynthesisItemRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 14;

	private int id_;

	public const int RoleIdFieldNumber = 11;

	private int roleId_;

	public const int CountFieldNumber = 12;

	private int count_;

	public const int InteractEntityIdFieldNumber = 13;

	private long interactEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InteractEntityId
	{
		get
		{
			return interactEntityId_;
		}
		set
		{
			interactEntityId_ = value;
		}
	}

	public static SynthesisItemRequest Create()
	{
		return new SynthesisItemRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisItemRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisItemRequest(SynthesisItemRequest other)
		: this()
	{
		id_ = other.id_;
		roleId_ = other.roleId_;
		count_ = other.count_;
		interactEntityId_ = other.interactEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisItemRequest Clone()
	{
		return new SynthesisItemRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SynthesisItemRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SynthesisItemRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (InteractEntityId != other.InteractEntityId)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (InteractEntityId != 0L)
		{
			num ^= InteractEntityId.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(RoleId);
		}
		if (Count != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Count);
		}
		if (InteractEntityId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(InteractEntityId);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(Id);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (InteractEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InteractEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SynthesisItemRequest other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.InteractEntityId != 0L)
			{
				InteractEntityId = other.InteractEntityId;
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
			case 88u:
				RoleId = input.ReadInt32();
				break;
			case 96u:
				Count = input.ReadInt32();
				break;
			case 104u:
				InteractEntityId = input.ReadInt64();
				break;
			case 112u:
				Id = input.ReadInt32();
				break;
			}
		}
	}
}
