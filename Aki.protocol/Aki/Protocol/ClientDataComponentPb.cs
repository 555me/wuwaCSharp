using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ClientDataComponentPb : IMessage<ClientDataComponentPb>, IMessage, IEquatable<ClientDataComponentPb>, IDeepCloneable<ClientDataComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsStaticInitFieldNumber = 1;

	private bool isStaticInit_;

	public const int OwnerIdFieldNumber = 2;

	private long ownerId_;

	public const int GroupIdFieldNumber = 3;

	private int groupId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsStaticInit
	{
		get
		{
			return isStaticInit_;
		}
		set
		{
			isStaticInit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OwnerId
	{
		get
		{
			return ownerId_;
		}
		set
		{
			ownerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GroupId
	{
		get
		{
			return groupId_;
		}
		set
		{
			groupId_ = value;
		}
	}

	public static ClientDataComponentPb Create()
	{
		return new ClientDataComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientDataComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientDataComponentPb(ClientDataComponentPb other)
		: this()
	{
		isStaticInit_ = other.isStaticInit_;
		ownerId_ = other.ownerId_;
		groupId_ = other.groupId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientDataComponentPb Clone()
	{
		return new ClientDataComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ClientDataComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ClientDataComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsStaticInit != other.IsStaticInit)
		{
			return false;
		}
		if (OwnerId != other.OwnerId)
		{
			return false;
		}
		if (GroupId != other.GroupId)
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
		if (IsStaticInit)
		{
			num ^= IsStaticInit.GetHashCode();
		}
		if (OwnerId != 0L)
		{
			num ^= OwnerId.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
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
		if (IsStaticInit)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsStaticInit);
		}
		if (OwnerId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(OwnerId);
		}
		if (GroupId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(GroupId);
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
		if (IsStaticInit)
		{
			num += 2;
		}
		if (OwnerId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OwnerId);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ClientDataComponentPb other)
	{
		if (other != null)
		{
			if (other.IsStaticInit)
			{
				IsStaticInit = other.IsStaticInit;
			}
			if (other.OwnerId != 0L)
			{
				OwnerId = other.OwnerId;
			}
			if (other.GroupId != 0)
			{
				GroupId = other.GroupId;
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
				IsStaticInit = input.ReadBool();
				break;
			case 16u:
				OwnerId = input.ReadInt64();
				break;
			case 24u:
				GroupId = input.ReadInt32();
				break;
			}
		}
	}
}
