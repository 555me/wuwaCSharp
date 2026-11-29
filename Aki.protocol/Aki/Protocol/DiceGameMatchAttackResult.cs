using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchAttackResult : IMessage<DiceGameMatchAttackResult>, IMessage, IEquatable<DiceGameMatchAttackResult>, IDeepCloneable<DiceGameMatchAttackResult>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AttackerIncIdFieldNumber = 1;

	private int attackerIncId_;

	public const int TargetIncIdFieldNumber = 2;

	private int targetIncId_;

	public const int BaseDamageFieldNumber = 3;

	private int baseDamage_;

	public const int FinalDamageFieldNumber = 4;

	private int finalDamage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttackerIncId
	{
		get
		{
			return attackerIncId_;
		}
		set
		{
			attackerIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetIncId
	{
		get
		{
			return targetIncId_;
		}
		set
		{
			targetIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BaseDamage
	{
		get
		{
			return baseDamage_;
		}
		set
		{
			baseDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FinalDamage
	{
		get
		{
			return finalDamage_;
		}
		set
		{
			finalDamage_ = value;
		}
	}

	public static DiceGameMatchAttackResult Create()
	{
		return new DiceGameMatchAttackResult();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAttackResult()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAttackResult(DiceGameMatchAttackResult other)
		: this()
	{
		attackerIncId_ = other.attackerIncId_;
		targetIncId_ = other.targetIncId_;
		baseDamage_ = other.baseDamage_;
		finalDamage_ = other.finalDamage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAttackResult Clone()
	{
		return new DiceGameMatchAttackResult(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchAttackResult);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchAttackResult other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AttackerIncId != other.AttackerIncId)
		{
			return false;
		}
		if (TargetIncId != other.TargetIncId)
		{
			return false;
		}
		if (BaseDamage != other.BaseDamage)
		{
			return false;
		}
		if (FinalDamage != other.FinalDamage)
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
		if (AttackerIncId != 0)
		{
			num ^= AttackerIncId.GetHashCode();
		}
		if (TargetIncId != 0)
		{
			num ^= TargetIncId.GetHashCode();
		}
		if (BaseDamage != 0)
		{
			num ^= BaseDamage.GetHashCode();
		}
		if (FinalDamage != 0)
		{
			num ^= FinalDamage.GetHashCode();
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
		if (AttackerIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AttackerIncId);
		}
		if (TargetIncId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TargetIncId);
		}
		if (BaseDamage != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BaseDamage);
		}
		if (FinalDamage != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(FinalDamage);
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
		if (AttackerIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackerIncId);
		}
		if (TargetIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetIncId);
		}
		if (BaseDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseDamage);
		}
		if (FinalDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinalDamage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchAttackResult other)
	{
		if (other != null)
		{
			if (other.AttackerIncId != 0)
			{
				AttackerIncId = other.AttackerIncId;
			}
			if (other.TargetIncId != 0)
			{
				TargetIncId = other.TargetIncId;
			}
			if (other.BaseDamage != 0)
			{
				BaseDamage = other.BaseDamage;
			}
			if (other.FinalDamage != 0)
			{
				FinalDamage = other.FinalDamage;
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
				AttackerIncId = input.ReadInt32();
				break;
			case 16u:
				TargetIncId = input.ReadInt32();
				break;
			case 24u:
				BaseDamage = input.ReadInt32();
				break;
			case 32u:
				FinalDamage = input.ReadInt32();
				break;
			}
		}
	}
}
