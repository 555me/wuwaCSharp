using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueAttChange : IMessage<RoverRogueAttChange>, IMessage, IEquatable<RoverRogueAttChange>, IDeepCloneable<RoverRogueAttChange>, IBufferMessage
{
	private static readonly MessageParser<RoverRogueAttChange> _parser = new MessageParser<RoverRogueAttChange>((Func<RoverRogueAttChange>)(() => new RoverRogueAttChange()));

	private UnknownFieldSet _unknownFields;

	public const int AttIdFieldNumber = 1;

	private int attId_;

	public const int ChangeAttValueFieldNumber = 2;

	private int changeAttValue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoverRogueAttChange> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttId
	{
		get
		{
			return attId_;
		}
		set
		{
			attId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChangeAttValue
	{
		get
		{
			return changeAttValue_;
		}
		set
		{
			changeAttValue_ = value;
		}
	}

	public static RoverRogueAttChange Create()
	{
		return new RoverRogueAttChange();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueAttChange()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueAttChange(RoverRogueAttChange other)
		: this()
	{
		attId_ = other.attId_;
		changeAttValue_ = other.changeAttValue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueAttChange Clone()
	{
		return new RoverRogueAttChange(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueAttChange);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueAttChange other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AttId != other.AttId)
		{
			return false;
		}
		if (ChangeAttValue != other.ChangeAttValue)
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
		if (AttId != 0)
		{
			num ^= AttId.GetHashCode();
		}
		if (ChangeAttValue != 0)
		{
			num ^= ChangeAttValue.GetHashCode();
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
		if (AttId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AttId);
		}
		if (ChangeAttValue != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ChangeAttValue);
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
		if (AttId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttId);
		}
		if (ChangeAttValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangeAttValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueAttChange other)
	{
		if (other != null)
		{
			if (other.AttId != 0)
			{
				AttId = other.AttId;
			}
			if (other.ChangeAttValue != 0)
			{
				ChangeAttValue = other.ChangeAttValue;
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
				AttId = input.ReadInt32();
				break;
			case 16u:
				ChangeAttValue = input.ReadInt32();
				break;
			}
		}
	}
}
