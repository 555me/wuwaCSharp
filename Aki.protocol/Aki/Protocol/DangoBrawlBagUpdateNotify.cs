using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoBrawlBagUpdateNotify)]
public sealed class DangoBrawlBagUpdateNotify : IMessage<DangoBrawlBagUpdateNotify>, IMessage, IEquatable<DangoBrawlBagUpdateNotify>, IDeepCloneable<DangoBrawlBagUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BagFieldNumber = 6;

	private DangoBrawlBagInfo bag_;

	public const int ShopFieldNumber = 5;

	private DangoBrawlShopInfo shop_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagInfo Bag
	{
		get
		{
			return bag_;
		}
		set
		{
			bag_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopInfo Shop
	{
		get
		{
			return shop_;
		}
		set
		{
			shop_ = value;
		}
	}

	public static DangoBrawlBagUpdateNotify Create()
	{
		return new DangoBrawlBagUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagUpdateNotify(DangoBrawlBagUpdateNotify other)
		: this()
	{
		bag_ = ((other.bag_ != null) ? other.bag_.Clone() : null);
		shop_ = ((other.shop_ != null) ? other.shop_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagUpdateNotify Clone()
	{
		return new DangoBrawlBagUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlBagUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlBagUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Bag, other.Bag))
		{
			return false;
		}
		if (!object.Equals(Shop, other.Shop))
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
		if (bag_ != null)
		{
			num ^= Bag.GetHashCode();
		}
		if (shop_ != null)
		{
			num ^= Shop.GetHashCode();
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
		if (shop_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Shop);
		}
		if (bag_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Bag);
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
		if (bag_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Bag);
		}
		if (shop_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Shop);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlBagUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.bag_ != null)
		{
			if (bag_ == null)
			{
				Bag = new DangoBrawlBagInfo();
			}
			Bag.MergeFrom(other.Bag);
		}
		if (other.shop_ != null)
		{
			if (shop_ == null)
			{
				Shop = new DangoBrawlShopInfo();
			}
			Shop.MergeFrom(other.Shop);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 42u:
				if (shop_ == null)
				{
					Shop = new DangoBrawlShopInfo();
				}
				input.ReadMessage((IMessage)(object)Shop);
				break;
			case 50u:
				if (bag_ == null)
				{
					Bag = new DangoBrawlBagInfo();
				}
				input.ReadMessage((IMessage)(object)Bag);
				break;
			}
		}
	}
}
