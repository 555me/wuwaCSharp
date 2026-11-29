using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BossPilingSettleNotify)]
public sealed class BossPilingSettleNotify : IMessage<BossPilingSettleNotify>, IMessage, IEquatable<BossPilingSettleNotify>, IDeepCloneable<BossPilingSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeLevelIdFieldNumber = 12;

	private int challengeLevelId_;

	public const int BossHpNumFieldNumber = 13;

	private int bossHpNum_;

	public const int IsSucFieldNumber = 11;

	private bool isSuc_;

	public const int IsUpdateBossHpNumFieldNumber = 10;

	private bool isUpdateBossHpNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeLevelId
	{
		get
		{
			return challengeLevelId_;
		}
		set
		{
			challengeLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BossHpNum
	{
		get
		{
			return bossHpNum_;
		}
		set
		{
			bossHpNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSuc
	{
		get
		{
			return isSuc_;
		}
		set
		{
			isSuc_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUpdateBossHpNum
	{
		get
		{
			return isUpdateBossHpNum_;
		}
		set
		{
			isUpdateBossHpNum_ = value;
		}
	}

	public static BossPilingSettleNotify Create()
	{
		return new BossPilingSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingSettleNotify(BossPilingSettleNotify other)
		: this()
	{
		challengeLevelId_ = other.challengeLevelId_;
		bossHpNum_ = other.bossHpNum_;
		isSuc_ = other.isSuc_;
		isUpdateBossHpNum_ = other.isUpdateBossHpNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingSettleNotify Clone()
	{
		return new BossPilingSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossPilingSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossPilingSettleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeLevelId != other.ChallengeLevelId)
		{
			return false;
		}
		if (BossHpNum != other.BossHpNum)
		{
			return false;
		}
		if (IsSuc != other.IsSuc)
		{
			return false;
		}
		if (IsUpdateBossHpNum != other.IsUpdateBossHpNum)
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
		if (ChallengeLevelId != 0)
		{
			num ^= ChallengeLevelId.GetHashCode();
		}
		if (BossHpNum != 0)
		{
			num ^= BossHpNum.GetHashCode();
		}
		if (IsSuc)
		{
			num ^= IsSuc.GetHashCode();
		}
		if (IsUpdateBossHpNum)
		{
			num ^= IsUpdateBossHpNum.GetHashCode();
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
		if (IsUpdateBossHpNum)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsUpdateBossHpNum);
		}
		if (IsSuc)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsSuc);
		}
		if (ChallengeLevelId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ChallengeLevelId);
		}
		if (BossHpNum != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(BossHpNum);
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
		if (ChallengeLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeLevelId);
		}
		if (BossHpNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossHpNum);
		}
		if (IsSuc)
		{
			num += 2;
		}
		if (IsUpdateBossHpNum)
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
	public void MergeFrom(BossPilingSettleNotify other)
	{
		if (other != null)
		{
			if (other.ChallengeLevelId != 0)
			{
				ChallengeLevelId = other.ChallengeLevelId;
			}
			if (other.BossHpNum != 0)
			{
				BossHpNum = other.BossHpNum;
			}
			if (other.IsSuc)
			{
				IsSuc = other.IsSuc;
			}
			if (other.IsUpdateBossHpNum)
			{
				IsUpdateBossHpNum = other.IsUpdateBossHpNum;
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
			case 80u:
				IsUpdateBossHpNum = input.ReadBool();
				break;
			case 88u:
				IsSuc = input.ReadBool();
				break;
			case 96u:
				ChallengeLevelId = input.ReadInt32();
				break;
			case 104u:
				BossHpNum = input.ReadInt32();
				break;
			}
		}
	}
}
