using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleBoardSettleNotify)]
public sealed class PhantomBattleBoardSettleNotify : IMessage<PhantomBattleBoardSettleNotify>, IMessage, IEquatable<PhantomBattleBoardSettleNotify>, IDeepCloneable<PhantomBattleBoardSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsWinFieldNumber = 7;

	private bool isWin_;

	public const int RewardFieldNumber = 13;

	private PhantomBattleSettleReward reward_;

	public const int ActIdFieldNumber = 14;

	private int actId_;

	public const int SettleTypeFieldNumber = 4;

	private PhantomBattleBoardSettleType settleType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsWin
	{
		get
		{
			return isWin_;
		}
		set
		{
			isWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSettleReward Reward
	{
		get
		{
			return reward_;
		}
		set
		{
			reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActId
	{
		get
		{
			return actId_;
		}
		set
		{
			actId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBoardSettleType SettleType
	{
		get
		{
			return settleType_;
		}
		set
		{
			settleType_ = value;
		}
	}

	public static PhantomBattleBoardSettleNotify Create()
	{
		return new PhantomBattleBoardSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBoardSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBoardSettleNotify(PhantomBattleBoardSettleNotify other)
		: this()
	{
		isWin_ = other.isWin_;
		reward_ = ((other.reward_ != null) ? other.reward_.Clone() : null);
		actId_ = other.actId_;
		settleType_ = other.settleType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBoardSettleNotify Clone()
	{
		return new PhantomBattleBoardSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleBoardSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleBoardSettleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsWin != other.IsWin)
		{
			return false;
		}
		if (!object.Equals(Reward, other.Reward))
		{
			return false;
		}
		if (ActId != other.ActId)
		{
			return false;
		}
		if (SettleType != other.SettleType)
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
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		if (reward_ != null)
		{
			num ^= Reward.GetHashCode();
		}
		if (ActId != 0)
		{
			num ^= ActId.GetHashCode();
		}
		if (SettleType != PhantomBattleBoardSettleType.CommonSettle)
		{
			num ^= SettleType.GetHashCode();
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
		if (SettleType != PhantomBattleBoardSettleType.CommonSettle)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)SettleType);
		}
		if (IsWin)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsWin);
		}
		if (reward_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)Reward);
		}
		if (ActId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ActId);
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
		if (IsWin)
		{
			num += 2;
		}
		if (reward_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Reward);
		}
		if (ActId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActId);
		}
		if (SettleType != PhantomBattleBoardSettleType.CommonSettle)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SettleType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleBoardSettleNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IsWin)
		{
			IsWin = other.IsWin;
		}
		if (other.reward_ != null)
		{
			if (reward_ == null)
			{
				Reward = new PhantomBattleSettleReward();
			}
			Reward.MergeFrom(other.Reward);
		}
		if (other.ActId != 0)
		{
			ActId = other.ActId;
		}
		if (other.SettleType != PhantomBattleBoardSettleType.CommonSettle)
		{
			SettleType = other.SettleType;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				SettleType = (PhantomBattleBoardSettleType)input.ReadEnum();
				break;
			case 56u:
				IsWin = input.ReadBool();
				break;
			case 106u:
				if (reward_ == null)
				{
					Reward = new PhantomBattleSettleReward();
				}
				input.ReadMessage((IMessage)(object)Reward);
				break;
			case 112u:
				ActId = input.ReadInt32();
				break;
			}
		}
	}
}
