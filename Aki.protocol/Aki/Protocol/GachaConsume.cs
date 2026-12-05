using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GachaConsume : IMessage<GachaConsume>, IMessage, IEquatable<GachaConsume>, IDeepCloneable<GachaConsume>, IBufferMessage
{
	private static readonly MessageParser<GachaConsume> _parser = new MessageParser<GachaConsume>((Func<GachaConsume>)(() => new GachaConsume()));

	private UnknownFieldSet _unknownFields;

	public const int TimesFieldNumber = 1;

	private int times_;

	public const int ConsumeFieldNumber = 2;

	private int consume_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GachaConsume> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Times
	{
		get
		{
			return times_;
		}
		set
		{
			times_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Consume
	{
		get
		{
			return consume_;
		}
		set
		{
			consume_ = value;
		}
	}

	public static GachaConsume Create()
	{
		return new GachaConsume();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaConsume()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaConsume(GachaConsume other)
		: this()
	{
		times_ = other.times_;
		consume_ = other.consume_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaConsume Clone()
	{
		return new GachaConsume(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaConsume);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaConsume other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Times != other.Times)
		{
			return false;
		}
		if (Consume != other.Consume)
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
		if (Times != 0)
		{
			num ^= Times.GetHashCode();
		}
		if (Consume != 0)
		{
			num ^= Consume.GetHashCode();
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
		if (Times != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Times);
		}
		if (Consume != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Consume);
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
		if (Times != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Times);
		}
		if (Consume != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Consume);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaConsume other)
	{
		if (other != null)
		{
			if (other.Times != 0)
			{
				Times = other.Times;
			}
			if (other.Consume != 0)
			{
				Consume = other.Consume;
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
				Times = input.ReadInt32();
				break;
			case 16u:
				Consume = input.ReadInt32();
				break;
			}
		}
	}
}
