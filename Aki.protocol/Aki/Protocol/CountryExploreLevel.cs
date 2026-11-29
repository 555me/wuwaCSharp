using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CountryExploreLevel : IMessage<CountryExploreLevel>, IMessage, IEquatable<CountryExploreLevel>, IDeepCloneable<CountryExploreLevel>, IBufferMessage
{
	private static readonly MessageParser<CountryExploreLevel> _parser = new MessageParser<CountryExploreLevel>((Func<CountryExploreLevel>)(() => new CountryExploreLevel()));

	private UnknownFieldSet _unknownFields;

	public const int CountryIdFieldNumber = 1;

	private int countryId_;

	public const int ExploreLevelFieldNumber = 2;

	private int exploreLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CountryExploreLevel> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CountryId
	{
		get
		{
			return countryId_;
		}
		set
		{
			countryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExploreLevel
	{
		get
		{
			return exploreLevel_;
		}
		set
		{
			exploreLevel_ = value;
		}
	}

	public static CountryExploreLevel Create()
	{
		return new CountryExploreLevel();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CountryExploreLevel()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CountryExploreLevel(CountryExploreLevel other)
		: this()
	{
		countryId_ = other.countryId_;
		exploreLevel_ = other.exploreLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CountryExploreLevel Clone()
	{
		return new CountryExploreLevel(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CountryExploreLevel);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CountryExploreLevel other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CountryId != other.CountryId)
		{
			return false;
		}
		if (ExploreLevel != other.ExploreLevel)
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
		if (CountryId != 0)
		{
			num ^= CountryId.GetHashCode();
		}
		if (ExploreLevel != 0)
		{
			num ^= ExploreLevel.GetHashCode();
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
		if (CountryId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CountryId);
		}
		if (ExploreLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ExploreLevel);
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
		if (CountryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CountryId);
		}
		if (ExploreLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExploreLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CountryExploreLevel other)
	{
		if (other != null)
		{
			if (other.CountryId != 0)
			{
				CountryId = other.CountryId;
			}
			if (other.ExploreLevel != 0)
			{
				ExploreLevel = other.ExploreLevel;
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
				CountryId = input.ReadInt32();
				break;
			case 16u:
				ExploreLevel = input.ReadInt32();
				break;
			}
		}
	}
}
