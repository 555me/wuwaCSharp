using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LevelPlayStateNotify)]
public sealed class LevelPlayStateNotify : IMessage<LevelPlayStateNotify>, IMessage, IEquatable<LevelPlayStateNotify>, IDeepCloneable<LevelPlayStateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 2;

	private int id_;

	public const int StateFieldNumber = 14;

	private int state_;

	public const int CompleteNumberFieldNumber = 9;

	private int completeNumber_;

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
	public int State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CompleteNumber
	{
		get
		{
			return completeNumber_;
		}
		set
		{
			completeNumber_ = value;
		}
	}

	public static LevelPlayStateNotify Create()
	{
		return new LevelPlayStateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayStateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayStateNotify(LevelPlayStateNotify other)
		: this()
	{
		id_ = other.id_;
		state_ = other.state_;
		completeNumber_ = other.completeNumber_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayStateNotify Clone()
	{
		return new LevelPlayStateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LevelPlayStateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LevelPlayStateNotify other)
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
		if (State != other.State)
		{
			return false;
		}
		if (CompleteNumber != other.CompleteNumber)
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
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (CompleteNumber != 0)
		{
			num ^= CompleteNumber.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Id);
		}
		if (CompleteNumber != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(CompleteNumber);
		}
		if (State != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(State);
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
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (CompleteNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteNumber);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LevelPlayStateNotify other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.State != 0)
			{
				State = other.State;
			}
			if (other.CompleteNumber != 0)
			{
				CompleteNumber = other.CompleteNumber;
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
			case 16u:
				Id = input.ReadInt32();
				break;
			case 72u:
				CompleteNumber = input.ReadInt32();
				break;
			case 112u:
				State = input.ReadInt32();
				break;
			}
		}
	}
}
