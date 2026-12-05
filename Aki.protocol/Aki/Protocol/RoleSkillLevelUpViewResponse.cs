using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleSkillLevelUpViewResponse)]
public sealed class RoleSkillLevelUpViewResponse : IMessage<RoleSkillLevelUpViewResponse>, IMessage, IEquatable<RoleSkillLevelUpViewResponse>, IDeepCloneable<RoleSkillLevelUpViewResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 2;

	private ErrorCode code_;

	public const int SkillEffectListFieldNumber = 12;

	private static readonly FieldCodec<SkillEffect> _repeated_skillEffectList_codec = FieldCodec.ForMessage<SkillEffect>(98u, SkillEffect.Parser);

	private readonly RepeatedField<SkillEffect> skillEffectList_ = new RepeatedField<SkillEffect>();

	public const int CostListFieldNumber = 6;

	private static readonly FieldCodec<ArrayIntInt> _repeated_costList_codec = FieldCodec.ForMessage<ArrayIntInt>(50u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> costList_ = new RepeatedField<ArrayIntInt>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SkillEffect> SkillEffectList => skillEffectList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> CostList => costList_;

	public static RoleSkillLevelUpViewResponse Create()
	{
		return new RoleSkillLevelUpViewResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillLevelUpViewResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillLevelUpViewResponse(RoleSkillLevelUpViewResponse other)
		: this()
	{
		code_ = other.code_;
		skillEffectList_ = other.skillEffectList_.Clone();
		costList_ = other.costList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillLevelUpViewResponse Clone()
	{
		return new RoleSkillLevelUpViewResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleSkillLevelUpViewResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleSkillLevelUpViewResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (!skillEffectList_.Equals(other.skillEffectList_))
		{
			return false;
		}
		if (!costList_.Equals(other.costList_))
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		num ^= ((object)skillEffectList_).GetHashCode();
		num ^= ((object)costList_).GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Code);
		}
		costList_.WriteTo(ref output, _repeated_costList_codec);
		skillEffectList_.WriteTo(ref output, _repeated_skillEffectList_codec);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		num += skillEffectList_.CalculateSize(_repeated_skillEffectList_codec);
		num += costList_.CalculateSize(_repeated_costList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleSkillLevelUpViewResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			skillEffectList_.Add((IEnumerable<SkillEffect>)other.skillEffectList_);
			costList_.Add((IEnumerable<ArrayIntInt>)other.costList_);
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
			case 16u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 50u:
				costList_.AddEntriesFrom(ref input, _repeated_costList_codec);
				break;
			case 98u:
				skillEffectList_.AddEntriesFrom(ref input, _repeated_skillEffectList_codec);
				break;
			}
		}
	}
}
