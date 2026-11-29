using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SkillInfoPb : IMessage<SkillInfoPb>, IMessage, IEquatable<SkillInfoPb>, IDeepCloneable<SkillInfoPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillCdInfoListFieldNumber = 1;

	private static readonly FieldCodec<SkillCdInfo> _repeated_skillCdInfoList_codec = FieldCodec.ForMessage<SkillCdInfo>(10u, SkillCdInfo.Parser);

	private readonly RepeatedField<SkillCdInfo> skillCdInfoList_ = new RepeatedField<SkillCdInfo>();

	public const int SkillCdGroupInfoListFieldNumber = 2;

	private static readonly FieldCodec<SkillCdGroupInfo> _repeated_skillCdGroupInfoList_codec = FieldCodec.ForMessage<SkillCdGroupInfo>(18u, SkillCdGroupInfo.Parser);

	private readonly RepeatedField<SkillCdGroupInfo> skillCdGroupInfoList_ = new RepeatedField<SkillCdGroupInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SkillCdInfo> SkillCdInfoList => skillCdInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SkillCdGroupInfo> SkillCdGroupInfoList => skillCdGroupInfoList_;

	public static SkillInfoPb Create()
	{
		return new SkillInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillInfoPb(SkillInfoPb other)
		: this()
	{
		skillCdInfoList_ = other.skillCdInfoList_.Clone();
		skillCdGroupInfoList_ = other.skillCdGroupInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillInfoPb Clone()
	{
		return new SkillInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SkillInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SkillInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!skillCdInfoList_.Equals(other.skillCdInfoList_))
		{
			return false;
		}
		if (!skillCdGroupInfoList_.Equals(other.skillCdGroupInfoList_))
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
		num ^= ((object)skillCdInfoList_).GetHashCode();
		num ^= ((object)skillCdGroupInfoList_).GetHashCode();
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
		skillCdInfoList_.WriteTo(ref output, _repeated_skillCdInfoList_codec);
		skillCdGroupInfoList_.WriteTo(ref output, _repeated_skillCdGroupInfoList_codec);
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
		num += skillCdInfoList_.CalculateSize(_repeated_skillCdInfoList_codec);
		num += skillCdGroupInfoList_.CalculateSize(_repeated_skillCdGroupInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SkillInfoPb other)
	{
		if (other != null)
		{
			skillCdInfoList_.Add((IEnumerable<SkillCdInfo>)other.skillCdInfoList_);
			skillCdGroupInfoList_.Add((IEnumerable<SkillCdGroupInfo>)other.skillCdGroupInfoList_);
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
				skillCdInfoList_.AddEntriesFrom(ref input, _repeated_skillCdInfoList_codec);
				break;
			case 18u:
				skillCdGroupInfoList_.AddEntriesFrom(ref input, _repeated_skillCdGroupInfoList_codec);
				break;
			}
		}
	}
}
