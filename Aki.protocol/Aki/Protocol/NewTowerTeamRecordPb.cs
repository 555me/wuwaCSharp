using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewTowerTeamRecordPb : IMessage<NewTowerTeamRecordPb>, IMessage, IEquatable<NewTowerTeamRecordPb>, IDeepCloneable<NewTowerTeamRecordPb>, IBufferMessage
{
	private static readonly MessageParser<NewTowerTeamRecordPb> _parser = new MessageParser<NewTowerTeamRecordPb>((Func<NewTowerTeamRecordPb>)(() => new NewTowerTeamRecordPb()));

	private UnknownFieldSet _unknownFields;

	public const int RolesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_roles_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> roles_ = new RepeatedField<int>();

	public const int BuffsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_buffs_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> buffs_ = new RepeatedField<int>();

	public const int ScoreFieldNumber = 3;

	private int score_;

	public const int BurnRolesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_burnRoles_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> burnRoles_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NewTowerTeamRecordPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Roles => roles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Buffs => buffs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BurnRoles => burnRoles_;

	public static NewTowerTeamRecordPb Create()
	{
		return new NewTowerTeamRecordPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerTeamRecordPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerTeamRecordPb(NewTowerTeamRecordPb other)
		: this()
	{
		roles_ = other.roles_.Clone();
		buffs_ = other.buffs_.Clone();
		score_ = other.score_;
		burnRoles_ = other.burnRoles_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerTeamRecordPb Clone()
	{
		return new NewTowerTeamRecordPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerTeamRecordPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerTeamRecordPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roles_.Equals(other.roles_))
		{
			return false;
		}
		if (!buffs_.Equals(other.buffs_))
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (!burnRoles_.Equals(other.burnRoles_))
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
		num ^= ((object)roles_).GetHashCode();
		num ^= ((object)buffs_).GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		num ^= ((object)burnRoles_).GetHashCode();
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
		roles_.WriteTo(ref output, _repeated_roles_codec);
		buffs_.WriteTo(ref output, _repeated_buffs_codec);
		if (Score != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Score);
		}
		burnRoles_.WriteTo(ref output, _repeated_burnRoles_codec);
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
		num += roles_.CalculateSize(_repeated_roles_codec);
		num += buffs_.CalculateSize(_repeated_buffs_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		num += burnRoles_.CalculateSize(_repeated_burnRoles_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerTeamRecordPb other)
	{
		if (other != null)
		{
			roles_.Add((IEnumerable<int>)other.roles_);
			buffs_.Add((IEnumerable<int>)other.buffs_);
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			burnRoles_.Add((IEnumerable<int>)other.burnRoles_);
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
				roles_.AddEntriesFrom(ref input, _repeated_roles_codec);
				break;
			case 16u:
			case 18u:
				buffs_.AddEntriesFrom(ref input, _repeated_buffs_codec);
				break;
			case 24u:
				Score = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				burnRoles_.AddEntriesFrom(ref input, _repeated_burnRoles_codec);
				break;
			}
		}
	}
}
