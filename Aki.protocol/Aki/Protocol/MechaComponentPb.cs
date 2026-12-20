using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MechaComponentPb : IMessage<MechaComponentPb>, IMessage, IEquatable<MechaComponentPb>, IDeepCloneable<MechaComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DriverFieldNumber = 1;

	private int driver_;

	public const int SuitFieldNumber = 2;

	private MechaSuitPb suit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Driver
	{
		get
		{
			return driver_;
		}
		set
		{
			driver_ = value;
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

	public static MechaComponentPb Create()
	{
		return new MechaComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaComponentPb(MechaComponentPb other)
		: this()
	{
		driver_ = other.driver_;
		suit_ = ((other.suit_ != null) ? other.suit_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaComponentPb Clone()
	{
		return new MechaComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Driver != other.Driver)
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
		if (Driver != 0)
		{
			num ^= Driver.GetHashCode();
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
		if (Driver != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Driver);
		}
		if (suit_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Suit);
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
		if (Driver != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Driver);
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
	public void MergeFrom(MechaComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Driver != 0)
		{
			Driver = other.Driver;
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
			case 8u:
				Driver = input.ReadInt32();
				break;
			case 18u:
				if (suit_ == null)
				{
					Suit = new MechaSuitPb();
				}
				input.ReadMessage((IMessage)(object)Suit);
				break;
			}
		}
	}
}
