using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ExploreSkillRoulette : IMessage<ExploreSkillRoulette>, IMessage, IEquatable<ExploreSkillRoulette>, IDeepCloneable<ExploreSkillRoulette>, IBufferMessage
{
	private static readonly MessageParser<ExploreSkillRoulette> _parser = new MessageParser<ExploreSkillRoulette>((Func<ExploreSkillRoulette>)(() => new ExploreSkillRoulette()));

	private UnknownFieldSet _unknownFields;

	public const int SkillIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_skillIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> skillIds_ = new RepeatedField<int>();

	public const int ExtraItemIdFieldNumber = 2;

	private int extraItemId_;

	public const int ExploreSkillFieldNumber = 3;

	private int exploreSkill_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ExploreSkillRoulette> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkillIds => skillIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExtraItemId
	{
		get
		{
			return extraItemId_;
		}
		set
		{
			extraItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExploreSkill
	{
		get
		{
			return exploreSkill_;
		}
		set
		{
			exploreSkill_ = value;
		}
	}

	public static ExploreSkillRoulette Create()
	{
		return new ExploreSkillRoulette();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRoulette()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRoulette(ExploreSkillRoulette other)
		: this()
	{
		skillIds_ = other.skillIds_.Clone();
		extraItemId_ = other.extraItemId_;
		exploreSkill_ = other.exploreSkill_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRoulette Clone()
	{
		return new ExploreSkillRoulette(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExploreSkillRoulette);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExploreSkillRoulette other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!skillIds_.Equals(other.skillIds_))
		{
			return false;
		}
		if (ExtraItemId != other.ExtraItemId)
		{
			return false;
		}
		if (ExploreSkill != other.ExploreSkill)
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
		num ^= ((object)skillIds_).GetHashCode();
		if (ExtraItemId != 0)
		{
			num ^= ExtraItemId.GetHashCode();
		}
		if (ExploreSkill != 0)
		{
			num ^= ExploreSkill.GetHashCode();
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
		skillIds_.WriteTo(ref output, _repeated_skillIds_codec);
		if (ExtraItemId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ExtraItemId);
		}
		if (ExploreSkill != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ExploreSkill);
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
		num += skillIds_.CalculateSize(_repeated_skillIds_codec);
		if (ExtraItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraItemId);
		}
		if (ExploreSkill != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExploreSkill);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExploreSkillRoulette other)
	{
		if (other != null)
		{
			skillIds_.Add((IEnumerable<int>)other.skillIds_);
			if (other.ExtraItemId != 0)
			{
				ExtraItemId = other.ExtraItemId;
			}
			if (other.ExploreSkill != 0)
			{
				ExploreSkill = other.ExploreSkill;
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
			case 10u:
				skillIds_.AddEntriesFrom(ref input, _repeated_skillIds_codec);
				break;
			case 16u:
				ExtraItemId = input.ReadInt32();
				break;
			case 24u:
				ExploreSkill = input.ReadInt32();
				break;
			}
		}
	}
}
