using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CookFoodRequest)]
public sealed class CookFoodRequest : IMessage<CookFoodRequest>, IMessage, IEquatable<CookFoodRequest>, IDeepCloneable<CookFoodRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 13;

	private int id_;

	public const int RoleIdFieldNumber = 14;

	private int roleId_;

	public const int CookCountFieldNumber = 10;

	private int cookCount_;

	public const int InteractEntityIdFieldNumber = 3;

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
	public int CookCount
	{
		get
		{
			return cookCount_;
		}
		set
		{
			cookCount_ = value;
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

	public static CookFoodRequest Create()
	{
		return new CookFoodRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookFoodRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookFoodRequest(CookFoodRequest other)
		: this()
	{
		id_ = other.id_;
		roleId_ = other.roleId_;
		cookCount_ = other.cookCount_;
		interactEntityId_ = other.interactEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookFoodRequest Clone()
	{
		return new CookFoodRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CookFoodRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CookFoodRequest other)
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
		if (CookCount != other.CookCount)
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
		if (CookCount != 0)
		{
			num ^= CookCount.GetHashCode();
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
		if (InteractEntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(InteractEntityId);
		}
		if (CookCount != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(CookCount);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Id);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(RoleId);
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
		if (CookCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CookCount);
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
	public void MergeFrom(CookFoodRequest other)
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
			if (other.CookCount != 0)
			{
				CookCount = other.CookCount;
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
			case 24u:
				InteractEntityId = input.ReadInt64();
				break;
			case 80u:
				CookCount = input.ReadInt32();
				break;
			case 104u:
				Id = input.ReadInt32();
				break;
			case 112u:
				RoleId = input.ReadInt32();
				break;
			}
		}
	}
}
