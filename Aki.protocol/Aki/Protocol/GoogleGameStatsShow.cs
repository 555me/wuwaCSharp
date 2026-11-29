using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GoogleGameStatsShow : IMessage<GoogleGameStatsShow>, IMessage, IEquatable<GoogleGameStatsShow>, IDeepCloneable<GoogleGameStatsShow>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TeleportNumberFieldNumber = 1;

	private int teleportNumber_;

	public const int BoxOpenNumberFieldNumber = 2;

	private int boxOpenNumber_;

	public const int ActiveRoleNumberFieldNumber = 3;

	private int activeRoleNumber_;

	public const int ActiveDaysFieldNumber = 4;

	private int activeDays_;

	public const int FetterUnLockMonstersFieldNumber = 5;

	private int fetterUnLockMonsters_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TeleportNumber
	{
		get
		{
			return teleportNumber_;
		}
		set
		{
			teleportNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BoxOpenNumber
	{
		get
		{
			return boxOpenNumber_;
		}
		set
		{
			boxOpenNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActiveRoleNumber
	{
		get
		{
			return activeRoleNumber_;
		}
		set
		{
			activeRoleNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActiveDays
	{
		get
		{
			return activeDays_;
		}
		set
		{
			activeDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FetterUnLockMonsters
	{
		get
		{
			return fetterUnLockMonsters_;
		}
		set
		{
			fetterUnLockMonsters_ = value;
		}
	}

	public static GoogleGameStatsShow Create()
	{
		return new GoogleGameStatsShow();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GoogleGameStatsShow()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GoogleGameStatsShow(GoogleGameStatsShow other)
		: this()
	{
		teleportNumber_ = other.teleportNumber_;
		boxOpenNumber_ = other.boxOpenNumber_;
		activeRoleNumber_ = other.activeRoleNumber_;
		activeDays_ = other.activeDays_;
		fetterUnLockMonsters_ = other.fetterUnLockMonsters_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GoogleGameStatsShow Clone()
	{
		return new GoogleGameStatsShow(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GoogleGameStatsShow);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GoogleGameStatsShow other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TeleportNumber != other.TeleportNumber)
		{
			return false;
		}
		if (BoxOpenNumber != other.BoxOpenNumber)
		{
			return false;
		}
		if (ActiveRoleNumber != other.ActiveRoleNumber)
		{
			return false;
		}
		if (ActiveDays != other.ActiveDays)
		{
			return false;
		}
		if (FetterUnLockMonsters != other.FetterUnLockMonsters)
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
		if (TeleportNumber != 0)
		{
			num ^= TeleportNumber.GetHashCode();
		}
		if (BoxOpenNumber != 0)
		{
			num ^= BoxOpenNumber.GetHashCode();
		}
		if (ActiveRoleNumber != 0)
		{
			num ^= ActiveRoleNumber.GetHashCode();
		}
		if (ActiveDays != 0)
		{
			num ^= ActiveDays.GetHashCode();
		}
		if (FetterUnLockMonsters != 0)
		{
			num ^= FetterUnLockMonsters.GetHashCode();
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
		if (TeleportNumber != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TeleportNumber);
		}
		if (BoxOpenNumber != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(BoxOpenNumber);
		}
		if (ActiveRoleNumber != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ActiveRoleNumber);
		}
		if (ActiveDays != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ActiveDays);
		}
		if (FetterUnLockMonsters != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(FetterUnLockMonsters);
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
		if (TeleportNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeleportNumber);
		}
		if (BoxOpenNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoxOpenNumber);
		}
		if (ActiveRoleNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActiveRoleNumber);
		}
		if (ActiveDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActiveDays);
		}
		if (FetterUnLockMonsters != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FetterUnLockMonsters);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GoogleGameStatsShow other)
	{
		if (other != null)
		{
			if (other.TeleportNumber != 0)
			{
				TeleportNumber = other.TeleportNumber;
			}
			if (other.BoxOpenNumber != 0)
			{
				BoxOpenNumber = other.BoxOpenNumber;
			}
			if (other.ActiveRoleNumber != 0)
			{
				ActiveRoleNumber = other.ActiveRoleNumber;
			}
			if (other.ActiveDays != 0)
			{
				ActiveDays = other.ActiveDays;
			}
			if (other.FetterUnLockMonsters != 0)
			{
				FetterUnLockMonsters = other.FetterUnLockMonsters;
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
				TeleportNumber = input.ReadInt32();
				break;
			case 16u:
				BoxOpenNumber = input.ReadInt32();
				break;
			case 24u:
				ActiveRoleNumber = input.ReadInt32();
				break;
			case 32u:
				ActiveDays = input.ReadInt32();
				break;
			case 40u:
				FetterUnLockMonsters = input.ReadInt32();
				break;
			}
		}
	}
}
