using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PbAdviceContent : IMessage<PbAdviceContent>, IMessage, IEquatable<PbAdviceContent>, IDeepCloneable<PbAdviceContent>, IBufferMessage
{
	private static readonly MessageParser<PbAdviceContent> _parser = new MessageParser<PbAdviceContent>((Func<PbAdviceContent>)(() => new PbAdviceContent()));

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private PbAdviceContentType type_;

	public const int IdFieldNumber = 2;

	private int id_;

	public const int WordFieldNumber = 3;

	private int word_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PbAdviceContent> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbAdviceContentType Type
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
	public int Word
	{
		get
		{
			return word_;
		}
		set
		{
			word_ = value;
		}
	}

	public static PbAdviceContent Create()
	{
		return new PbAdviceContent();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbAdviceContent()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbAdviceContent(PbAdviceContent other)
		: this()
	{
		type_ = other.type_;
		id_ = other.id_;
		word_ = other.word_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbAdviceContent Clone()
	{
		return new PbAdviceContent(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PbAdviceContent);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PbAdviceContent other)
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
		if (Id != other.Id)
		{
			return false;
		}
		if (Word != other.Word)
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
		if (Type != PbAdviceContentType.Sentence)
		{
			num ^= Type.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Word != 0)
		{
			num ^= Word.GetHashCode();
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
		if (Type != PbAdviceContentType.Sentence)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Type);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Id);
		}
		if (Word != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Word);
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
		if (Type != PbAdviceContentType.Sentence)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Word != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Word);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PbAdviceContent other)
	{
		if (other != null)
		{
			if (other.Type != PbAdviceContentType.Sentence)
			{
				Type = other.Type;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.Word != 0)
			{
				Word = other.Word;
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
				Type = (PbAdviceContentType)input.ReadEnum();
				break;
			case 16u:
				Id = input.ReadInt32();
				break;
			case 24u:
				Word = input.ReadInt32();
				break;
			}
		}
	}
}
