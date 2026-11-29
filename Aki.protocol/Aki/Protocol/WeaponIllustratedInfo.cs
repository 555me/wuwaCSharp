using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class WeaponIllustratedInfo : IMessage<WeaponIllustratedInfo>, IMessage, IEquatable<WeaponIllustratedInfo>, IDeepCloneable<WeaponIllustratedInfo>, IBufferMessage
{
	private static readonly MessageParser<WeaponIllustratedInfo> _parser = new MessageParser<WeaponIllustratedInfo>((Func<WeaponIllustratedInfo>)(() => new WeaponIllustratedInfo()));

	private UnknownFieldSet _unknownFields;

	public const int WeaponIdFieldNumber = 1;

	private int weaponId_;

	public const int UnlockTimeFieldNumber = 2;

	private long unlockTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WeaponIllustratedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponId
	{
		get
		{
			return weaponId_;
		}
		set
		{
			weaponId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	public static WeaponIllustratedInfo Create()
	{
		return new WeaponIllustratedInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponIllustratedInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponIllustratedInfo(WeaponIllustratedInfo other)
		: this()
	{
		weaponId_ = other.weaponId_;
		unlockTime_ = other.unlockTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponIllustratedInfo Clone()
	{
		return new WeaponIllustratedInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponIllustratedInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeaponIllustratedInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WeaponId != other.WeaponId)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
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
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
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
		if (WeaponId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WeaponId);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(UnlockTime);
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
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeaponIllustratedInfo other)
	{
		if (other != null)
		{
			if (other.WeaponId != 0)
			{
				WeaponId = other.WeaponId;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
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
				WeaponId = input.ReadInt32();
				break;
			case 16u:
				UnlockTime = input.ReadInt64();
				break;
			}
		}
	}
}
