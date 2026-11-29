using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BuffRecordDamageInfoUpdateNotify)]
public sealed class BuffRecordDamageInfoUpdateNotify : IMessage<BuffRecordDamageInfoUpdateNotify>, IMessage, IEquatable<BuffRecordDamageInfoUpdateNotify>, IDeepCloneable<BuffRecordDamageInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AttackerCountFieldNumber = 14;

	private int attackerCount_;

	public const int DamageCountFieldNumber = 4;

	private long damageCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttackerCount
	{
		get
		{
			return attackerCount_;
		}
		set
		{
			attackerCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DamageCount
	{
		get
		{
			return damageCount_;
		}
		set
		{
			damageCount_ = value;
		}
	}

	public static BuffRecordDamageInfoUpdateNotify Create()
	{
		return new BuffRecordDamageInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffRecordDamageInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffRecordDamageInfoUpdateNotify(BuffRecordDamageInfoUpdateNotify other)
		: this()
	{
		attackerCount_ = other.attackerCount_;
		damageCount_ = other.damageCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffRecordDamageInfoUpdateNotify Clone()
	{
		return new BuffRecordDamageInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BuffRecordDamageInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BuffRecordDamageInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AttackerCount != other.AttackerCount)
		{
			return false;
		}
		if (DamageCount != other.DamageCount)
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
		if (AttackerCount != 0)
		{
			num ^= AttackerCount.GetHashCode();
		}
		if (DamageCount != 0L)
		{
			num ^= DamageCount.GetHashCode();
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
		if (DamageCount != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(DamageCount);
		}
		if (AttackerCount != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(AttackerCount);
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
		if (AttackerCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackerCount);
		}
		if (DamageCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DamageCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BuffRecordDamageInfoUpdateNotify other)
	{
		if (other != null)
		{
			if (other.AttackerCount != 0)
			{
				AttackerCount = other.AttackerCount;
			}
			if (other.DamageCount != 0L)
			{
				DamageCount = other.DamageCount;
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
			case 32u:
				DamageCount = input.ReadInt64();
				break;
			case 112u:
				AttackerCount = input.ReadInt32();
				break;
			}
		}
	}
}
