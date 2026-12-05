using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FormationAttr : IMessage<FormationAttr>, IMessage, IEquatable<FormationAttr>, IDeepCloneable<FormationAttr>, IBufferMessage
{
	private static readonly MessageParser<FormationAttr> _parser = new MessageParser<FormationAttr>((Func<FormationAttr>)(() => new FormationAttr()));

	private UnknownFieldSet _unknownFields;

	public const int AttrIdFieldNumber = 1;

	private int attrId_;

	public const int RatioFieldNumber = 2;

	private int ratio_;

	public const int BaseMaxValueFieldNumber = 3;

	private int baseMaxValue_;

	public const int MaxValueFieldNumber = 4;

	private int maxValue_;

	public const int CurrentValueFieldNumber = 5;

	private int currentValue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FormationAttr> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttrId
	{
		get
		{
			return attrId_;
		}
		set
		{
			attrId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Ratio
	{
		get
		{
			return ratio_;
		}
		set
		{
			ratio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BaseMaxValue
	{
		get
		{
			return baseMaxValue_;
		}
		set
		{
			baseMaxValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxValue
	{
		get
		{
			return maxValue_;
		}
		set
		{
			maxValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrentValue
	{
		get
		{
			return currentValue_;
		}
		set
		{
			currentValue_ = value;
		}
	}

	public static FormationAttr Create()
	{
		return new FormationAttr();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationAttr()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationAttr(FormationAttr other)
		: this()
	{
		attrId_ = other.attrId_;
		ratio_ = other.ratio_;
		baseMaxValue_ = other.baseMaxValue_;
		maxValue_ = other.maxValue_;
		currentValue_ = other.currentValue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationAttr Clone()
	{
		return new FormationAttr(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FormationAttr);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FormationAttr other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AttrId != other.AttrId)
		{
			return false;
		}
		if (Ratio != other.Ratio)
		{
			return false;
		}
		if (BaseMaxValue != other.BaseMaxValue)
		{
			return false;
		}
		if (MaxValue != other.MaxValue)
		{
			return false;
		}
		if (CurrentValue != other.CurrentValue)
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
		if (AttrId != 0)
		{
			num ^= AttrId.GetHashCode();
		}
		if (Ratio != 0)
		{
			num ^= Ratio.GetHashCode();
		}
		if (BaseMaxValue != 0)
		{
			num ^= BaseMaxValue.GetHashCode();
		}
		if (MaxValue != 0)
		{
			num ^= MaxValue.GetHashCode();
		}
		if (CurrentValue != 0)
		{
			num ^= CurrentValue.GetHashCode();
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
		if (AttrId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AttrId);
		}
		if (Ratio != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Ratio);
		}
		if (BaseMaxValue != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BaseMaxValue);
		}
		if (MaxValue != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MaxValue);
		}
		if (CurrentValue != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(CurrentValue);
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
		if (AttrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttrId);
		}
		if (Ratio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ratio);
		}
		if (BaseMaxValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseMaxValue);
		}
		if (MaxValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxValue);
		}
		if (CurrentValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FormationAttr other)
	{
		if (other != null)
		{
			if (other.AttrId != 0)
			{
				AttrId = other.AttrId;
			}
			if (other.Ratio != 0)
			{
				Ratio = other.Ratio;
			}
			if (other.BaseMaxValue != 0)
			{
				BaseMaxValue = other.BaseMaxValue;
			}
			if (other.MaxValue != 0)
			{
				MaxValue = other.MaxValue;
			}
			if (other.CurrentValue != 0)
			{
				CurrentValue = other.CurrentValue;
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
				AttrId = input.ReadInt32();
				break;
			case 16u:
				Ratio = input.ReadInt32();
				break;
			case 24u:
				BaseMaxValue = input.ReadInt32();
				break;
			case 32u:
				MaxValue = input.ReadInt32();
				break;
			case 40u:
				CurrentValue = input.ReadInt32();
				break;
			}
		}
	}
}
