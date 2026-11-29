using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewTowerRecommendTeam : IMessage<NewTowerRecommendTeam>, IMessage, IEquatable<NewTowerRecommendTeam>, IDeepCloneable<NewTowerRecommendTeam>, IBufferMessage
{
	private static readonly MessageParser<NewTowerRecommendTeam> _parser = new MessageParser<NewTowerRecommendTeam>((Func<NewTowerRecommendTeam>)(() => new NewTowerRecommendTeam()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	public const int SkillBranchIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_skillBranchIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> skillBranchIds_ = new RepeatedField<int>();

	public const int BuffIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_buffIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> buffIds_ = new RepeatedField<int>();

	public const int UsageRateFieldNumber = 4;

	private int usageRate_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NewTowerRecommendTeam> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleIds => roleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkillBranchIds => skillBranchIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BuffIds => buffIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UsageRate
	{
		get
		{
			return usageRate_;
		}
		set
		{
			usageRate_ = value;
		}
	}

	public static NewTowerRecommendTeam Create()
	{
		return new NewTowerRecommendTeam();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerRecommendTeam()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerRecommendTeam(NewTowerRecommendTeam other)
		: this()
	{
		roleIds_ = other.roleIds_.Clone();
		skillBranchIds_ = other.skillBranchIds_.Clone();
		buffIds_ = other.buffIds_.Clone();
		usageRate_ = other.usageRate_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerRecommendTeam Clone()
	{
		return new NewTowerRecommendTeam(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerRecommendTeam);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerRecommendTeam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleIds_.Equals(other.roleIds_))
		{
			return false;
		}
		if (!skillBranchIds_.Equals(other.skillBranchIds_))
		{
			return false;
		}
		if (!buffIds_.Equals(other.buffIds_))
		{
			return false;
		}
		if (UsageRate != other.UsageRate)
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
		num ^= ((object)roleIds_).GetHashCode();
		num ^= ((object)skillBranchIds_).GetHashCode();
		num ^= ((object)buffIds_).GetHashCode();
		if (UsageRate != 0)
		{
			num ^= UsageRate.GetHashCode();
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
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
		skillBranchIds_.WriteTo(ref output, _repeated_skillBranchIds_codec);
		buffIds_.WriteTo(ref output, _repeated_buffIds_codec);
		if (UsageRate != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(UsageRate);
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
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		num += skillBranchIds_.CalculateSize(_repeated_skillBranchIds_codec);
		num += buffIds_.CalculateSize(_repeated_buffIds_codec);
		if (UsageRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsageRate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerRecommendTeam other)
	{
		if (other != null)
		{
			roleIds_.Add((IEnumerable<int>)other.roleIds_);
			skillBranchIds_.Add((IEnumerable<int>)other.skillBranchIds_);
			buffIds_.Add((IEnumerable<int>)other.buffIds_);
			if (other.UsageRate != 0)
			{
				UsageRate = other.UsageRate;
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
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			case 16u:
			case 18u:
				skillBranchIds_.AddEntriesFrom(ref input, _repeated_skillBranchIds_codec);
				break;
			case 24u:
			case 26u:
				buffIds_.AddEntriesFrom(ref input, _repeated_buffIds_codec);
				break;
			case 32u:
				UsageRate = input.ReadInt32();
				break;
			}
		}
	}
}
