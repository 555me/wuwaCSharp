using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CommonTagData : IMessage<CommonTagData>, IMessage, IEquatable<CommonTagData>, IDeepCloneable<CommonTagData>, IBufferMessage
{
	private static readonly MessageParser<CommonTagData> _parser = new MessageParser<CommonTagData>((Func<CommonTagData>)(() => new CommonTagData()));

	private UnknownFieldSet _unknownFields;

	public const int TagIdFieldNumber = 1;

	private int tagId_;

	public const int IsAddFieldNumber = 2;

	private bool isAdd_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CommonTagData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TagId
	{
		get
		{
			return tagId_;
		}
		set
		{
			tagId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsAdd
	{
		get
		{
			return isAdd_;
		}
		set
		{
			isAdd_ = value;
		}
	}

	public static CommonTagData Create()
	{
		return new CommonTagData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CommonTagData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CommonTagData(CommonTagData other)
		: this()
	{
		tagId_ = other.tagId_;
		isAdd_ = other.isAdd_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CommonTagData Clone()
	{
		return new CommonTagData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CommonTagData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CommonTagData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TagId != other.TagId)
		{
			return false;
		}
		if (IsAdd != other.IsAdd)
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
		if (TagId != 0)
		{
			num ^= TagId.GetHashCode();
		}
		if (IsAdd)
		{
			num ^= IsAdd.GetHashCode();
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
		if (TagId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TagId);
		}
		if (IsAdd)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsAdd);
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
		if (TagId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TagId);
		}
		if (IsAdd)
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
	public void MergeFrom(CommonTagData other)
	{
		if (other != null)
		{
			if (other.TagId != 0)
			{
				TagId = other.TagId;
			}
			if (other.IsAdd)
			{
				IsAdd = other.IsAdd;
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
				TagId = input.ReadInt32();
				break;
			case 16u:
				IsAdd = input.ReadBool();
				break;
			}
		}
	}
}
