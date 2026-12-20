using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BirthDayInfoNotify)]
public sealed class BirthDayInfoNotify : IMessage<BirthDayInfoNotify>, IMessage, IEquatable<BirthDayInfoNotify>, IDeepCloneable<BirthDayInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BirthDayResetFieldNumber = 14;

	private bool birthDayReset_;

	public const int RecentRewardTimeFieldNumber = 8;

	private int recentRewardTime_;

	public const int RolesFieldNumber = 6;

	private static readonly FieldCodec<BirthRoleSelect> _repeated_roles_codec = FieldCodec.ForMessage<BirthRoleSelect>(50u, BirthRoleSelect.Parser);

	private readonly RepeatedField<BirthRoleSelect> roles_ = new RepeatedField<BirthRoleSelect>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BirthDayReset
	{
		get
		{
			return birthDayReset_;
		}
		set
		{
			birthDayReset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecentRewardTime
	{
		get
		{
			return recentRewardTime_;
		}
		set
		{
			recentRewardTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BirthRoleSelect> Roles => roles_;

	public static BirthDayInfoNotify Create()
	{
		return new BirthDayInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BirthDayInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BirthDayInfoNotify(BirthDayInfoNotify other)
		: this()
	{
		birthDayReset_ = other.birthDayReset_;
		recentRewardTime_ = other.recentRewardTime_;
		roles_ = other.roles_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BirthDayInfoNotify Clone()
	{
		return new BirthDayInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BirthDayInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BirthDayInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BirthDayReset != other.BirthDayReset)
		{
			return false;
		}
		if (RecentRewardTime != other.RecentRewardTime)
		{
			return false;
		}
		if (!roles_.Equals(other.roles_))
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
		if (BirthDayReset)
		{
			num ^= BirthDayReset.GetHashCode();
		}
		if (RecentRewardTime != 0)
		{
			num ^= RecentRewardTime.GetHashCode();
		}
		num ^= ((object)roles_).GetHashCode();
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
		if (RecentRewardTime != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(RecentRewardTime);
		}
		if (BirthDayReset)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(BirthDayReset);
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
		if (BirthDayReset)
		{
			num += 2;
		}
		if (RecentRewardTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecentRewardTime);
		}
		num += roles_.CalculateSize(_repeated_roles_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BirthDayInfoNotify other)
	{
		if (other != null)
		{
			if (other.BirthDayReset)
			{
				BirthDayReset = other.BirthDayReset;
			}
			if (other.RecentRewardTime != 0)
			{
				RecentRewardTime = other.RecentRewardTime;
			}
			roles_.Add((IEnumerable<BirthRoleSelect>)other.roles_);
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
			case 50u:
				roles_.AddEntriesFrom(ref input, _repeated_roles_codec);
				break;
			case 64u:
				RecentRewardTime = input.ReadInt32();
				break;
			case 112u:
				BirthDayReset = input.ReadBool();
				break;
			}
		}
	}
}
