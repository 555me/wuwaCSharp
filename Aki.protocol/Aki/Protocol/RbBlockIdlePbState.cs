using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RbBlockIdlePbState : IMessage<RbBlockIdlePbState>, IMessage, IEquatable<RbBlockIdlePbState>, IDeepCloneable<RbBlockIdlePbState>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PositionFieldNumber = 6;

	private Vector position_;

	public const int RotationFieldNumber = 7;

	private Vector rotation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Position
	{
		get
		{
			return position_;
		}
		set
		{
			position_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
		}
	}

	public static RbBlockIdlePbState Create()
	{
		return new RbBlockIdlePbState();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockIdlePbState()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockIdlePbState(RbBlockIdlePbState other)
		: this()
	{
		position_ = ((other.position_ != null) ? other.position_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockIdlePbState Clone()
	{
		return new RbBlockIdlePbState(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RbBlockIdlePbState);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RbBlockIdlePbState other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Position, other.Position))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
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
		if (position_ != null)
		{
			num ^= Position.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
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
		if (position_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Position);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)Rotation);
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
		if (position_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Position);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RbBlockIdlePbState other)
	{
		if (other == null)
		{
			return;
		}
		if (other.position_ != null)
		{
			if (position_ == null)
			{
				Position = new Vector();
			}
			Position.MergeFrom(other.Position);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Vector();
			}
			Rotation.MergeFrom(other.Rotation);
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
			case 50u:
				if (position_ == null)
				{
					Position = new Vector();
				}
				input.ReadMessage((IMessage)(object)Position);
				break;
			case 58u:
				if (rotation_ == null)
				{
					Rotation = new Vector();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			}
		}
	}
}
