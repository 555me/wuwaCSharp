using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CombatValDecayBeginNotify)]
public sealed class CombatValDecayBeginNotify : IMessage<CombatValDecayBeginNotify>, IMessage, IEquatable<CombatValDecayBeginNotify>, IDeepCloneable<CombatValDecayBeginNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 10;

	private CombatValType type_;

	public const int ValueFieldNumber = 9;

	private int value_;

	public const int DecayRemainFieldNumber = 13;

	private int decayRemain_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatValType Type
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
	public int Value
	{
		get
		{
			return value_;
		}
		set
		{
			value_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DecayRemain
	{
		get
		{
			return decayRemain_;
		}
		set
		{
			decayRemain_ = value;
		}
	}

	public static CombatValDecayBeginNotify Create()
	{
		return new CombatValDecayBeginNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatValDecayBeginNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatValDecayBeginNotify(CombatValDecayBeginNotify other)
		: this()
	{
		type_ = other.type_;
		value_ = other.value_;
		decayRemain_ = other.decayRemain_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatValDecayBeginNotify Clone()
	{
		return new CombatValDecayBeginNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CombatValDecayBeginNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatValDecayBeginNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (Value != other.Value)
		{
			return false;
		}
		if (DecayRemain != other.DecayRemain)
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
		if (Type != CombatValType.CvtNone)
		{
			num ^= Type.GetHashCode();
		}
		if (Value != 0)
		{
			num ^= Value.GetHashCode();
		}
		if (DecayRemain != 0)
		{
			num ^= DecayRemain.GetHashCode();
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
		if (Value != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(Value);
		}
		if (Type != CombatValType.CvtNone)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)Type);
		}
		if (DecayRemain != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(DecayRemain);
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
		if (Type != CombatValType.CvtNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Value != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Value);
		}
		if (DecayRemain != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecayRemain);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatValDecayBeginNotify other)
	{
		if (other != null)
		{
			if (other.Type != CombatValType.CvtNone)
			{
				Type = other.Type;
			}
			if (other.Value != 0)
			{
				Value = other.Value;
			}
			if (other.DecayRemain != 0)
			{
				DecayRemain = other.DecayRemain;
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
			case 72u:
				Value = input.ReadInt32();
				break;
			case 80u:
				Type = (CombatValType)input.ReadEnum();
				break;
			case 104u:
				DecayRemain = input.ReadInt32();
				break;
			}
		}
	}
}
