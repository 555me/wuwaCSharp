using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CostCombinationInfo : IMessage<CostCombinationInfo>, IMessage, IEquatable<CostCombinationInfo>, IDeepCloneable<CostCombinationInfo>, IBufferMessage
{
	private static readonly MessageParser<CostCombinationInfo> _parser = new MessageParser<CostCombinationInfo>((Func<CostCombinationInfo>)(() => new CostCombinationInfo()));

	private UnknownFieldSet _unknownFields;

	public const int CostIdFieldNumber = 1;

	private int costId_;

	public const int UsageFieldNumber = 2;

	private int usage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CostCombinationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CostId
	{
		get
		{
			return costId_;
		}
		set
		{
			costId_ = value;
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

	public static CostCombinationInfo Create()
	{
		return new CostCombinationInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CostCombinationInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CostCombinationInfo(CostCombinationInfo other)
		: this()
	{
		costId_ = other.costId_;
		usage_ = other.usage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CostCombinationInfo Clone()
	{
		return new CostCombinationInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CostCombinationInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CostCombinationInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CostId != other.CostId)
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
		if (CostId != 0)
		{
			num ^= CostId.GetHashCode();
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
		if (CostId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CostId);
		}
		if (Usage != 0)
		{
			output.WriteRawTag((byte)16);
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
		if (CostId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostId);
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
	public void MergeFrom(CostCombinationInfo other)
	{
		if (other != null)
		{
			if (other.CostId != 0)
			{
				CostId = other.CostId;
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
				CostId = input.ReadInt32();
				break;
			case 16u:
				Usage = input.ReadInt32();
				break;
			}
		}
	}
}
