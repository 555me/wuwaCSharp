using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RbBlockMovementPbAction : IMessage<RbBlockMovementPbAction>, IMessage, IEquatable<RbBlockMovementPbAction>, IDeepCloneable<RbBlockMovementPbAction>, IBufferMessage
{
	public enum TypeOneofCase
	{
		None,
		Roll,
		Jump
	}

	private UnknownFieldSet _unknownFields;

	public const int RollFieldNumber = 1;

	public const int JumpFieldNumber = 2;

	private object type_;

	private TypeOneofCase typeCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbRollMovement Roll
	{
		get
		{
			if (typeCase_ != TypeOneofCase.Roll)
			{
				return null;
			}
			return (RbRollMovement)type_;
		}
		set
		{
			type_ = value;
			typeCase_ = ((value != null) ? TypeOneofCase.Roll : TypeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbJumpMovement Jump
	{
		get
		{
			if (typeCase_ != TypeOneofCase.Jump)
			{
				return null;
			}
			return (RbJumpMovement)type_;
		}
		set
		{
			type_ = value;
			typeCase_ = ((value != null) ? TypeOneofCase.Jump : TypeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TypeOneofCase TypeCase => typeCase_;

	public static RbBlockMovementPbAction Create()
	{
		return new RbBlockMovementPbAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockMovementPbAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockMovementPbAction(RbBlockMovementPbAction other)
		: this()
	{
		switch (other.TypeCase)
		{
		case TypeOneofCase.Roll:
			Roll = other.Roll.Clone();
			break;
		case TypeOneofCase.Jump:
			Jump = other.Jump.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockMovementPbAction Clone()
	{
		return new RbBlockMovementPbAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearType()
	{
		typeCase_ = TypeOneofCase.None;
		type_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RbBlockMovementPbAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RbBlockMovementPbAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Roll, other.Roll))
		{
			return false;
		}
		if (!object.Equals(Jump, other.Jump))
		{
			return false;
		}
		if (TypeCase != other.TypeCase)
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
		if (typeCase_ == TypeOneofCase.Roll)
		{
			num ^= Roll.GetHashCode();
		}
		if (typeCase_ == TypeOneofCase.Jump)
		{
			num ^= Jump.GetHashCode();
		}
		num ^= (int)typeCase_;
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
		if (typeCase_ == TypeOneofCase.Roll)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Roll);
		}
		if (typeCase_ == TypeOneofCase.Jump)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Jump);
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
		if (typeCase_ == TypeOneofCase.Roll)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Roll);
		}
		if (typeCase_ == TypeOneofCase.Jump)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Jump);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RbBlockMovementPbAction other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.TypeCase)
		{
		case TypeOneofCase.Roll:
			if (Roll == null)
			{
				Roll = new RbRollMovement();
			}
			Roll.MergeFrom(other.Roll);
			break;
		case TypeOneofCase.Jump:
			if (Jump == null)
			{
				Jump = new RbJumpMovement();
			}
			Jump.MergeFrom(other.Jump);
			break;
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
			case 10u:
			{
				RbRollMovement rbRollMovement = new RbRollMovement();
				if (typeCase_ == TypeOneofCase.Roll)
				{
					rbRollMovement.MergeFrom(Roll);
				}
				input.ReadMessage((IMessage)(object)rbRollMovement);
				Roll = rbRollMovement;
				break;
			}
			case 18u:
			{
				RbJumpMovement rbJumpMovement = new RbJumpMovement();
				if (typeCase_ == TypeOneofCase.Jump)
				{
					rbJumpMovement.MergeFrom(Jump);
				}
				input.ReadMessage((IMessage)(object)rbJumpMovement);
				Jump = rbJumpMovement;
				break;
			}
			}
		}
	}
}
