using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SkillComponentPb : IMessage<SkillComponentPb>, IMessage, IEquatable<SkillComponentPb>, IDeepCloneable<SkillComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillInfoListFieldNumber = 1;

	private static readonly FieldCodec<SkillExecuteInfoPb> _repeated_skillInfoList_codec = FieldCodec.ForMessage<SkillExecuteInfoPb>(10u, SkillExecuteInfoPb.Parser);

	private readonly RepeatedField<SkillExecuteInfoPb> skillInfoList_ = new RepeatedField<SkillExecuteInfoPb>();

	public const int GaPassiveSkillsFieldNumber = 2;

	private static readonly FieldCodec<GaPassiveSkill> _repeated_gaPassiveSkills_codec = FieldCodec.ForMessage<GaPassiveSkill>(18u, GaPassiveSkill.Parser);

	private readonly RepeatedField<GaPassiveSkill> gaPassiveSkills_ = new RepeatedField<GaPassiveSkill>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SkillExecuteInfoPb> SkillInfoList => skillInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GaPassiveSkill> GaPassiveSkills => gaPassiveSkills_;

	public static SkillComponentPb Create()
	{
		return new SkillComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillComponentPb(SkillComponentPb other)
		: this()
	{
		skillInfoList_ = other.skillInfoList_.Clone();
		gaPassiveSkills_ = other.gaPassiveSkills_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillComponentPb Clone()
	{
		return new SkillComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SkillComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SkillComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!skillInfoList_.Equals(other.skillInfoList_))
		{
			return false;
		}
		if (!gaPassiveSkills_.Equals(other.gaPassiveSkills_))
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
		num ^= ((object)skillInfoList_).GetHashCode();
		num ^= ((object)gaPassiveSkills_).GetHashCode();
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
		skillInfoList_.WriteTo(ref output, _repeated_skillInfoList_codec);
		gaPassiveSkills_.WriteTo(ref output, _repeated_gaPassiveSkills_codec);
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
		num += skillInfoList_.CalculateSize(_repeated_skillInfoList_codec);
		num += gaPassiveSkills_.CalculateSize(_repeated_gaPassiveSkills_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SkillComponentPb other)
	{
		if (other != null)
		{
			skillInfoList_.Add((IEnumerable<SkillExecuteInfoPb>)other.skillInfoList_);
			gaPassiveSkills_.Add((IEnumerable<GaPassiveSkill>)other.gaPassiveSkills_);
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
				skillInfoList_.AddEntriesFrom(ref input, _repeated_skillInfoList_codec);
				break;
			case 18u:
				gaPassiveSkills_.AddEntriesFrom(ref input, _repeated_gaPassiveSkills_codec);
				break;
			}
		}
	}
}
