using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlFightActionWeaponStopInfo : IMessage<DangoBrawlFightActionWeaponStopInfo>, IMessage, IEquatable<DangoBrawlFightActionWeaponStopInfo>, IDeepCloneable<DangoBrawlFightActionWeaponStopInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetFighterUIdFieldNumber = 1;

	private int targetFighterUId_;

	public const int WeaponSourceItemUidFieldNumber = 2;

	private int weaponSourceItemUid_;

	public const int StopMsFieldNumber = 3;

	private int stopMs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetFighterUId
	{
		get
		{
			return targetFighterUId_;
		}
		set
		{
			targetFighterUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponSourceItemUid
	{
		get
		{
			return weaponSourceItemUid_;
		}
		set
		{
			weaponSourceItemUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StopMs
	{
		get
		{
			return stopMs_;
		}
		set
		{
			stopMs_ = value;
		}
	}

	public static DangoBrawlFightActionWeaponStopInfo Create()
	{
		return new DangoBrawlFightActionWeaponStopInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionWeaponStopInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionWeaponStopInfo(DangoBrawlFightActionWeaponStopInfo other)
		: this()
	{
		targetFighterUId_ = other.targetFighterUId_;
		weaponSourceItemUid_ = other.weaponSourceItemUid_;
		stopMs_ = other.stopMs_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionWeaponStopInfo Clone()
	{
		return new DangoBrawlFightActionWeaponStopInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlFightActionWeaponStopInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlFightActionWeaponStopInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetFighterUId != other.TargetFighterUId)
		{
			return false;
		}
		if (WeaponSourceItemUid != other.WeaponSourceItemUid)
		{
			return false;
		}
		if (StopMs != other.StopMs)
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
		if (TargetFighterUId != 0)
		{
			num ^= TargetFighterUId.GetHashCode();
		}
		if (WeaponSourceItemUid != 0)
		{
			num ^= WeaponSourceItemUid.GetHashCode();
		}
		if (StopMs != 0)
		{
			num ^= StopMs.GetHashCode();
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
		if (TargetFighterUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TargetFighterUId);
		}
		if (WeaponSourceItemUid != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(WeaponSourceItemUid);
		}
		if (StopMs != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(StopMs);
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
		if (TargetFighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetFighterUId);
		}
		if (WeaponSourceItemUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponSourceItemUid);
		}
		if (StopMs != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StopMs);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlFightActionWeaponStopInfo other)
	{
		if (other != null)
		{
			if (other.TargetFighterUId != 0)
			{
				TargetFighterUId = other.TargetFighterUId;
			}
			if (other.WeaponSourceItemUid != 0)
			{
				WeaponSourceItemUid = other.WeaponSourceItemUid;
			}
			if (other.StopMs != 0)
			{
				StopMs = other.StopMs;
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
				TargetFighterUId = input.ReadInt32();
				break;
			case 16u:
				WeaponSourceItemUid = input.ReadInt32();
				break;
			case 24u:
				StopMs = input.ReadInt32();
				break;
			}
		}
	}
}
