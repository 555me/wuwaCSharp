using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FREvolveData : IMessage<FREvolveData>, IMessage, IEquatable<FREvolveData>, IDeepCloneable<FREvolveData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurExpFieldNumber = 1;

	private int curExp_;

	public const int CurLevelFieldNumber = 2;

	private int curLevel_;

	public const int ExpPerLevelFieldNumber = 3;

	private int expPerLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurExp
	{
		get
		{
			return curExp_;
		}
		set
		{
			curExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurLevel
	{
		get
		{
			return curLevel_;
		}
		set
		{
			curLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExpPerLevel
	{
		get
		{
			return expPerLevel_;
		}
		set
		{
			expPerLevel_ = value;
		}
	}

	public static FREvolveData Create()
	{
		return new FREvolveData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FREvolveData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FREvolveData(FREvolveData other)
		: this()
	{
		curExp_ = other.curExp_;
		curLevel_ = other.curLevel_;
		expPerLevel_ = other.expPerLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FREvolveData Clone()
	{
		return new FREvolveData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FREvolveData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FREvolveData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurExp != other.CurExp)
		{
			return false;
		}
		if (CurLevel != other.CurLevel)
		{
			return false;
		}
		if (ExpPerLevel != other.ExpPerLevel)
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
		if (CurExp != 0)
		{
			num ^= CurExp.GetHashCode();
		}
		if (CurLevel != 0)
		{
			num ^= CurLevel.GetHashCode();
		}
		if (ExpPerLevel != 0)
		{
			num ^= ExpPerLevel.GetHashCode();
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
		if (CurExp != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CurExp);
		}
		if (CurLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurLevel);
		}
		if (ExpPerLevel != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ExpPerLevel);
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
		if (CurExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurExp);
		}
		if (CurLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLevel);
		}
		if (ExpPerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpPerLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FREvolveData other)
	{
		if (other != null)
		{
			if (other.CurExp != 0)
			{
				CurExp = other.CurExp;
			}
			if (other.CurLevel != 0)
			{
				CurLevel = other.CurLevel;
			}
			if (other.ExpPerLevel != 0)
			{
				ExpPerLevel = other.ExpPerLevel;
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
				CurExp = input.ReadInt32();
				break;
			case 16u:
				CurLevel = input.ReadInt32();
				break;
			case 24u:
				ExpPerLevel = input.ReadInt32();
				break;
			}
		}
	}
}
