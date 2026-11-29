using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleReconstruct : IMessage<PhantomBattleReconstruct>, IMessage, IEquatable<PhantomBattleReconstruct>, IDeepCloneable<PhantomBattleReconstruct>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CampFieldNumber = 1;

	private PhantomBattleEffectCardCamp camp_;

	public const int CardUidFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_cardUid_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> cardUid_ = new RepeatedField<int>();

	public const int HeapNumFieldNumber = 3;

	private int heapNum_;

	public const int TypeFieldNumber = 4;

	private ReconstructFromType type_;

	public const int HandNumFieldNumber = 5;

	private int handNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CardUid => cardUid_;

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
	public ReconstructFromType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandNum
	{
		get
		{
			return handNum_;
		}
		set
		{
			handNum_ = value;
		}
	}

	public static PhantomBattleReconstruct Create()
	{
		return new PhantomBattleReconstruct();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstruct()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstruct(PhantomBattleReconstruct other)
		: this()
	{
		camp_ = other.camp_;
		cardUid_ = other.cardUid_.Clone();
		heapNum_ = other.heapNum_;
		type_ = other.type_;
		handNum_ = other.handNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstruct Clone()
	{
		return new PhantomBattleReconstruct(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleReconstruct);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleReconstruct other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Camp != other.Camp)
		{
			return false;
		}
		if (!cardUid_.Equals(other.cardUid_))
		{
			return false;
		}
		if (HeapNum != other.HeapNum)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (HandNum != other.HandNum)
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
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			num ^= Camp.GetHashCode();
		}
		num ^= ((object)cardUid_).GetHashCode();
		if (HeapNum != 0)
		{
			num ^= HeapNum.GetHashCode();
		}
		if (Type != ReconstructFromType.FromTypeHandCard)
		{
			num ^= Type.GetHashCode();
		}
		if (HandNum != 0)
		{
			num ^= HandNum.GetHashCode();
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
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Camp);
		}
		cardUid_.WriteTo(ref output, _repeated_cardUid_codec);
		if (HeapNum != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(HeapNum);
		}
		if (Type != ReconstructFromType.FromTypeHandCard)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Type);
		}
		if (HandNum != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(HandNum);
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
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Camp);
		}
		num += cardUid_.CalculateSize(_repeated_cardUid_codec);
		if (HeapNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeapNum);
		}
		if (Type != ReconstructFromType.FromTypeHandCard)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (HandNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleReconstruct other)
	{
		if (other != null)
		{
			if (other.Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
			{
				Camp = other.Camp;
			}
			cardUid_.Add((IEnumerable<int>)other.cardUid_);
			if (other.HeapNum != 0)
			{
				HeapNum = other.HeapNum;
			}
			if (other.Type != ReconstructFromType.FromTypeHandCard)
			{
				Type = other.Type;
			}
			if (other.HandNum != 0)
			{
				HandNum = other.HandNum;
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
				Camp = (PhantomBattleEffectCardCamp)input.ReadEnum();
				break;
			case 16u:
			case 18u:
				cardUid_.AddEntriesFrom(ref input, _repeated_cardUid_codec);
				break;
			case 24u:
				HeapNum = input.ReadInt32();
				break;
			case 32u:
				Type = (ReconstructFromType)input.ReadEnum();
				break;
			case 40u:
				HandNum = input.ReadInt32();
				break;
			}
		}
	}
}
