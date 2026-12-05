using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleSettleReward : IMessage<PhantomBattleSettleReward>, IMessage, IEquatable<PhantomBattleSettleReward>, IDeepCloneable<PhantomBattleSettleReward>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BeforeLvFieldNumber = 1;

	private int beforeLv_;

	public const int AfterLvFieldNumber = 2;

	private int afterLv_;

	public const int AddExpFieldNumber = 3;

	private int addExp_;

	public const int TotalExpFieldNumber = 4;

	private int totalExp_;

	public const int RewardFieldNumber = 5;

	private static readonly FieldCodec<PhantomBattleReward> _repeated_reward_codec = FieldCodec.ForMessage<PhantomBattleReward>(42u, PhantomBattleReward.Parser);

	private readonly RepeatedField<PhantomBattleReward> reward_ = new RepeatedField<PhantomBattleReward>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BeforeLv
	{
		get
		{
			return beforeLv_;
		}
		set
		{
			beforeLv_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AfterLv
	{
		get
		{
			return afterLv_;
		}
		set
		{
			afterLv_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AddExp
	{
		get
		{
			return addExp_;
		}
		set
		{
			addExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalExp
	{
		get
		{
			return totalExp_;
		}
		set
		{
			totalExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleReward> Reward => reward_;

	public static PhantomBattleSettleReward Create()
	{
		return new PhantomBattleSettleReward();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSettleReward()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSettleReward(PhantomBattleSettleReward other)
		: this()
	{
		beforeLv_ = other.beforeLv_;
		afterLv_ = other.afterLv_;
		addExp_ = other.addExp_;
		totalExp_ = other.totalExp_;
		reward_ = other.reward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSettleReward Clone()
	{
		return new PhantomBattleSettleReward(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleSettleReward);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleSettleReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BeforeLv != other.BeforeLv)
		{
			return false;
		}
		if (AfterLv != other.AfterLv)
		{
			return false;
		}
		if (AddExp != other.AddExp)
		{
			return false;
		}
		if (TotalExp != other.TotalExp)
		{
			return false;
		}
		if (!reward_.Equals(other.reward_))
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
		if (BeforeLv != 0)
		{
			num ^= BeforeLv.GetHashCode();
		}
		if (AfterLv != 0)
		{
			num ^= AfterLv.GetHashCode();
		}
		if (AddExp != 0)
		{
			num ^= AddExp.GetHashCode();
		}
		if (TotalExp != 0)
		{
			num ^= TotalExp.GetHashCode();
		}
		num ^= ((object)reward_).GetHashCode();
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
		if (BeforeLv != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BeforeLv);
		}
		if (AfterLv != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(AfterLv);
		}
		if (AddExp != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(AddExp);
		}
		if (TotalExp != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TotalExp);
		}
		reward_.WriteTo(ref output, _repeated_reward_codec);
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
		if (BeforeLv != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeforeLv);
		}
		if (AfterLv != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfterLv);
		}
		if (AddExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddExp);
		}
		if (TotalExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalExp);
		}
		num += reward_.CalculateSize(_repeated_reward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleSettleReward other)
	{
		if (other != null)
		{
			if (other.BeforeLv != 0)
			{
				BeforeLv = other.BeforeLv;
			}
			if (other.AfterLv != 0)
			{
				AfterLv = other.AfterLv;
			}
			if (other.AddExp != 0)
			{
				AddExp = other.AddExp;
			}
			if (other.TotalExp != 0)
			{
				TotalExp = other.TotalExp;
			}
			reward_.Add((IEnumerable<PhantomBattleReward>)other.reward_);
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
				BeforeLv = input.ReadInt32();
				break;
			case 16u:
				AfterLv = input.ReadInt32();
				break;
			case 24u:
				AddExp = input.ReadInt32();
				break;
			case 32u:
				TotalExp = input.ReadInt32();
				break;
			case 42u:
				reward_.AddEntriesFrom(ref input, _repeated_reward_codec);
				break;
			}
		}
	}
}
