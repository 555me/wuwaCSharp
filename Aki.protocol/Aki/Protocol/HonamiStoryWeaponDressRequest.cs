using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryWeaponDressRequest)]
public sealed class HonamiStoryWeaponDressRequest : IMessage<HonamiStoryWeaponDressRequest>, IMessage, IEquatable<HonamiStoryWeaponDressRequest>, IDeepCloneable<HonamiStoryWeaponDressRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WeaponItemIdFieldNumber = 15;

	private int weaponItemId_;

	public const int RackIndexFieldNumber = 4;

	private int rackIndex_;

	public const int ActivityIdFieldNumber = 9;

	private int activityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponItemId
	{
		get
		{
			return weaponItemId_;
		}
		set
		{
			weaponItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RackIndex
	{
		get
		{
			return rackIndex_;
		}
		set
		{
			rackIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	public static HonamiStoryWeaponDressRequest Create()
	{
		return new HonamiStoryWeaponDressRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryWeaponDressRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryWeaponDressRequest(HonamiStoryWeaponDressRequest other)
		: this()
	{
		weaponItemId_ = other.weaponItemId_;
		rackIndex_ = other.rackIndex_;
		activityId_ = other.activityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryWeaponDressRequest Clone()
	{
		return new HonamiStoryWeaponDressRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryWeaponDressRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryWeaponDressRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WeaponItemId != other.WeaponItemId)
		{
			return false;
		}
		if (RackIndex != other.RackIndex)
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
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
		if (WeaponItemId != 0)
		{
			num ^= WeaponItemId.GetHashCode();
		}
		if (RackIndex != 0)
		{
			num ^= RackIndex.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (RackIndex != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RackIndex);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ActivityId);
		}
		if (WeaponItemId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(WeaponItemId);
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
		if (WeaponItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponItemId);
		}
		if (RackIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RackIndex);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryWeaponDressRequest other)
	{
		if (other != null)
		{
			if (other.WeaponItemId != 0)
			{
				WeaponItemId = other.WeaponItemId;
			}
			if (other.RackIndex != 0)
			{
				RackIndex = other.RackIndex;
			}
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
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
				RackIndex = input.ReadInt32();
				break;
			case 72u:
				ActivityId = input.ReadInt32();
				break;
			case 120u:
				WeaponItemId = input.ReadInt32();
				break;
			}
		}
	}
}
