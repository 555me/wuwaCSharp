using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CharacterMoveToPointConfig : IMessage<CharacterMoveToPointConfig>, IMessage, IEquatable<CharacterMoveToPointConfig>, IDeepCloneable<CharacterMoveToPointConfig>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetPosFieldNumber = 1;

	private Vector targetPos_;

	public const int MoveTypeFieldNumber = 2;

	private int moveType_;

	public const int IsExactFieldNumber = 3;

	private bool isExact_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoveType
	{
		get
		{
			return moveType_;
		}
		set
		{
			moveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsExact
	{
		get
		{
			return isExact_;
		}
		set
		{
			isExact_ = value;
		}
	}

	public static CharacterMoveToPointConfig Create()
	{
		return new CharacterMoveToPointConfig();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterMoveToPointConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterMoveToPointConfig(CharacterMoveToPointConfig other)
		: this()
	{
		targetPos_ = ((other.targetPos_ != null) ? other.targetPos_.Clone() : null);
		moveType_ = other.moveType_;
		isExact_ = other.isExact_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterMoveToPointConfig Clone()
	{
		return new CharacterMoveToPointConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CharacterMoveToPointConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CharacterMoveToPointConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TargetPos, other.TargetPos))
		{
			return false;
		}
		if (MoveType != other.MoveType)
		{
			return false;
		}
		if (IsExact != other.IsExact)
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
		if (targetPos_ != null)
		{
			num ^= TargetPos.GetHashCode();
		}
		if (MoveType != 0)
		{
			num ^= MoveType.GetHashCode();
		}
		if (IsExact)
		{
			num ^= IsExact.GetHashCode();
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
		if (targetPos_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)TargetPos);
		}
		if (MoveType != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MoveType);
		}
		if (IsExact)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsExact);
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
		if (targetPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TargetPos);
		}
		if (MoveType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveType);
		}
		if (IsExact)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CharacterMoveToPointConfig other)
	{
		if (other == null)
		{
			return;
		}
		if (other.targetPos_ != null)
		{
			if (targetPos_ == null)
			{
				TargetPos = new Vector();
			}
			TargetPos.MergeFrom(other.TargetPos);
		}
		if (other.MoveType != 0)
		{
			MoveType = other.MoveType;
		}
		if (other.IsExact)
		{
			IsExact = other.IsExact;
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
				if (targetPos_ == null)
				{
					TargetPos = new Vector();
				}
				input.ReadMessage((IMessage)(object)TargetPos);
				break;
			case 16u:
				MoveType = input.ReadInt32();
				break;
			case 24u:
				IsExact = input.ReadBool();
				break;
			}
		}
	}
}
