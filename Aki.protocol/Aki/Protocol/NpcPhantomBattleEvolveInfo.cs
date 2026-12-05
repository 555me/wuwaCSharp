using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPhantomBattleEvolveInfo : IMessage<NpcPhantomBattleEvolveInfo>, IMessage, IEquatable<NpcPhantomBattleEvolveInfo>, IDeepCloneable<NpcPhantomBattleEvolveInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleFighterInfoFieldNumber = 1;

	private PhantomBattleFighterInfo phantomBattleFighterInfo_;

	public const int CanEvolveNumFieldNumber = 2;

	private int canEvolveNum_;

	public const int HandCardNumFieldNumber = 3;

	private int handCardNum_;

	public const int CardLibraryNumFieldNumber = 4;

	private int cardLibraryNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFighterInfo PhantomBattleFighterInfo
	{
		get
		{
			return phantomBattleFighterInfo_;
		}
		set
		{
			phantomBattleFighterInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CanEvolveNum
	{
		get
		{
			return canEvolveNum_;
		}
		set
		{
			canEvolveNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandCardNum
	{
		get
		{
			return handCardNum_;
		}
		set
		{
			handCardNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardLibraryNum
	{
		get
		{
			return cardLibraryNum_;
		}
		set
		{
			cardLibraryNum_ = value;
		}
	}

	public static NpcPhantomBattleEvolveInfo Create()
	{
		return new NpcPhantomBattleEvolveInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleEvolveInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleEvolveInfo(NpcPhantomBattleEvolveInfo other)
		: this()
	{
		phantomBattleFighterInfo_ = ((other.phantomBattleFighterInfo_ != null) ? other.phantomBattleFighterInfo_.Clone() : null);
		canEvolveNum_ = other.canEvolveNum_;
		handCardNum_ = other.handCardNum_;
		cardLibraryNum_ = other.cardLibraryNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleEvolveInfo Clone()
	{
		return new NpcPhantomBattleEvolveInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPhantomBattleEvolveInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPhantomBattleEvolveInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PhantomBattleFighterInfo, other.PhantomBattleFighterInfo))
		{
			return false;
		}
		if (CanEvolveNum != other.CanEvolveNum)
		{
			return false;
		}
		if (HandCardNum != other.HandCardNum)
		{
			return false;
		}
		if (CardLibraryNum != other.CardLibraryNum)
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
		if (phantomBattleFighterInfo_ != null)
		{
			num ^= PhantomBattleFighterInfo.GetHashCode();
		}
		if (CanEvolveNum != 0)
		{
			num ^= CanEvolveNum.GetHashCode();
		}
		if (HandCardNum != 0)
		{
			num ^= HandCardNum.GetHashCode();
		}
		if (CardLibraryNum != 0)
		{
			num ^= CardLibraryNum.GetHashCode();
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
		if (phantomBattleFighterInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)PhantomBattleFighterInfo);
		}
		if (CanEvolveNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CanEvolveNum);
		}
		if (HandCardNum != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(HandCardNum);
		}
		if (CardLibraryNum != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CardLibraryNum);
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
		if (phantomBattleFighterInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleFighterInfo);
		}
		if (CanEvolveNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanEvolveNum);
		}
		if (HandCardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandCardNum);
		}
		if (CardLibraryNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardLibraryNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcPhantomBattleEvolveInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.phantomBattleFighterInfo_ != null)
		{
			if (phantomBattleFighterInfo_ == null)
			{
				PhantomBattleFighterInfo = new PhantomBattleFighterInfo();
			}
			PhantomBattleFighterInfo.MergeFrom(other.PhantomBattleFighterInfo);
		}
		if (other.CanEvolveNum != 0)
		{
			CanEvolveNum = other.CanEvolveNum;
		}
		if (other.HandCardNum != 0)
		{
			HandCardNum = other.HandCardNum;
		}
		if (other.CardLibraryNum != 0)
		{
			CardLibraryNum = other.CardLibraryNum;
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
			case 10u:
				if (phantomBattleFighterInfo_ == null)
				{
					PhantomBattleFighterInfo = new PhantomBattleFighterInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomBattleFighterInfo);
				break;
			case 16u:
				CanEvolveNum = input.ReadInt32();
				break;
			case 24u:
				HandCardNum = input.ReadInt32();
				break;
			case 32u:
				CardLibraryNum = input.ReadInt32();
				break;
			}
		}
	}
}
