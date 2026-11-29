using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RecordWeaponDamageInfo : IMessage<RecordWeaponDamageInfo>, IMessage, IEquatable<RecordWeaponDamageInfo>, IDeepCloneable<RecordWeaponDamageInfo>, IBufferMessage
{
	private static readonly MessageParser<RecordWeaponDamageInfo> _parser = new MessageParser<RecordWeaponDamageInfo>((Func<RecordWeaponDamageInfo>)(() => new RecordWeaponDamageInfo()));

	private UnknownFieldSet _unknownFields;

	public const int WeaponTypeFieldNumber = 1;

	private int weaponType_;

	public const int DamageCountFieldNumber = 2;

	private long damageCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RecordWeaponDamageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponType
	{
		get
		{
			return weaponType_;
		}
		set
		{
			weaponType_ = value;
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

	public static RecordWeaponDamageInfo Create()
	{
		return new RecordWeaponDamageInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecordWeaponDamageInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecordWeaponDamageInfo(RecordWeaponDamageInfo other)
		: this()
	{
		weaponType_ = other.weaponType_;
		damageCount_ = other.damageCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecordWeaponDamageInfo Clone()
	{
		return new RecordWeaponDamageInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecordWeaponDamageInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecordWeaponDamageInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WeaponType != other.WeaponType)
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
		if (WeaponType != 0)
		{
			num ^= WeaponType.GetHashCode();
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
		if (WeaponType != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WeaponType);
		}
		if (DamageCount != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(DamageCount);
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
		if (WeaponType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponType);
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
	public void MergeFrom(RecordWeaponDamageInfo other)
	{
		if (other != null)
		{
			if (other.WeaponType != 0)
			{
				WeaponType = other.WeaponType;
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
			case 8u:
				WeaponType = input.ReadInt32();
				break;
			case 16u:
				DamageCount = input.ReadInt64();
				break;
			}
		}
	}
}
