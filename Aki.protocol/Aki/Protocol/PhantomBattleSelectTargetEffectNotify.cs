using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleSelectTargetEffectNotify)]
public sealed class PhantomBattleSelectTargetEffectNotify : IMessage<PhantomBattleSelectTargetEffectNotify>, IMessage, IEquatable<PhantomBattleSelectTargetEffectNotify>, IDeepCloneable<PhantomBattleSelectTargetEffectNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FighterUIdFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_fighterUId_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> fighterUId_ = new RepeatedField<int>();

	public const int NumFieldNumber = 7;

	private int num_;

	public const int EffectTypeFieldNumber = 9;

	private int effectType_;

	public const int OwnerUidFieldNumber = 10;

	private int ownerUid_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FighterUId => fighterUId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Num
	{
		get
		{
			return num_;
		}
		set
		{
			num_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EffectType
	{
		get
		{
			return effectType_;
		}
		set
		{
			effectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OwnerUid
	{
		get
		{
			return ownerUid_;
		}
		set
		{
			ownerUid_ = value;
		}
	}

	public static PhantomBattleSelectTargetEffectNotify Create()
	{
		return new PhantomBattleSelectTargetEffectNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSelectTargetEffectNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSelectTargetEffectNotify(PhantomBattleSelectTargetEffectNotify other)
		: this()
	{
		fighterUId_ = other.fighterUId_.Clone();
		num_ = other.num_;
		effectType_ = other.effectType_;
		ownerUid_ = other.ownerUid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSelectTargetEffectNotify Clone()
	{
		return new PhantomBattleSelectTargetEffectNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleSelectTargetEffectNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleSelectTargetEffectNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!fighterUId_.Equals(other.fighterUId_))
		{
			return false;
		}
		if (Num != other.Num)
		{
			return false;
		}
		if (EffectType != other.EffectType)
		{
			return false;
		}
		if (OwnerUid != other.OwnerUid)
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
		num ^= ((object)fighterUId_).GetHashCode();
		if (Num != 0)
		{
			num ^= Num.GetHashCode();
		}
		if (EffectType != 0)
		{
			num ^= EffectType.GetHashCode();
		}
		if (OwnerUid != 0)
		{
			num ^= OwnerUid.GetHashCode();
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
		if (Num != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Num);
		}
		if (EffectType != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(EffectType);
		}
		if (OwnerUid != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(OwnerUid);
		}
		fighterUId_.WriteTo(ref output, _repeated_fighterUId_codec);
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
		num += fighterUId_.CalculateSize(_repeated_fighterUId_codec);
		if (Num != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Num);
		}
		if (EffectType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectType);
		}
		if (OwnerUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnerUid);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleSelectTargetEffectNotify other)
	{
		if (other != null)
		{
			fighterUId_.Add((IEnumerable<int>)other.fighterUId_);
			if (other.Num != 0)
			{
				Num = other.Num;
			}
			if (other.EffectType != 0)
			{
				EffectType = other.EffectType;
			}
			if (other.OwnerUid != 0)
			{
				OwnerUid = other.OwnerUid;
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
			case 56u:
				Num = input.ReadInt32();
				break;
			case 72u:
				EffectType = input.ReadInt32();
				break;
			case 80u:
				OwnerUid = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				fighterUId_.AddEntriesFrom(ref input, _repeated_fighterUId_codec);
				break;
			}
		}
	}
}
