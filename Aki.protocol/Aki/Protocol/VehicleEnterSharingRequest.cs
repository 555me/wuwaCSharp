using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.VehicleEnterSharingRequest)]
public sealed class VehicleEnterSharingRequest : IMessage<VehicleEnterSharingRequest>, IMessage, IEquatable<VehicleEnterSharingRequest>, IDeepCloneable<VehicleEnterSharingRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsEnterFieldNumber = 4;

	private bool isEnter_;

	public const int RideModeFieldNumber = 9;

	private ShareRideMode rideMode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static VehicleEnterSharingRequest Create()
	{
		return new VehicleEnterSharingRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleEnterSharingRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleEnterSharingRequest(VehicleEnterSharingRequest other)
		: this()
	{
		isEnter_ = other.isEnter_;
		rideMode_ = other.rideMode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleEnterSharingRequest Clone()
	{
		return new VehicleEnterSharingRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VehicleEnterSharingRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VehicleEnterSharingRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsEnter != other.IsEnter)
		{
			return false;
		}
		if (RideMode != other.RideMode)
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
		if (IsEnter)
		{
			num ^= IsEnter.GetHashCode();
		}
		if (RideMode != ShareRideMode.MovieMotor)
		{
			num ^= RideMode.GetHashCode();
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
		if (IsEnter)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsEnter);
		}
		if (RideMode != ShareRideMode.MovieMotor)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)RideMode);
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
		if (IsEnter)
		{
			num += 2;
		}
		if (RideMode != ShareRideMode.MovieMotor)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RideMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VehicleEnterSharingRequest other)
	{
		if (other != null)
		{
			if (other.IsEnter)
			{
				IsEnter = other.IsEnter;
			}
			if (other.RideMode != ShareRideMode.MovieMotor)
			{
				RideMode = other.RideMode;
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
				IsEnter = input.ReadBool();
				break;
			case 72u:
				RideMode = (ShareRideMode)input.ReadEnum();
				break;
			}
		}
	}
}
