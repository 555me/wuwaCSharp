using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BuffRecordTotalInfoNotify)]
public sealed class BuffRecordTotalInfoNotify : IMessage<BuffRecordTotalInfoNotify>, IMessage, IEquatable<BuffRecordTotalInfoNotify>, IDeepCloneable<BuffRecordTotalInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AttackerCountFieldNumber = 6;

	private int attackerCount_;

	public const int DamageCountFieldNumber = 10;

	private long damageCount_;

	public const int RecordWeaponDamageInfoListFieldNumber = 15;

	private static readonly FieldCodec<RecordWeaponDamageInfo> _repeated_recordWeaponDamageInfoList_codec = FieldCodec.ForMessage<RecordWeaponDamageInfo>(122u, RecordWeaponDamageInfo.Parser);

	private readonly RepeatedField<RecordWeaponDamageInfo> recordWeaponDamageInfoList_ = new RepeatedField<RecordWeaponDamageInfo>();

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RecordWeaponDamageInfo> RecordWeaponDamageInfoList => recordWeaponDamageInfoList_;

	public static BuffRecordTotalInfoNotify Create()
	{
		return new BuffRecordTotalInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffRecordTotalInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffRecordTotalInfoNotify(BuffRecordTotalInfoNotify other)
		: this()
	{
		attackerCount_ = other.attackerCount_;
		damageCount_ = other.damageCount_;
		recordWeaponDamageInfoList_ = other.recordWeaponDamageInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffRecordTotalInfoNotify Clone()
	{
		return new BuffRecordTotalInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BuffRecordTotalInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BuffRecordTotalInfoNotify other)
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
		if (!recordWeaponDamageInfoList_.Equals(other.recordWeaponDamageInfoList_))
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
		num ^= ((object)recordWeaponDamageInfoList_).GetHashCode();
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
		if (AttackerCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(AttackerCount);
		}
		if (DamageCount != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(DamageCount);
		}
		recordWeaponDamageInfoList_.WriteTo(ref output, _repeated_recordWeaponDamageInfoList_codec);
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
		num += recordWeaponDamageInfoList_.CalculateSize(_repeated_recordWeaponDamageInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BuffRecordTotalInfoNotify other)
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
			recordWeaponDamageInfoList_.Add((IEnumerable<RecordWeaponDamageInfo>)other.recordWeaponDamageInfoList_);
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
			case 48u:
				AttackerCount = input.ReadInt32();
				break;
			case 80u:
				DamageCount = input.ReadInt64();
				break;
			case 122u:
				recordWeaponDamageInfoList_.AddEntriesFrom(ref input, _repeated_recordWeaponDamageInfoList_codec);
				break;
			}
		}
	}
}
