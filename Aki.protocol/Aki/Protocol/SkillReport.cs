using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SkillReport : IMessage<SkillReport>, IMessage, IEquatable<SkillReport>, IDeepCloneable<SkillReport>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillIdFieldNumber = 1;

	private long skillId_;

	public const int UseCountFieldNumber = 2;

	private int useCount_;

	public const int HitCountFieldNumber = 3;

	private int hitCount_;

	public const int ExpectHitCountFieldNumber = 4;

	private int expectHitCount_;

	public const int RealHitCountFieldNumber = 5;

	private int realHitCount_;

	public const int DamageFieldNumber = 6;

	private long damage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseCount
	{
		get
		{
			return useCount_;
		}
		set
		{
			useCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HitCount
	{
		get
		{
			return hitCount_;
		}
		set
		{
			hitCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExpectHitCount
	{
		get
		{
			return expectHitCount_;
		}
		set
		{
			expectHitCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RealHitCount
	{
		get
		{
			return realHitCount_;
		}
		set
		{
			realHitCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Damage
	{
		get
		{
			return damage_;
		}
		set
		{
			damage_ = value;
		}
	}

	public static SkillReport Create()
	{
		return new SkillReport();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillReport()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillReport(SkillReport other)
		: this()
	{
		skillId_ = other.skillId_;
		useCount_ = other.useCount_;
		hitCount_ = other.hitCount_;
		expectHitCount_ = other.expectHitCount_;
		realHitCount_ = other.realHitCount_;
		damage_ = other.damage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillReport Clone()
	{
		return new SkillReport(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SkillReport);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SkillReport other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (UseCount != other.UseCount)
		{
			return false;
		}
		if (HitCount != other.HitCount)
		{
			return false;
		}
		if (ExpectHitCount != other.ExpectHitCount)
		{
			return false;
		}
		if (RealHitCount != other.RealHitCount)
		{
			return false;
		}
		if (Damage != other.Damage)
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
		if (SkillId != 0L)
		{
			num ^= SkillId.GetHashCode();
		}
		if (UseCount != 0)
		{
			num ^= UseCount.GetHashCode();
		}
		if (HitCount != 0)
		{
			num ^= HitCount.GetHashCode();
		}
		if (ExpectHitCount != 0)
		{
			num ^= ExpectHitCount.GetHashCode();
		}
		if (RealHitCount != 0)
		{
			num ^= RealHitCount.GetHashCode();
		}
		if (Damage != 0L)
		{
			num ^= Damage.GetHashCode();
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
		if (SkillId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(SkillId);
		}
		if (UseCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(UseCount);
		}
		if (HitCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(HitCount);
		}
		if (ExpectHitCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ExpectHitCount);
		}
		if (RealHitCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(RealHitCount);
		}
		if (Damage != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(Damage);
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
		if (SkillId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SkillId);
		}
		if (UseCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseCount);
		}
		if (HitCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HitCount);
		}
		if (ExpectHitCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpectHitCount);
		}
		if (RealHitCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RealHitCount);
		}
		if (Damage != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Damage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SkillReport other)
	{
		if (other != null)
		{
			if (other.SkillId != 0L)
			{
				SkillId = other.SkillId;
			}
			if (other.UseCount != 0)
			{
				UseCount = other.UseCount;
			}
			if (other.HitCount != 0)
			{
				HitCount = other.HitCount;
			}
			if (other.ExpectHitCount != 0)
			{
				ExpectHitCount = other.ExpectHitCount;
			}
			if (other.RealHitCount != 0)
			{
				RealHitCount = other.RealHitCount;
			}
			if (other.Damage != 0L)
			{
				Damage = other.Damage;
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
				SkillId = input.ReadInt64();
				break;
			case 16u:
				UseCount = input.ReadInt32();
				break;
			case 24u:
				HitCount = input.ReadInt32();
				break;
			case 32u:
				ExpectHitCount = input.ReadInt32();
				break;
			case 40u:
				RealHitCount = input.ReadInt32();
				break;
			case 48u:
				Damage = input.ReadInt64();
				break;
			}
		}
	}
}
