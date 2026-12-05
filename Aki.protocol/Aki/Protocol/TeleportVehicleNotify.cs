using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TeleportVehicleNotify)]
public sealed class TeleportVehicleNotify : IMessage<TeleportVehicleNotify>, IMessage, IEquatable<TeleportVehicleNotify>, IDeepCloneable<TeleportVehicleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LocationFieldNumber = 13;

	private Vector location_;

	public const int RotationFieldNumber = 8;

	private Rotator rotation_;

	public const int ReasonFieldNumber = 3;

	private TeleportReason reason_;

	public const int PsgPlayerIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_psgPlayerIds_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> psgPlayerIds_ = new RepeatedField<int>();

	public const int PsgEntityIdsFieldNumber = 10;

	private static readonly FieldCodec<long> _repeated_psgEntityIds_codec = FieldCodec.ForInt64(82u);

	private readonly RepeatedField<long> psgEntityIds_ = new RepeatedField<long>();

	public const int VehicleFieldNumber = 4;

	private long vehicle_;

	public const int NoLoadingFieldNumber = 7;

	private bool noLoading_;

	public const int TransitionOptionFieldNumber = 5;

	private TransitionOptionPb transitionOption_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Location
	{
		get
		{
			return location_;
		}
		set
		{
			location_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportReason Reason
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PsgPlayerIds => psgPlayerIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> PsgEntityIds => psgEntityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Vehicle
	{
		get
		{
			return vehicle_;
		}
		set
		{
			vehicle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NoLoading
	{
		get
		{
			return noLoading_;
		}
		set
		{
			noLoading_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionOptionPb TransitionOption
	{
		get
		{
			return transitionOption_;
		}
		set
		{
			transitionOption_ = value;
		}
	}

	public static TeleportVehicleNotify Create()
	{
		return new TeleportVehicleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportVehicleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportVehicleNotify(TeleportVehicleNotify other)
		: this()
	{
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		reason_ = other.reason_;
		psgPlayerIds_ = other.psgPlayerIds_.Clone();
		psgEntityIds_ = other.psgEntityIds_.Clone();
		vehicle_ = other.vehicle_;
		noLoading_ = other.noLoading_;
		transitionOption_ = ((other.transitionOption_ != null) ? other.transitionOption_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportVehicleNotify Clone()
	{
		return new TeleportVehicleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeleportVehicleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeleportVehicleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Location, other.Location))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (!psgPlayerIds_.Equals(other.psgPlayerIds_))
		{
			return false;
		}
		if (!psgEntityIds_.Equals(other.psgEntityIds_))
		{
			return false;
		}
		if (Vehicle != other.Vehicle)
		{
			return false;
		}
		if (NoLoading != other.NoLoading)
		{
			return false;
		}
		if (!object.Equals(TransitionOption, other.TransitionOption))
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
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		if (Reason != TeleportReason.Transfer)
		{
			num ^= Reason.GetHashCode();
		}
		num ^= ((object)psgPlayerIds_).GetHashCode();
		num ^= ((object)psgEntityIds_).GetHashCode();
		if (Vehicle != 0L)
		{
			num ^= Vehicle.GetHashCode();
		}
		if (NoLoading)
		{
			num ^= NoLoading.GetHashCode();
		}
		if (transitionOption_ != null)
		{
			num ^= TransitionOption.GetHashCode();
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
		if (Reason != TeleportReason.Transfer)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)Reason);
		}
		if (Vehicle != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(Vehicle);
		}
		if (transitionOption_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)TransitionOption);
		}
		if (NoLoading)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(NoLoading);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		psgEntityIds_.WriteTo(ref output, _repeated_psgEntityIds_codec);
		if (location_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)Location);
		}
		psgPlayerIds_.WriteTo(ref output, _repeated_psgPlayerIds_codec);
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
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (Reason != TeleportReason.Transfer)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		num += psgPlayerIds_.CalculateSize(_repeated_psgPlayerIds_codec);
		num += psgEntityIds_.CalculateSize(_repeated_psgEntityIds_codec);
		if (Vehicle != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Vehicle);
		}
		if (NoLoading)
		{
			num += 2;
		}
		if (transitionOption_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionOption);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeleportVehicleNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new Vector();
			}
			Location.MergeFrom(other.Location);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Rotator();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		if (other.Reason != TeleportReason.Transfer)
		{
			Reason = other.Reason;
		}
		psgPlayerIds_.Add((IEnumerable<int>)other.psgPlayerIds_);
		psgEntityIds_.Add((IEnumerable<long>)other.psgEntityIds_);
		if (other.Vehicle != 0L)
		{
			Vehicle = other.Vehicle;
		}
		if (other.NoLoading)
		{
			NoLoading = other.NoLoading;
		}
		if (other.transitionOption_ != null)
		{
			if (transitionOption_ == null)
			{
				TransitionOption = new TransitionOptionPb();
			}
			TransitionOption.MergeFrom(other.TransitionOption);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 24u:
				Reason = (TeleportReason)input.ReadEnum();
				break;
			case 32u:
				Vehicle = input.ReadInt64();
				break;
			case 42u:
				if (transitionOption_ == null)
				{
					TransitionOption = new TransitionOptionPb();
				}
				input.ReadMessage((IMessage)(object)TransitionOption);
				break;
			case 56u:
				NoLoading = input.ReadBool();
				break;
			case 66u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 80u:
			case 82u:
				psgEntityIds_.AddEntriesFrom(ref input, _repeated_psgEntityIds_codec);
				break;
			case 106u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 112u:
			case 114u:
				psgPlayerIds_.AddEntriesFrom(ref input, _repeated_psgPlayerIds_codec);
				break;
			}
		}
	}
}
