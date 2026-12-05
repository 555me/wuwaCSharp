using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TeamRecommendInfo : IMessage<TeamRecommendInfo>, IMessage, IEquatable<TeamRecommendInfo>, IDeepCloneable<TeamRecommendInfo>, IBufferMessage
{
	private static readonly MessageParser<TeamRecommendInfo> _parser = new MessageParser<TeamRecommendInfo>((Func<TeamRecommendInfo>)(() => new TeamRecommendInfo()));

	private UnknownFieldSet _unknownFields;

	public const int SkillBranchIdFieldNumber = 1;

	private int skillBranchId_;

	public const int TeammatesFieldNumber = 2;

	private static readonly FieldCodec<TeamRecommendTeammate> _repeated_teammates_codec = FieldCodec.ForMessage<TeamRecommendTeammate>(18u, TeamRecommendTeammate.Parser);

	private readonly RepeatedField<TeamRecommendTeammate> teammates_ = new RepeatedField<TeamRecommendTeammate>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TeamRecommendInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillBranchId
	{
		get
		{
			return skillBranchId_;
		}
		set
		{
			skillBranchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TeamRecommendTeammate> Teammates => teammates_;

	public static TeamRecommendInfo Create()
	{
		return new TeamRecommendInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamRecommendInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamRecommendInfo(TeamRecommendInfo other)
		: this()
	{
		skillBranchId_ = other.skillBranchId_;
		teammates_ = other.teammates_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamRecommendInfo Clone()
	{
		return new TeamRecommendInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeamRecommendInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeamRecommendInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SkillBranchId != other.SkillBranchId)
		{
			return false;
		}
		if (!teammates_.Equals(other.teammates_))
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
		if (SkillBranchId != 0)
		{
			num ^= SkillBranchId.GetHashCode();
		}
		num ^= ((object)teammates_).GetHashCode();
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
		if (SkillBranchId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SkillBranchId);
		}
		teammates_.WriteTo(ref output, _repeated_teammates_codec);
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
		if (SkillBranchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillBranchId);
		}
		num += teammates_.CalculateSize(_repeated_teammates_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeamRecommendInfo other)
	{
		if (other != null)
		{
			if (other.SkillBranchId != 0)
			{
				SkillBranchId = other.SkillBranchId;
			}
			teammates_.Add((IEnumerable<TeamRecommendTeammate>)other.teammates_);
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
				SkillBranchId = input.ReadInt32();
				break;
			case 18u:
				teammates_.AddEntriesFrom(ref input, _repeated_teammates_codec);
				break;
			}
		}
	}
}
