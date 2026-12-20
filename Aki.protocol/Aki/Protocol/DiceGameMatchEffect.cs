using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchEffect : IMessage<DiceGameMatchEffect>, IMessage, IEquatable<DiceGameMatchEffect>, IDeepCloneable<DiceGameMatchEffect>, IBufferMessage
{
	private static readonly MessageParser<DiceGameMatchEffect> _parser = new MessageParser<DiceGameMatchEffect>((Func<DiceGameMatchEffect>)(() => new DiceGameMatchEffect()));

	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 1;

	private int incId_;

	public const int ConfIdFieldNumber = 2;

	private int confId_;

	public const int TriggeredCountFieldNumber = 3;

	private int triggeredCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameMatchEffect> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfId
	{
		get
		{
			return confId_;
		}
		set
		{
			confId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TriggeredCount
	{
		get
		{
			return triggeredCount_;
		}
		set
		{
			triggeredCount_ = value;
		}
	}

	public static DiceGameMatchEffect Create()
	{
		return new DiceGameMatchEffect();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchEffect()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchEffect(DiceGameMatchEffect other)
		: this()
	{
		incId_ = other.incId_;
		confId_ = other.confId_;
		triggeredCount_ = other.triggeredCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchEffect Clone()
	{
		return new DiceGameMatchEffect(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchEffect);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchEffect other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (ConfId != other.ConfId)
		{
			return false;
		}
		if (TriggeredCount != other.TriggeredCount)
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (ConfId != 0)
		{
			num ^= ConfId.GetHashCode();
		}
		if (TriggeredCount != 0)
		{
			num ^= TriggeredCount.GetHashCode();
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
		if (IncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(IncId);
		}
		if (ConfId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ConfId);
		}
		if (TriggeredCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TriggeredCount);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (ConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfId);
		}
		if (TriggeredCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggeredCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchEffect other)
	{
		if (other != null)
		{
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			if (other.ConfId != 0)
			{
				ConfId = other.ConfId;
			}
			if (other.TriggeredCount != 0)
			{
				TriggeredCount = other.TriggeredCount;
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
				IncId = input.ReadInt32();
				break;
			case 16u:
				ConfId = input.ReadInt32();
				break;
			case 24u:
				TriggeredCount = input.ReadInt32();
				break;
			}
		}
	}
}
