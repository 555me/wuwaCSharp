using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseShopBdGroupPbInfo : IMessage<TrapDefenseShopBdGroupPbInfo>, IMessage, IEquatable<TrapDefenseShopBdGroupPbInfo>, IDeepCloneable<TrapDefenseShopBdGroupPbInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BdGrougConfigIdFieldNumber = 1;

	private int bdGrougConfigId_;

	public const int IsSoldFieldNumber = 2;

	private bool isSold_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BdGrougConfigId
	{
		get
		{
			return bdGrougConfigId_;
		}
		set
		{
			bdGrougConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSold
	{
		get
		{
			return isSold_;
		}
		set
		{
			isSold_ = value;
		}
	}

	public static TrapDefenseShopBdGroupPbInfo Create()
	{
		return new TrapDefenseShopBdGroupPbInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopBdGroupPbInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopBdGroupPbInfo(TrapDefenseShopBdGroupPbInfo other)
		: this()
	{
		bdGrougConfigId_ = other.bdGrougConfigId_;
		isSold_ = other.isSold_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopBdGroupPbInfo Clone()
	{
		return new TrapDefenseShopBdGroupPbInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseShopBdGroupPbInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseShopBdGroupPbInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BdGrougConfigId != other.BdGrougConfigId)
		{
			return false;
		}
		if (IsSold != other.IsSold)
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
		if (BdGrougConfigId != 0)
		{
			num ^= BdGrougConfigId.GetHashCode();
		}
		if (IsSold)
		{
			num ^= IsSold.GetHashCode();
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
		if (BdGrougConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BdGrougConfigId);
		}
		if (IsSold)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsSold);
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
		if (BdGrougConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BdGrougConfigId);
		}
		if (IsSold)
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
	public void MergeFrom(TrapDefenseShopBdGroupPbInfo other)
	{
		if (other != null)
		{
			if (other.BdGrougConfigId != 0)
			{
				BdGrougConfigId = other.BdGrougConfigId;
			}
			if (other.IsSold)
			{
				IsSold = other.IsSold;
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
				BdGrougConfigId = input.ReadInt32();
				break;
			case 16u:
				IsSold = input.ReadBool();
				break;
			}
		}
	}
}
