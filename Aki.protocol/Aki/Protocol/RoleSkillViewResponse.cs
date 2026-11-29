using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleSkillViewResponse)]
public sealed class RoleSkillViewResponse : IMessage<RoleSkillViewResponse>, IMessage, IEquatable<RoleSkillViewResponse>, IDeepCloneable<RoleSkillViewResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 4;

	private ErrorCode code_;

	public const int SkillEffectListFieldNumber = 6;

	private static readonly FieldCodec<SkillEffect> _repeated_skillEffectList_codec = FieldCodec.ForMessage<SkillEffect>(50u, SkillEffect.Parser);

	private readonly RepeatedField<SkillEffect> skillEffectList_ = new RepeatedField<SkillEffect>();

	public const int PreSkillEffectListFieldNumber = 12;

	private static readonly FieldCodec<SkillEffect> _repeated_preSkillEffectList_codec = FieldCodec.ForMessage<SkillEffect>(98u, SkillEffect.Parser);

	private readonly RepeatedField<SkillEffect> preSkillEffectList_ = new RepeatedField<SkillEffect>();

	public const int IsConditionFinishFieldNumber = 13;

	private bool isConditionFinish_;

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
	public RepeatedField<SkillEffect> PreSkillEffectList => preSkillEffectList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsConditionFinish
	{
		get
		{
			return isConditionFinish_;
		}
		set
		{
			isConditionFinish_ = value;
		}
	}

	public static RoleSkillViewResponse Create()
	{
		return new RoleSkillViewResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillViewResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillViewResponse(RoleSkillViewResponse other)
		: this()
	{
		code_ = other.code_;
		skillEffectList_ = other.skillEffectList_.Clone();
		preSkillEffectList_ = other.preSkillEffectList_.Clone();
		isConditionFinish_ = other.isConditionFinish_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillViewResponse Clone()
	{
		return new RoleSkillViewResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleSkillViewResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleSkillViewResponse other)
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
		if (!preSkillEffectList_.Equals(other.preSkillEffectList_))
		{
			return false;
		}
		if (IsConditionFinish != other.IsConditionFinish)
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
		num ^= ((object)preSkillEffectList_).GetHashCode();
		if (IsConditionFinish)
		{
			num ^= IsConditionFinish.GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Code);
		}
		skillEffectList_.WriteTo(ref output, _repeated_skillEffectList_codec);
		preSkillEffectList_.WriteTo(ref output, _repeated_preSkillEffectList_codec);
		if (IsConditionFinish)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(IsConditionFinish);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		num += skillEffectList_.CalculateSize(_repeated_skillEffectList_codec);
		num += preSkillEffectList_.CalculateSize(_repeated_preSkillEffectList_codec);
		if (IsConditionFinish)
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
	public void MergeFrom(RoleSkillViewResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			skillEffectList_.Add((IEnumerable<SkillEffect>)other.skillEffectList_);
			preSkillEffectList_.Add((IEnumerable<SkillEffect>)other.preSkillEffectList_);
			if (other.IsConditionFinish)
			{
				IsConditionFinish = other.IsConditionFinish;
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
			case 32u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 50u:
				skillEffectList_.AddEntriesFrom(ref input, _repeated_skillEffectList_codec);
				break;
			case 98u:
				preSkillEffectList_.AddEntriesFrom(ref input, _repeated_preSkillEffectList_codec);
				break;
			case 104u:
				IsConditionFinish = input.ReadBool();
				break;
			}
		}
	}
}
