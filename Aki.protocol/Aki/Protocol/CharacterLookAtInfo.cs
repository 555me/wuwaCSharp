using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CharacterLookAtInfo : IMessage<CharacterLookAtInfo>, IMessage, IEquatable<CharacterLookAtInfo>, IDeepCloneable<CharacterLookAtInfo>, IBufferMessage
{
	private static readonly MessageParser<CharacterLookAtInfo> _parser = new MessageParser<CharacterLookAtInfo>((Func<CharacterLookAtInfo>)(() => new CharacterLookAtInfo()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int EntityIdFieldNumber = 1;

	private int entityId_;

	public const int TargetTypeFieldNumber = 2;

	private int targetType_;

	public const int TargetEntityIdFieldNumber = 3;

	private static readonly int TargetEntityIdDefaultValue = 0;

	private int targetEntityId_;

	public const int TargetPosFieldNumber = 4;

	private Vector targetPos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CharacterLookAtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityId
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
	public int TargetType
	{
		get
		{
			return targetType_;
		}
		set
		{
			targetType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetEntityId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return targetEntityId_;
			}
			return TargetEntityIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			targetEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTargetEntityId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector TargetPos
	{
		get
		{
			return targetPos_;
		}
		set
		{
			targetPos_ = value;
		}
	}

	public static CharacterLookAtInfo Create()
	{
		return new CharacterLookAtInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterLookAtInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterLookAtInfo(CharacterLookAtInfo other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		entityId_ = other.entityId_;
		targetType_ = other.targetType_;
		targetEntityId_ = other.targetEntityId_;
		targetPos_ = ((other.targetPos_ != null) ? other.targetPos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterLookAtInfo Clone()
	{
		return new CharacterLookAtInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTargetEntityId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CharacterLookAtInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CharacterLookAtInfo other)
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
		if (TargetType != other.TargetType)
		{
			return false;
		}
		if (TargetEntityId != other.TargetEntityId)
		{
			return false;
		}
		if (!object.Equals(TargetPos, other.TargetPos))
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
		if (EntityId != 0)
		{
			num ^= EntityId.GetHashCode();
		}
		if (TargetType != 0)
		{
			num ^= TargetType.GetHashCode();
		}
		if (HasTargetEntityId)
		{
			num ^= TargetEntityId.GetHashCode();
		}
		if (targetPos_ != null)
		{
			num ^= TargetPos.GetHashCode();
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
		if (EntityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EntityId);
		}
		if (TargetType != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TargetType);
		}
		if (HasTargetEntityId)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TargetEntityId);
		}
		if (targetPos_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)TargetPos);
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
		if (EntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityId);
		}
		if (TargetType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetType);
		}
		if (HasTargetEntityId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetEntityId);
		}
		if (targetPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TargetPos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CharacterLookAtInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0)
		{
			EntityId = other.EntityId;
		}
		if (other.TargetType != 0)
		{
			TargetType = other.TargetType;
		}
		if (other.HasTargetEntityId)
		{
			TargetEntityId = other.TargetEntityId;
		}
		if (other.targetPos_ != null)
		{
			if (targetPos_ == null)
			{
				TargetPos = new Vector();
			}
			TargetPos.MergeFrom(other.TargetPos);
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
			case 8u:
				EntityId = input.ReadInt32();
				break;
			case 16u:
				TargetType = input.ReadInt32();
				break;
			case 24u:
				TargetEntityId = input.ReadInt32();
				break;
			case 34u:
				if (targetPos_ == null)
				{
					TargetPos = new Vector();
				}
				input.ReadMessage((IMessage)(object)TargetPos);
				break;
			}
		}
	}
}
