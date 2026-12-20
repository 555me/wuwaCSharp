using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaDiyEquippedChangeNotify)]
public sealed class MechaDiyEquippedChangeNotify : IMessage<MechaDiyEquippedChangeNotify>, IMessage, IEquatable<MechaDiyEquippedChangeNotify>, IDeepCloneable<MechaDiyEquippedChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModelEquippedFieldNumber = 11;

	private int modelEquipped_;

	public const int SuitFieldNumber = 5;

	private MechaSuitPb suit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ModelEquipped
	{
		get
		{
			return modelEquipped_;
		}
		set
		{
			modelEquipped_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSuitPb Suit
	{
		get
		{
			return suit_;
		}
		set
		{
			suit_ = value;
		}
	}

	public static MechaDiyEquippedChangeNotify Create()
	{
		return new MechaDiyEquippedChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDiyEquippedChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDiyEquippedChangeNotify(MechaDiyEquippedChangeNotify other)
		: this()
	{
		modelEquipped_ = other.modelEquipped_;
		suit_ = ((other.suit_ != null) ? other.suit_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDiyEquippedChangeNotify Clone()
	{
		return new MechaDiyEquippedChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaDiyEquippedChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaDiyEquippedChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModelEquipped != other.ModelEquipped)
		{
			return false;
		}
		if (!object.Equals(Suit, other.Suit))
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
		if (ModelEquipped != 0)
		{
			num ^= ModelEquipped.GetHashCode();
		}
		if (suit_ != null)
		{
			num ^= Suit.GetHashCode();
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
		if (suit_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Suit);
		}
		if (ModelEquipped != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ModelEquipped);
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
		if (ModelEquipped != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelEquipped);
		}
		if (suit_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Suit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaDiyEquippedChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ModelEquipped != 0)
		{
			ModelEquipped = other.ModelEquipped;
		}
		if (other.suit_ != null)
		{
			if (suit_ == null)
			{
				Suit = new MechaSuitPb();
			}
			Suit.MergeFrom(other.Suit);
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
				if (suit_ == null)
				{
					Suit = new MechaSuitPb();
				}
				input.ReadMessage((IMessage)(object)Suit);
				break;
			case 88u:
				ModelEquipped = input.ReadInt32();
				break;
			}
		}
	}
}
