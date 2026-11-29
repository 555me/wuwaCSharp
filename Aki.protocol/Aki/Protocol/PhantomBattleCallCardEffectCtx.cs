using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleCallCardEffectCtx : IMessage<PhantomBattleCallCardEffectCtx>, IMessage, IEquatable<PhantomBattleCallCardEffectCtx>, IDeepCloneable<PhantomBattleCallCardEffectCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleFighterInfoFieldNumber = 1;

	private static readonly FieldCodec<PhantomBattleFighterInfo> _repeated_phantomBattleFighterInfo_codec = FieldCodec.ForMessage<PhantomBattleFighterInfo>(10u, Aki.Protocol.PhantomBattleFighterInfo.Parser);

	private readonly RepeatedField<PhantomBattleFighterInfo> phantomBattleFighterInfo_ = new RepeatedField<PhantomBattleFighterInfo>();

	public const int FromTypeFieldNumber = 2;

	private PhantomBattleSelectedCardFromType fromType_;

	public const int HeapNumFieldNumber = 3;

	private int heapNum_;

	public const int HeadNumFieldNumber = 4;

	private int headNum_;

	public const int CampFieldNumber = 5;

	private PhantomBattleEffectCardCamp camp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleFighterInfo> PhantomBattleFighterInfo => phantomBattleFighterInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSelectedCardFromType FromType
	{
		get
		{
			return fromType_;
		}
		set
		{
			fromType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HeapNum
	{
		get
		{
			return heapNum_;
		}
		set
		{
			heapNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HeadNum
	{
		get
		{
			return headNum_;
		}
		set
		{
			headNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleEffectCardCamp Camp
	{
		get
		{
			return camp_;
		}
		set
		{
			camp_ = value;
		}
	}

	public static PhantomBattleCallCardEffectCtx Create()
	{
		return new PhantomBattleCallCardEffectCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCallCardEffectCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCallCardEffectCtx(PhantomBattleCallCardEffectCtx other)
		: this()
	{
		phantomBattleFighterInfo_ = other.phantomBattleFighterInfo_.Clone();
		fromType_ = other.fromType_;
		heapNum_ = other.heapNum_;
		headNum_ = other.headNum_;
		camp_ = other.camp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCallCardEffectCtx Clone()
	{
		return new PhantomBattleCallCardEffectCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCallCardEffectCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCallCardEffectCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomBattleFighterInfo_.Equals(other.phantomBattleFighterInfo_))
		{
			return false;
		}
		if (FromType != other.FromType)
		{
			return false;
		}
		if (HeapNum != other.HeapNum)
		{
			return false;
		}
		if (HeadNum != other.HeadNum)
		{
			return false;
		}
		if (Camp != other.Camp)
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
		num ^= ((object)phantomBattleFighterInfo_).GetHashCode();
		if (FromType != PhantomBattleSelectedCardFromType.HandCard)
		{
			num ^= FromType.GetHashCode();
		}
		if (HeapNum != 0)
		{
			num ^= HeapNum.GetHashCode();
		}
		if (HeadNum != 0)
		{
			num ^= HeadNum.GetHashCode();
		}
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			num ^= Camp.GetHashCode();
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
		phantomBattleFighterInfo_.WriteTo(ref output, _repeated_phantomBattleFighterInfo_codec);
		if (FromType != PhantomBattleSelectedCardFromType.HandCard)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)FromType);
		}
		if (HeapNum != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(HeapNum);
		}
		if (HeadNum != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(HeadNum);
		}
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)Camp);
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
		num += phantomBattleFighterInfo_.CalculateSize(_repeated_phantomBattleFighterInfo_codec);
		if (FromType != PhantomBattleSelectedCardFromType.HandCard)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FromType);
		}
		if (HeapNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeapNum);
		}
		if (HeadNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadNum);
		}
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Camp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCallCardEffectCtx other)
	{
		if (other != null)
		{
			phantomBattleFighterInfo_.Add((IEnumerable<PhantomBattleFighterInfo>)other.phantomBattleFighterInfo_);
			if (other.FromType != PhantomBattleSelectedCardFromType.HandCard)
			{
				FromType = other.FromType;
			}
			if (other.HeapNum != 0)
			{
				HeapNum = other.HeapNum;
			}
			if (other.HeadNum != 0)
			{
				HeadNum = other.HeadNum;
			}
			if (other.Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
			{
				Camp = other.Camp;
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
			case 10u:
				phantomBattleFighterInfo_.AddEntriesFrom(ref input, _repeated_phantomBattleFighterInfo_codec);
				break;
			case 16u:
				FromType = (PhantomBattleSelectedCardFromType)input.ReadEnum();
				break;
			case 24u:
				HeapNum = input.ReadInt32();
				break;
			case 32u:
				HeadNum = input.ReadInt32();
				break;
			case 40u:
				Camp = (PhantomBattleEffectCardCamp)input.ReadEnum();
				break;
			}
		}
	}
}
