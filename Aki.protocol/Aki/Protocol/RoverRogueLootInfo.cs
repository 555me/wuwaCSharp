using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueLootInfo : IMessage<RoverRogueLootInfo>, IMessage, IEquatable<RoverRogueLootInfo>, IDeepCloneable<RoverRogueLootInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LootRoomPassedCounterFieldNumber = 1;

	private int lootRoomPassedCounter_;

	public const int LootLvFieldNumber = 2;

	private int lootLv_;

	public const int UnlockFieldNumber = 3;

	private bool unlock_;

	public const int ProgressFieldNumber = 4;

	private int progress_;

	public const int TargetFieldNumber = 5;

	private int target_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LootRoomPassedCounter
	{
		get
		{
			return lootRoomPassedCounter_;
		}
		set
		{
			lootRoomPassedCounter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LootLv
	{
		get
		{
			return lootLv_;
		}
		set
		{
			lootLv_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Unlock
	{
		get
		{
			return unlock_;
		}
		set
		{
			unlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Progress
	{
		get
		{
			return progress_;
		}
		set
		{
			progress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Target
	{
		get
		{
			return target_;
		}
		set
		{
			target_ = value;
		}
	}

	public static RoverRogueLootInfo Create()
	{
		return new RoverRogueLootInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueLootInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueLootInfo(RoverRogueLootInfo other)
		: this()
	{
		lootRoomPassedCounter_ = other.lootRoomPassedCounter_;
		lootLv_ = other.lootLv_;
		unlock_ = other.unlock_;
		progress_ = other.progress_;
		target_ = other.target_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueLootInfo Clone()
	{
		return new RoverRogueLootInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueLootInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueLootInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LootRoomPassedCounter != other.LootRoomPassedCounter)
		{
			return false;
		}
		if (LootLv != other.LootLv)
		{
			return false;
		}
		if (Unlock != other.Unlock)
		{
			return false;
		}
		if (Progress != other.Progress)
		{
			return false;
		}
		if (Target != other.Target)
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
		if (LootRoomPassedCounter != 0)
		{
			num ^= LootRoomPassedCounter.GetHashCode();
		}
		if (LootLv != 0)
		{
			num ^= LootLv.GetHashCode();
		}
		if (Unlock)
		{
			num ^= Unlock.GetHashCode();
		}
		if (Progress != 0)
		{
			num ^= Progress.GetHashCode();
		}
		if (Target != 0)
		{
			num ^= Target.GetHashCode();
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
		if (LootRoomPassedCounter != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LootRoomPassedCounter);
		}
		if (LootLv != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LootLv);
		}
		if (Unlock)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Unlock);
		}
		if (Progress != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Progress);
		}
		if (Target != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Target);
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
		if (LootRoomPassedCounter != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LootRoomPassedCounter);
		}
		if (LootLv != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LootLv);
		}
		if (Unlock)
		{
			num += 2;
		}
		if (Progress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Progress);
		}
		if (Target != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Target);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueLootInfo other)
	{
		if (other != null)
		{
			if (other.LootRoomPassedCounter != 0)
			{
				LootRoomPassedCounter = other.LootRoomPassedCounter;
			}
			if (other.LootLv != 0)
			{
				LootLv = other.LootLv;
			}
			if (other.Unlock)
			{
				Unlock = other.Unlock;
			}
			if (other.Progress != 0)
			{
				Progress = other.Progress;
			}
			if (other.Target != 0)
			{
				Target = other.Target;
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
				LootRoomPassedCounter = input.ReadInt32();
				break;
			case 16u:
				LootLv = input.ReadInt32();
				break;
			case 24u:
				Unlock = input.ReadBool();
				break;
			case 32u:
				Progress = input.ReadInt32();
				break;
			case 40u:
				Target = input.ReadInt32();
				break;
			}
		}
	}
}
