using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerRecommendFormation : IMessage<TowerRecommendFormation>, IMessage, IEquatable<TowerRecommendFormation>, IDeepCloneable<TowerRecommendFormation>, IBufferMessage
{
	private static readonly MessageParser<TowerRecommendFormation> _parser = new MessageParser<TowerRecommendFormation>((Func<TowerRecommendFormation>)(() => new TowerRecommendFormation()));

	private UnknownFieldSet _unknownFields;

	public const int FormationFieldNumber = 1;

	private static readonly FieldCodec<TowerRecommendRole> _repeated_formation_codec = FieldCodec.ForMessage<TowerRecommendRole>(10u, TowerRecommendRole.Parser);

	private readonly RepeatedField<TowerRecommendRole> formation_ = new RepeatedField<TowerRecommendRole>();

	public const int UsageFieldNumber = 2;

	private int usage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TowerRecommendFormation> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerRecommendRole> Formation => formation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Usage
	{
		get
		{
			return usage_;
		}
		set
		{
			usage_ = value;
		}
	}

	public static TowerRecommendFormation Create()
	{
		return new TowerRecommendFormation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerRecommendFormation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerRecommendFormation(TowerRecommendFormation other)
		: this()
	{
		formation_ = other.formation_.Clone();
		usage_ = other.usage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerRecommendFormation Clone()
	{
		return new TowerRecommendFormation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerRecommendFormation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerRecommendFormation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!formation_.Equals(other.formation_))
		{
			return false;
		}
		if (Usage != other.Usage)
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
		num ^= ((object)formation_).GetHashCode();
		if (Usage != 0)
		{
			num ^= Usage.GetHashCode();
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
		formation_.WriteTo(ref output, _repeated_formation_codec);
		if (Usage != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Usage);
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
		num += formation_.CalculateSize(_repeated_formation_codec);
		if (Usage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Usage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerRecommendFormation other)
	{
		if (other != null)
		{
			formation_.Add((IEnumerable<TowerRecommendRole>)other.formation_);
			if (other.Usage != 0)
			{
				Usage = other.Usage;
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
			case 10u:
				formation_.AddEntriesFrom(ref input, _repeated_formation_codec);
				break;
			case 16u:
				Usage = input.ReadInt32();
				break;
			}
		}
	}
}
