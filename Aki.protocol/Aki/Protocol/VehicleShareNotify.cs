using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.VehicleShareNotify)]
public sealed class VehicleShareNotify : IMessage<VehicleShareNotify>, IMessage, IEquatable<VehicleShareNotify>, IDeepCloneable<VehicleShareNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 11;

	private int playerId_;

	public const int RideModeFieldNumber = 7;

	private ShareRideMode rideMode_;

	public const int IsEnterFieldNumber = 12;

	private bool isEnter_;

	public const int ReasonFieldNumber = 14;

	private VehicleShareReason reason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShareRideMode RideMode
	{
		get
		{
			return rideMode_;
		}
		set
		{
			rideMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsEnter
	{
		get
		{
			return isEnter_;
		}
		set
		{
			isEnter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleShareReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	public static VehicleShareNotify Create()
	{
		return new VehicleShareNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleShareNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleShareNotify(VehicleShareNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		rideMode_ = other.rideMode_;
		isEnter_ = other.isEnter_;
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleShareNotify Clone()
	{
		return new VehicleShareNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VehicleShareNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VehicleShareNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (RideMode != other.RideMode)
		{
			return false;
		}
		if (IsEnter != other.IsEnter)
		{
			return false;
		}
		if (Reason != other.Reason)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (RideMode != ShareRideMode.MovieMotor)
		{
			num ^= RideMode.GetHashCode();
		}
		if (IsEnter)
		{
			num ^= IsEnter.GetHashCode();
		}
		if (Reason != VehicleShareReason.ClientRequest)
		{
			num ^= Reason.GetHashCode();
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
		if (RideMode != ShareRideMode.MovieMotor)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)RideMode);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(PlayerId);
		}
		if (IsEnter)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsEnter);
		}
		if (Reason != VehicleShareReason.ClientRequest)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)Reason);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (RideMode != ShareRideMode.MovieMotor)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RideMode);
		}
		if (IsEnter)
		{
			num += 2;
		}
		if (Reason != VehicleShareReason.ClientRequest)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VehicleShareNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.RideMode != ShareRideMode.MovieMotor)
			{
				RideMode = other.RideMode;
			}
			if (other.IsEnter)
			{
				IsEnter = other.IsEnter;
			}
			if (other.Reason != VehicleShareReason.ClientRequest)
			{
				Reason = other.Reason;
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
			case 56u:
				RideMode = (ShareRideMode)input.ReadEnum();
				break;
			case 88u:
				PlayerId = input.ReadInt32();
				break;
			case 96u:
				IsEnter = input.ReadBool();
				break;
			case 112u:
				Reason = (VehicleShareReason)input.ReadEnum();
				break;
			}
		}
	}
}
