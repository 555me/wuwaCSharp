using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ExploreSkillActionGroupResponse)]
public sealed class ExploreSkillActionGroupResponse : IMessage<ExploreSkillActionGroupResponse>, IMessage, IEquatable<ExploreSkillActionGroupResponse>, IDeepCloneable<ExploreSkillActionGroupResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 15;

	private long entityId_;

	public const int TypeFieldNumber = 10;

	private ExploreSkillActionGroupType type_;

	public const int CodeFieldNumber = 12;

	private ErrorCode code_;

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
	public ExploreSkillActionGroupType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	public static ExploreSkillActionGroupResponse Create()
	{
		return new ExploreSkillActionGroupResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillActionGroupResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillActionGroupResponse(ExploreSkillActionGroupResponse other)
		: this()
	{
		entityId_ = other.entityId_;
		type_ = other.type_;
		code_ = other.code_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillActionGroupResponse Clone()
	{
		return new ExploreSkillActionGroupResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExploreSkillActionGroupResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExploreSkillActionGroupResponse other)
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
		if (Type != other.Type)
		{
			return false;
		}
		if (Code != other.Code)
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
		if (Type != ExploreSkillActionGroupType.Custom)
		{
			num ^= Type.GetHashCode();
		}
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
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
		if (Type != ExploreSkillActionGroupType.Custom)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)Type);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)Code);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(EntityId);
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
		if (Type != ExploreSkillActionGroupType.Custom)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExploreSkillActionGroupResponse other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.Type != ExploreSkillActionGroupType.Custom)
			{
				Type = other.Type;
			}
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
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
			case 80u:
				Type = (ExploreSkillActionGroupType)input.ReadEnum();
				break;
			case 96u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 120u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
