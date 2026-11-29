using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RangeComponentPb : IMessage<RangeComponentPb>, IMessage, IEquatable<RangeComponentPb>, IDeepCloneable<RangeComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InRangePlayersFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_inRangePlayers_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> inRangePlayers_ = new RepeatedField<int>();

	public const int InRangeEntitiesFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_inRangeEntities_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> inRangeEntities_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> InRangePlayers => inRangePlayers_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> InRangeEntities => inRangeEntities_;

	public static RangeComponentPb Create()
	{
		return new RangeComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RangeComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RangeComponentPb(RangeComponentPb other)
		: this()
	{
		inRangePlayers_ = other.inRangePlayers_.Clone();
		inRangeEntities_ = other.inRangeEntities_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RangeComponentPb Clone()
	{
		return new RangeComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RangeComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RangeComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!inRangePlayers_.Equals(other.inRangePlayers_))
		{
			return false;
		}
		if (!inRangeEntities_.Equals(other.inRangeEntities_))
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
		num ^= ((object)inRangePlayers_).GetHashCode();
		num ^= ((object)inRangeEntities_).GetHashCode();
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
		inRangePlayers_.WriteTo(ref output, _repeated_inRangePlayers_codec);
		inRangeEntities_.WriteTo(ref output, _repeated_inRangeEntities_codec);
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
		num += inRangePlayers_.CalculateSize(_repeated_inRangePlayers_codec);
		num += inRangeEntities_.CalculateSize(_repeated_inRangeEntities_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RangeComponentPb other)
	{
		if (other != null)
		{
			inRangePlayers_.Add((IEnumerable<int>)other.inRangePlayers_);
			inRangeEntities_.Add((IEnumerable<long>)other.inRangeEntities_);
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
			case 10u:
				inRangePlayers_.AddEntriesFrom(ref input, _repeated_inRangePlayers_codec);
				break;
			case 16u:
			case 18u:
				inRangeEntities_.AddEntriesFrom(ref input, _repeated_inRangeEntities_codec);
				break;
			}
		}
	}
}
