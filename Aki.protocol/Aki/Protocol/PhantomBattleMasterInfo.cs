using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleMasterInfo : IMessage<PhantomBattleMasterInfo>, IMessage, IEquatable<PhantomBattleMasterInfo>, IDeepCloneable<PhantomBattleMasterInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleMasterLevelIdFieldNumber = 1;

	private int phantomBattleMasterLevelId_;

	public const int ExpFieldNumber = 2;

	private int exp_;

	public const int RewardedPhantomBattleMasterLevelIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_rewardedPhantomBattleMasterLevelIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> rewardedPhantomBattleMasterLevelIds_ = new RepeatedField<int>();

	public const int WeekRewardExpFieldNumber = 4;

	private int weekRewardExp_;

	public const int LastUseCardGroupIndexFieldNumber = 5;

	private int lastUseCardGroupIndex_;

	public const int LastUseCardRoleIdFieldNumber = 6;

	private int lastUseCardRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomBattleMasterLevelId
	{
		get
		{
			return phantomBattleMasterLevelId_;
		}
		set
		{
			phantomBattleMasterLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Exp
	{
		get
		{
			return exp_;
		}
		set
		{
			exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardedPhantomBattleMasterLevelIds => rewardedPhantomBattleMasterLevelIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeekRewardExp
	{
		get
		{
			return weekRewardExp_;
		}
		set
		{
			weekRewardExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastUseCardGroupIndex
	{
		get
		{
			return lastUseCardGroupIndex_;
		}
		set
		{
			lastUseCardGroupIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastUseCardRoleId
	{
		get
		{
			return lastUseCardRoleId_;
		}
		set
		{
			lastUseCardRoleId_ = value;
		}
	}

	public static PhantomBattleMasterInfo Create()
	{
		return new PhantomBattleMasterInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleMasterInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleMasterInfo(PhantomBattleMasterInfo other)
		: this()
	{
		phantomBattleMasterLevelId_ = other.phantomBattleMasterLevelId_;
		exp_ = other.exp_;
		rewardedPhantomBattleMasterLevelIds_ = other.rewardedPhantomBattleMasterLevelIds_.Clone();
		weekRewardExp_ = other.weekRewardExp_;
		lastUseCardGroupIndex_ = other.lastUseCardGroupIndex_;
		lastUseCardRoleId_ = other.lastUseCardRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleMasterInfo Clone()
	{
		return new PhantomBattleMasterInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleMasterInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleMasterInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PhantomBattleMasterLevelId != other.PhantomBattleMasterLevelId)
		{
			return false;
		}
		if (Exp != other.Exp)
		{
			return false;
		}
		if (!rewardedPhantomBattleMasterLevelIds_.Equals(other.rewardedPhantomBattleMasterLevelIds_))
		{
			return false;
		}
		if (WeekRewardExp != other.WeekRewardExp)
		{
			return false;
		}
		if (LastUseCardGroupIndex != other.LastUseCardGroupIndex)
		{
			return false;
		}
		if (LastUseCardRoleId != other.LastUseCardRoleId)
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
		if (PhantomBattleMasterLevelId != 0)
		{
			num ^= PhantomBattleMasterLevelId.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		num ^= ((object)rewardedPhantomBattleMasterLevelIds_).GetHashCode();
		if (WeekRewardExp != 0)
		{
			num ^= WeekRewardExp.GetHashCode();
		}
		if (LastUseCardGroupIndex != 0)
		{
			num ^= LastUseCardGroupIndex.GetHashCode();
		}
		if (LastUseCardRoleId != 0)
		{
			num ^= LastUseCardRoleId.GetHashCode();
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
		if (PhantomBattleMasterLevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PhantomBattleMasterLevelId);
		}
		if (Exp != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Exp);
		}
		rewardedPhantomBattleMasterLevelIds_.WriteTo(ref output, _repeated_rewardedPhantomBattleMasterLevelIds_codec);
		if (WeekRewardExp != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(WeekRewardExp);
		}
		if (LastUseCardGroupIndex != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(LastUseCardGroupIndex);
		}
		if (LastUseCardRoleId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(LastUseCardRoleId);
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
		if (PhantomBattleMasterLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomBattleMasterLevelId);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		num += rewardedPhantomBattleMasterLevelIds_.CalculateSize(_repeated_rewardedPhantomBattleMasterLevelIds_codec);
		if (WeekRewardExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekRewardExp);
		}
		if (LastUseCardGroupIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastUseCardGroupIndex);
		}
		if (LastUseCardRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastUseCardRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleMasterInfo other)
	{
		if (other != null)
		{
			if (other.PhantomBattleMasterLevelId != 0)
			{
				PhantomBattleMasterLevelId = other.PhantomBattleMasterLevelId;
			}
			if (other.Exp != 0)
			{
				Exp = other.Exp;
			}
			rewardedPhantomBattleMasterLevelIds_.Add((IEnumerable<int>)other.rewardedPhantomBattleMasterLevelIds_);
			if (other.WeekRewardExp != 0)
			{
				WeekRewardExp = other.WeekRewardExp;
			}
			if (other.LastUseCardGroupIndex != 0)
			{
				LastUseCardGroupIndex = other.LastUseCardGroupIndex;
			}
			if (other.LastUseCardRoleId != 0)
			{
				LastUseCardRoleId = other.LastUseCardRoleId;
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
				PhantomBattleMasterLevelId = input.ReadInt32();
				break;
			case 16u:
				Exp = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				rewardedPhantomBattleMasterLevelIds_.AddEntriesFrom(ref input, _repeated_rewardedPhantomBattleMasterLevelIds_codec);
				break;
			case 32u:
				WeekRewardExp = input.ReadInt32();
				break;
			case 40u:
				LastUseCardGroupIndex = input.ReadInt32();
				break;
			case 48u:
				LastUseCardRoleId = input.ReadInt32();
				break;
			}
		}
	}
}
