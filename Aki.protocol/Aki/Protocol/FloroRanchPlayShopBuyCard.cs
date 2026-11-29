using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchPlayShopBuyCard : IMessage<FloroRanchPlayShopBuyCard>, IMessage, IEquatable<FloroRanchPlayShopBuyCard>, IDeepCloneable<FloroRanchPlayShopBuyCard>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NewPhantomFieldNumber = 1;

	private FloroRanchPlayUnit newPhantom_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayUnit NewPhantom
	{
		get
		{
			return newPhantom_;
		}
		set
		{
			newPhantom_ = value;
		}
	}

	public static FloroRanchPlayShopBuyCard Create()
	{
		return new FloroRanchPlayShopBuyCard();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyCard()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyCard(FloroRanchPlayShopBuyCard other)
		: this()
	{
		newPhantom_ = ((other.newPhantom_ != null) ? other.newPhantom_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyCard Clone()
	{
		return new FloroRanchPlayShopBuyCard(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayShopBuyCard);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayShopBuyCard other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(NewPhantom, other.NewPhantom))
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
		if (newPhantom_ != null)
		{
			num ^= NewPhantom.GetHashCode();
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
		if (newPhantom_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)NewPhantom);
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
		if (newPhantom_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewPhantom);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayShopBuyCard other)
	{
		if (other == null)
		{
			return;
		}
		if (other.newPhantom_ != null)
		{
			if (newPhantom_ == null)
			{
				NewPhantom = new FloroRanchPlayUnit();
			}
			NewPhantom.MergeFrom(other.NewPhantom);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (newPhantom_ == null)
			{
				NewPhantom = new FloroRanchPlayUnit();
			}
			input.ReadMessage((IMessage)(object)NewPhantom);
		}
	}
}
