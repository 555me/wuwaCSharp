using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ExploreSkillRouletteSetResponse)]
public sealed class ExploreSkillRouletteSetResponse : IMessage<ExploreSkillRouletteSetResponse>, IMessage, IEquatable<ExploreSkillRouletteSetResponse>, IDeepCloneable<ExploreSkillRouletteSetResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 14;

	private ErrorCode errCode_;

	public const int SkillRouletteFieldNumber = 11;

	private ExploreSkillRoulette skillRoulette_;

	public const int RouletteTypeFieldNumber = 1;

	private RouletteType rouletteType_;

	public const int SkillRoulettesFieldNumber = 12;

	private static readonly FieldCodec<ExploreSkillRoulette> _repeated_skillRoulettes_codec = FieldCodec.ForMessage<ExploreSkillRoulette>(98u, ExploreSkillRoulette.Parser);

	private readonly RepeatedField<ExploreSkillRoulette> skillRoulettes_ = new RepeatedField<ExploreSkillRoulette>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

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

	public static ExploreSkillRouletteSetResponse Create()
	{
		return new ExploreSkillRouletteSetResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRouletteSetResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRouletteSetResponse(ExploreSkillRouletteSetResponse other)
		: this()
	{
		errCode_ = other.errCode_;
		skillRoulette_ = ((other.skillRoulette_ != null) ? other.skillRoulette_.Clone() : null);
		rouletteType_ = other.rouletteType_;
		skillRoulettes_ = other.skillRoulettes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillRouletteSetResponse Clone()
	{
		return new ExploreSkillRouletteSetResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExploreSkillRouletteSetResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExploreSkillRouletteSetResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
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
		if (ErrCode != ErrorCode.Success)
		{
			num ^= ErrCode.GetHashCode();
		}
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
		if (RouletteType != RouletteType.Explore)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)RouletteType);
		}
		if (skillRoulette_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)SkillRoulette);
		}
		skillRoulettes_.WriteTo(ref output, _repeated_skillRoulettes_codec);
		if (ErrCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)ErrCode);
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
		if (ErrCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrCode);
		}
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
	public void MergeFrom(ExploreSkillRouletteSetResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrCode != ErrorCode.Success)
		{
			ErrCode = other.ErrCode;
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
			case 8u:
				RouletteType = (RouletteType)input.ReadEnum();
				break;
			case 90u:
				if (skillRoulette_ == null)
				{
					SkillRoulette = new ExploreSkillRoulette();
				}
				input.ReadMessage((IMessage)(object)SkillRoulette);
				break;
			case 98u:
				skillRoulettes_.AddEntriesFrom(ref input, _repeated_skillRoulettes_codec);
				break;
			case 112u:
				ErrCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
