using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ExploreSkillRouletteUpdateNotify)]
public sealed class ExploreSkillRouletteUpdateNotify : IMessage<ExploreSkillRouletteUpdateNotify>, IMessage, IEquatable<ExploreSkillRouletteUpdateNotify>, IDeepCloneable<ExploreSkillRouletteUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RouletteInfoFieldNumber = 4;

	private static readonly FieldCodec<ExploreSkillRoulette> _repeated_rouletteInfo_codec = FieldCodec.ForMessage<ExploreSkillRoulette>(34u, ExploreSkillRoulette.Parser);

	private readonly RepeatedField<ExploreSkillRoulette> rouletteInfo_ = new RepeatedField<ExploreSkillRoulette>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ExploreSkillRoulette> RouletteInfo => rouletteInfo_;

	public static ExploreSkillRouletteUpdateNotify Create()
	{
		return new ExploreSkillRouletteUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRouletteUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRouletteUpdateNotify(ExploreSkillRouletteUpdateNotify other)
		: this()
	{
		rouletteInfo_ = other.rouletteInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRouletteUpdateNotify Clone()
	{
		return new ExploreSkillRouletteUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExploreSkillRouletteUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExploreSkillRouletteUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rouletteInfo_.Equals(other.rouletteInfo_))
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
		num ^= ((object)rouletteInfo_).GetHashCode();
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
		rouletteInfo_.WriteTo(ref output, _repeated_rouletteInfo_codec);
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
		num += rouletteInfo_.CalculateSize(_repeated_rouletteInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExploreSkillRouletteUpdateNotify other)
	{
		if (other != null)
		{
			rouletteInfo_.Add((IEnumerable<ExploreSkillRoulette>)other.rouletteInfo_);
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
			if (num != 34)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				rouletteInfo_.AddEntriesFrom(ref input, _repeated_rouletteInfo_codec);
			}
		}
	}
}
