using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MoonPhaseSelect : IMessage<MoonPhaseSelect>, IMessage, IEquatable<MoonPhaseSelect>, IDeepCloneable<MoonPhaseSelect>, IBufferMessage
{
	private static readonly MessageParser<MoonPhaseSelect> _parser = new MessageParser<MoonPhaseSelect>((Func<MoonPhaseSelect>)(() => new MoonPhaseSelect()));

	private UnknownFieldSet _unknownFields;

	public const int MoonPhaseIdFieldNumber = 1;

	private int moonPhaseId_;

	public const int Label1FieldNumber = 2;

	private int label1_;

	public const int Label2FieldNumber = 3;

	private int label2_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MoonPhaseSelect> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoonPhaseId
	{
		get
		{
			return moonPhaseId_;
		}
		set
		{
			moonPhaseId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Label1
	{
		get
		{
			return label1_;
		}
		set
		{
			label1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Label2
	{
		get
		{
			return label2_;
		}
		set
		{
			label2_ = value;
		}
	}

	public static MoonPhaseSelect Create()
	{
		return new MoonPhaseSelect();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoonPhaseSelect()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoonPhaseSelect(MoonPhaseSelect other)
		: this()
	{
		moonPhaseId_ = other.moonPhaseId_;
		label1_ = other.label1_;
		label2_ = other.label2_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoonPhaseSelect Clone()
	{
		return new MoonPhaseSelect(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MoonPhaseSelect);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MoonPhaseSelect other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MoonPhaseId != other.MoonPhaseId)
		{
			return false;
		}
		if (Label1 != other.Label1)
		{
			return false;
		}
		if (Label2 != other.Label2)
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
		if (MoonPhaseId != 0)
		{
			num ^= MoonPhaseId.GetHashCode();
		}
		if (Label1 != 0)
		{
			num ^= Label1.GetHashCode();
		}
		if (Label2 != 0)
		{
			num ^= Label2.GetHashCode();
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
		if (MoonPhaseId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MoonPhaseId);
		}
		if (Label1 != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Label1);
		}
		if (Label2 != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Label2);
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
		if (MoonPhaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoonPhaseId);
		}
		if (Label1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Label1);
		}
		if (Label2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Label2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MoonPhaseSelect other)
	{
		if (other != null)
		{
			if (other.MoonPhaseId != 0)
			{
				MoonPhaseId = other.MoonPhaseId;
			}
			if (other.Label1 != 0)
			{
				Label1 = other.Label1;
			}
			if (other.Label2 != 0)
			{
				Label2 = other.Label2;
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
				MoonPhaseId = input.ReadInt32();
				break;
			case 16u:
				Label1 = input.ReadInt32();
				break;
			case 24u:
				Label2 = input.ReadInt32();
				break;
			}
		}
	}
}
