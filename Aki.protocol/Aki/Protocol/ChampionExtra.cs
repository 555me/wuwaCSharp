using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ChampionExtra : IMessage<ChampionExtra>, IMessage, IEquatable<ChampionExtra>, IDeepCloneable<ChampionExtra>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FirstCountFieldNumber = 1;

	private int firstCount_;

	public const int AbsoluteRuleFieldNumber = 2;

	private bool absoluteRule_;

	public const int DestroyerFieldNumber = 3;

	private bool destroyer_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FirstCount
	{
		get
		{
			return firstCount_;
		}
		set
		{
			firstCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AbsoluteRule
	{
		get
		{
			return absoluteRule_;
		}
		set
		{
			absoluteRule_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Destroyer
	{
		get
		{
			return destroyer_;
		}
		set
		{
			destroyer_ = value;
		}
	}

	public static ChampionExtra Create()
	{
		return new ChampionExtra();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChampionExtra()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChampionExtra(ChampionExtra other)
		: this()
	{
		firstCount_ = other.firstCount_;
		absoluteRule_ = other.absoluteRule_;
		destroyer_ = other.destroyer_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChampionExtra Clone()
	{
		return new ChampionExtra(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChampionExtra);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChampionExtra other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FirstCount != other.FirstCount)
		{
			return false;
		}
		if (AbsoluteRule != other.AbsoluteRule)
		{
			return false;
		}
		if (Destroyer != other.Destroyer)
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
		if (FirstCount != 0)
		{
			num ^= FirstCount.GetHashCode();
		}
		if (AbsoluteRule)
		{
			num ^= AbsoluteRule.GetHashCode();
		}
		if (Destroyer)
		{
			num ^= Destroyer.GetHashCode();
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
		if (FirstCount != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FirstCount);
		}
		if (AbsoluteRule)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(AbsoluteRule);
		}
		if (Destroyer)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Destroyer);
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
		if (FirstCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstCount);
		}
		if (AbsoluteRule)
		{
			num += 2;
		}
		if (Destroyer)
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
	public void MergeFrom(ChampionExtra other)
	{
		if (other != null)
		{
			if (other.FirstCount != 0)
			{
				FirstCount = other.FirstCount;
			}
			if (other.AbsoluteRule)
			{
				AbsoluteRule = other.AbsoluteRule;
			}
			if (other.Destroyer)
			{
				Destroyer = other.Destroyer;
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
				FirstCount = input.ReadInt32();
				break;
			case 16u:
				AbsoluteRule = input.ReadBool();
				break;
			case 24u:
				Destroyer = input.ReadBool();
				break;
			}
		}
	}
}
