using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DamageContext : IMessage<DamageContext>, IMessage, IEquatable<DamageContext>, IDeepCloneable<DamageContext>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SourceTypeFieldNumber = 1;

	private static readonly DamageSourceType SourceTypeDefaultValue = DamageSourceType.FromBullet;

	private DamageSourceType sourceType_;

	public const int BulletIdFieldNumber = 2;

	private static readonly long BulletIdDefaultValue = 0L;

	private long bulletId_;

	public const int BulletTagsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_bulletTags_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> bulletTags_ = new RepeatedField<int>();

	public const int SkillIdFieldNumber = 4;

	private static readonly long SkillIdDefaultValue = 0L;

	private long skillId_;

	public const int SkillMessageIdFieldNumber = 5;

	private static readonly long SkillMessageIdDefaultValue = 0L;

	private long skillMessageId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageSourceType SourceType
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return sourceType_;
			}
			return SourceTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			sourceType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSourceType => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BulletId
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return bulletId_;
			}
			return BulletIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			bulletId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBulletId => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BulletTags => bulletTags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SkillId
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return skillId_;
			}
			return SkillIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			skillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSkillId => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SkillMessageId
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return skillMessageId_;
			}
			return SkillMessageIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			skillMessageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSkillMessageId => (_hasBits0 & 8) != 0;

	public static DamageContext Create()
	{
		return new DamageContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageContext(DamageContext other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		sourceType_ = other.sourceType_;
		bulletId_ = other.bulletId_;
		bulletTags_ = other.bulletTags_.Clone();
		skillId_ = other.skillId_;
		skillMessageId_ = other.skillMessageId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageContext Clone()
	{
		return new DamageContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSourceType()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBulletId()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSkillId()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSkillMessageId()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DamageContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DamageContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SourceType != other.SourceType)
		{
			return false;
		}
		if (BulletId != other.BulletId)
		{
			return false;
		}
		if (!bulletTags_.Equals(other.bulletTags_))
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (SkillMessageId != other.SkillMessageId)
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
		if (HasSourceType)
		{
			num ^= SourceType.GetHashCode();
		}
		if (HasBulletId)
		{
			num ^= BulletId.GetHashCode();
		}
		num ^= ((object)bulletTags_).GetHashCode();
		if (HasSkillId)
		{
			num ^= SkillId.GetHashCode();
		}
		if (HasSkillMessageId)
		{
			num ^= SkillMessageId.GetHashCode();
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
		if (HasSourceType)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)SourceType);
		}
		if (HasBulletId)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(BulletId);
		}
		bulletTags_.WriteTo(ref output, _repeated_bulletTags_codec);
		if (HasSkillId)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(SkillId);
		}
		if (HasSkillMessageId)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(SkillMessageId);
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
		if (HasSourceType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SourceType);
		}
		if (HasBulletId)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BulletId);
		}
		num += bulletTags_.CalculateSize(_repeated_bulletTags_codec);
		if (HasSkillId)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SkillId);
		}
		if (HasSkillMessageId)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SkillMessageId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DamageContext other)
	{
		if (other != null)
		{
			if (other.HasSourceType)
			{
				SourceType = other.SourceType;
			}
			if (other.HasBulletId)
			{
				BulletId = other.BulletId;
			}
			bulletTags_.Add((IEnumerable<int>)other.bulletTags_);
			if (other.HasSkillId)
			{
				SkillId = other.SkillId;
			}
			if (other.HasSkillMessageId)
			{
				SkillMessageId = other.SkillMessageId;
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
				SourceType = (DamageSourceType)input.ReadEnum();
				break;
			case 16u:
				BulletId = input.ReadInt64();
				break;
			case 24u:
			case 26u:
				bulletTags_.AddEntriesFrom(ref input, _repeated_bulletTags_codec);
				break;
			case 32u:
				SkillId = input.ReadInt64();
				break;
			case 40u:
				SkillMessageId = input.ReadInt64();
				break;
			}
		}
	}
}
