using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CookingInfo : IMessage<CookingInfo>, IMessage, IEquatable<CookingInfo>, IDeepCloneable<CookingInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CookingLevelFieldNumber = 1;

	private int cookingLevel_;

	public const int TotalProficiencysFieldNumber = 2;

	private int totalProficiencys_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CookingLevel
	{
		get
		{
			return cookingLevel_;
		}
		set
		{
			cookingLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalProficiencys
	{
		get
		{
			return totalProficiencys_;
		}
		set
		{
			totalProficiencys_ = value;
		}
	}

	public static CookingInfo Create()
	{
		return new CookingInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookingInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookingInfo(CookingInfo other)
		: this()
	{
		cookingLevel_ = other.cookingLevel_;
		totalProficiencys_ = other.totalProficiencys_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookingInfo Clone()
	{
		return new CookingInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CookingInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CookingInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CookingLevel != other.CookingLevel)
		{
			return false;
		}
		if (TotalProficiencys != other.TotalProficiencys)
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
		if (CookingLevel != 0)
		{
			num ^= CookingLevel.GetHashCode();
		}
		if (TotalProficiencys != 0)
		{
			num ^= TotalProficiencys.GetHashCode();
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
		if (CookingLevel != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CookingLevel);
		}
		if (TotalProficiencys != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TotalProficiencys);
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
		if (CookingLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CookingLevel);
		}
		if (TotalProficiencys != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalProficiencys);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CookingInfo other)
	{
		if (other != null)
		{
			if (other.CookingLevel != 0)
			{
				CookingLevel = other.CookingLevel;
			}
			if (other.TotalProficiencys != 0)
			{
				TotalProficiencys = other.TotalProficiencys;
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
				CookingLevel = input.ReadInt32();
				break;
			case 16u:
				TotalProficiencys = input.ReadInt32();
				break;
			}
		}
	}
}
