using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomAttrRecommendInfo : IMessage<PhantomAttrRecommendInfo>, IMessage, IEquatable<PhantomAttrRecommendInfo>, IDeepCloneable<PhantomAttrRecommendInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomAttrRecommendInfo> _parser = new MessageParser<PhantomAttrRecommendInfo>((Func<PhantomAttrRecommendInfo>)(() => new PhantomAttrRecommendInfo()));

	private UnknownFieldSet _unknownFields;

	public const int AttrTypeFieldNumber = 1;

	private int attrType_;

	public const int AddTypeFieldNumber = 2;

	private int addType_;

	public const int UsageFieldNumber = 3;

	private int usage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomAttrRecommendInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttrType
	{
		get
		{
			return attrType_;
		}
		set
		{
			attrType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AddType
	{
		get
		{
			return addType_;
		}
		set
		{
			addType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Usage
	{
		get
		{
			return usage_;
		}
		set
		{
			usage_ = value;
		}
	}

	public static PhantomAttrRecommendInfo Create()
	{
		return new PhantomAttrRecommendInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomAttrRecommendInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomAttrRecommendInfo(PhantomAttrRecommendInfo other)
		: this()
	{
		attrType_ = other.attrType_;
		addType_ = other.addType_;
		usage_ = other.usage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomAttrRecommendInfo Clone()
	{
		return new PhantomAttrRecommendInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomAttrRecommendInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomAttrRecommendInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AttrType != other.AttrType)
		{
			return false;
		}
		if (AddType != other.AddType)
		{
			return false;
		}
		if (Usage != other.Usage)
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
		if (AttrType != 0)
		{
			num ^= AttrType.GetHashCode();
		}
		if (AddType != 0)
		{
			num ^= AddType.GetHashCode();
		}
		if (Usage != 0)
		{
			num ^= Usage.GetHashCode();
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
		if (AttrType != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AttrType);
		}
		if (AddType != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(AddType);
		}
		if (Usage != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Usage);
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
		if (AttrType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttrType);
		}
		if (AddType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddType);
		}
		if (Usage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Usage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomAttrRecommendInfo other)
	{
		if (other != null)
		{
			if (other.AttrType != 0)
			{
				AttrType = other.AttrType;
			}
			if (other.AddType != 0)
			{
				AddType = other.AddType;
			}
			if (other.Usage != 0)
			{
				Usage = other.Usage;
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
				AttrType = input.ReadInt32();
				break;
			case 16u:
				AddType = input.ReadInt32();
				break;
			case 24u:
				Usage = input.ReadInt32();
				break;
			}
		}
	}
}
