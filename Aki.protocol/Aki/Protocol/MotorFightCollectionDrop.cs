using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorFightCollectionDrop : IMessage<MotorFightCollectionDrop>, IMessage, IEquatable<MotorFightCollectionDrop>, IDeepCloneable<MotorFightCollectionDrop>, IBufferMessage
{
	private static readonly MessageParser<MotorFightCollectionDrop> _parser = new MessageParser<MotorFightCollectionDrop>((Func<MotorFightCollectionDrop>)(() => new MotorFightCollectionDrop()));

	private UnknownFieldSet _unknownFields;

	public const int PosFieldNumber = 1;

	private MotorFightCollectionPos pos_;

	public const int CollectionIdFieldNumber = 2;

	private int collectionId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorFightCollectionDrop> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightCollectionPos Pos
	{
		get
		{
			return pos_;
		}
		set
		{
			pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CollectionId
	{
		get
		{
			return collectionId_;
		}
		set
		{
			collectionId_ = value;
		}
	}

	public static MotorFightCollectionDrop Create()
	{
		return new MotorFightCollectionDrop();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightCollectionDrop()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightCollectionDrop(MotorFightCollectionDrop other)
		: this()
	{
		pos_ = other.pos_;
		collectionId_ = other.collectionId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightCollectionDrop Clone()
	{
		return new MotorFightCollectionDrop(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightCollectionDrop);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightCollectionDrop other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Pos != other.Pos)
		{
			return false;
		}
		if (CollectionId != other.CollectionId)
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
		if (Pos != MotorFightCollectionPos.First)
		{
			num ^= Pos.GetHashCode();
		}
		if (CollectionId != 0)
		{
			num ^= CollectionId.GetHashCode();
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
		if (Pos != MotorFightCollectionPos.First)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Pos);
		}
		if (CollectionId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CollectionId);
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
		if (Pos != MotorFightCollectionPos.First)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Pos);
		}
		if (CollectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CollectionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightCollectionDrop other)
	{
		if (other != null)
		{
			if (other.Pos != MotorFightCollectionPos.First)
			{
				Pos = other.Pos;
			}
			if (other.CollectionId != 0)
			{
				CollectionId = other.CollectionId;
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
				Pos = (MotorFightCollectionPos)input.ReadEnum();
				break;
			case 16u:
				CollectionId = input.ReadInt32();
				break;
			}
		}
	}
}
