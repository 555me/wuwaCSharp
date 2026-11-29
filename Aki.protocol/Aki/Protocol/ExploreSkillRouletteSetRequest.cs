using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ExploreSkillRouletteSetRequest)]
public sealed class ExploreSkillRouletteSetRequest : IMessage<ExploreSkillRouletteSetRequest>, IMessage, IEquatable<ExploreSkillRouletteSetRequest>, IDeepCloneable<ExploreSkillRouletteSetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillRouletteFieldNumber = 12;

	private ExploreSkillRoulette skillRoulette_;

	public const int RouletteTypeFieldNumber = 3;

	private RouletteType rouletteType_;

	public const int SkillRoulettesFieldNumber = 2;

	private static readonly FieldCodec<ExploreSkillRoulette> _repeated_skillRoulettes_codec = FieldCodec.ForMessage<ExploreSkillRoulette>(18u, ExploreSkillRoulette.Parser);

	private readonly RepeatedField<ExploreSkillRoulette> skillRoulettes_ = new RepeatedField<ExploreSkillRoulette>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRoulette SkillRoulette
	{
		get
		{
			return skillRoulette_;
		}
		set
		{
			skillRoulette_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RouletteType RouletteType
	{
		get
		{
			return rouletteType_;
		}
		set
		{
			rouletteType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ExploreSkillRoulette> SkillRoulettes => skillRoulettes_;

	public static ExploreSkillRouletteSetRequest Create()
	{
		return new ExploreSkillRouletteSetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRouletteSetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRouletteSetRequest(ExploreSkillRouletteSetRequest other)
		: this()
	{
		skillRoulette_ = ((other.skillRoulette_ != null) ? other.skillRoulette_.Clone() : null);
		rouletteType_ = other.rouletteType_;
		skillRoulettes_ = other.skillRoulettes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRouletteSetRequest Clone()
	{
		return new ExploreSkillRouletteSetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExploreSkillRouletteSetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExploreSkillRouletteSetRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(SkillRoulette, other.SkillRoulette))
		{
			return false;
		}
		if (RouletteType != other.RouletteType)
		{
			return false;
		}
		if (!skillRoulettes_.Equals(other.skillRoulettes_))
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
		if (skillRoulette_ != null)
		{
			num ^= SkillRoulette.GetHashCode();
		}
		if (RouletteType != RouletteType.Explore)
		{
			num ^= RouletteType.GetHashCode();
		}
		num ^= ((object)skillRoulettes_).GetHashCode();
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
		skillRoulettes_.WriteTo(ref output, _repeated_skillRoulettes_codec);
		if (RouletteType != RouletteType.Explore)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)RouletteType);
		}
		if (skillRoulette_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)SkillRoulette);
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
		if (skillRoulette_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillRoulette);
		}
		if (RouletteType != RouletteType.Explore)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RouletteType);
		}
		num += skillRoulettes_.CalculateSize(_repeated_skillRoulettes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExploreSkillRouletteSetRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.skillRoulette_ != null)
		{
			if (skillRoulette_ == null)
			{
				SkillRoulette = new ExploreSkillRoulette();
			}
			SkillRoulette.MergeFrom(other.SkillRoulette);
		}
		if (other.RouletteType != RouletteType.Explore)
		{
			RouletteType = other.RouletteType;
		}
		skillRoulettes_.Add((IEnumerable<ExploreSkillRoulette>)other.skillRoulettes_);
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
			case 18u:
				skillRoulettes_.AddEntriesFrom(ref input, _repeated_skillRoulettes_codec);
				break;
			case 24u:
				RouletteType = (RouletteType)input.ReadEnum();
				break;
			case 98u:
				if (skillRoulette_ == null)
				{
					SkillRoulette = new ExploreSkillRoulette();
				}
				input.ReadMessage((IMessage)(object)SkillRoulette);
				break;
			}
		}
	}
}
