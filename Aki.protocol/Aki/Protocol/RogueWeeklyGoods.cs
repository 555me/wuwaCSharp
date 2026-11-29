using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueWeeklyGoods : IMessage<RogueWeeklyGoods>, IMessage, IEquatable<RogueWeeklyGoods>, IDeepCloneable<RogueWeeklyGoods>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsNewFieldNumber = 1;

	private bool isNew_;

	public const int IsSellFieldNumber = 2;

	private bool isSell_;

	public const int SourcePriceFieldNumber = 3;

	private int sourcePrice_;

	public const int CurPriceFieldNumber = 4;

	private int curPrice_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSell
	{
		get
		{
			return isSell_;
		}
		set
		{
			isSell_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SourcePrice
	{
		get
		{
			return sourcePrice_;
		}
		set
		{
			sourcePrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurPrice
	{
		get
		{
			return curPrice_;
		}
		set
		{
			curPrice_ = value;
		}
	}

	public static RogueWeeklyGoods Create()
	{
		return new RogueWeeklyGoods();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyGoods()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyGoods(RogueWeeklyGoods other)
		: this()
	{
		isNew_ = other.isNew_;
		isSell_ = other.isSell_;
		sourcePrice_ = other.sourcePrice_;
		curPrice_ = other.curPrice_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyGoods Clone()
	{
		return new RogueWeeklyGoods(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyGoods);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyGoods other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsNew != other.IsNew)
		{
			return false;
		}
		if (IsSell != other.IsSell)
		{
			return false;
		}
		if (SourcePrice != other.SourcePrice)
		{
			return false;
		}
		if (CurPrice != other.CurPrice)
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
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
		}
		if (IsSell)
		{
			num ^= IsSell.GetHashCode();
		}
		if (SourcePrice != 0)
		{
			num ^= SourcePrice.GetHashCode();
		}
		if (CurPrice != 0)
		{
			num ^= CurPrice.GetHashCode();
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
		if (IsNew)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsNew);
		}
		if (IsSell)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsSell);
		}
		if (SourcePrice != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SourcePrice);
		}
		if (CurPrice != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CurPrice);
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
		if (IsNew)
		{
			num += 2;
		}
		if (IsSell)
		{
			num += 2;
		}
		if (SourcePrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourcePrice);
		}
		if (CurPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurPrice);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyGoods other)
	{
		if (other != null)
		{
			if (other.IsNew)
			{
				IsNew = other.IsNew;
			}
			if (other.IsSell)
			{
				IsSell = other.IsSell;
			}
			if (other.SourcePrice != 0)
			{
				SourcePrice = other.SourcePrice;
			}
			if (other.CurPrice != 0)
			{
				CurPrice = other.CurPrice;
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
				IsNew = input.ReadBool();
				break;
			case 16u:
				IsSell = input.ReadBool();
				break;
			case 24u:
				SourcePrice = input.ReadInt32();
				break;
			case 32u:
				CurPrice = input.ReadInt32();
				break;
			}
		}
	}
}
