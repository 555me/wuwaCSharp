using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LandingDamageRequest)]
public sealed class LandingDamageRequest : IMessage<LandingDamageRequest>, IMessage, IEquatable<LandingDamageRequest>, IDeepCloneable<LandingDamageRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 15;

	private long entityId_;

	public const int SpeedZFieldNumber = 6;

	private float speedZ_;

	public const int TimeExceedingFieldNumber = 7;

	private int timeExceeding_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float SpeedZ
	{
		get
		{
			return speedZ_;
		}
		set
		{
			speedZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TimeExceeding
	{
		get
		{
			return timeExceeding_;
		}
		set
		{
			timeExceeding_ = value;
		}
	}

	public static LandingDamageRequest Create()
	{
		return new LandingDamageRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandingDamageRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandingDamageRequest(LandingDamageRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		speedZ_ = other.speedZ_;
		timeExceeding_ = other.timeExceeding_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandingDamageRequest Clone()
	{
		return new LandingDamageRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LandingDamageRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LandingDamageRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SpeedZ, other.SpeedZ))
		{
			return false;
		}
		if (TimeExceeding != other.TimeExceeding)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (SpeedZ != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SpeedZ);
		}
		if (TimeExceeding != 0)
		{
			num ^= TimeExceeding.GetHashCode();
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
		if (SpeedZ != 0f)
		{
			output.WriteRawTag((byte)53);
			output.WriteFloat(SpeedZ);
		}
		if (TimeExceeding != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(TimeExceeding);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(EntityId);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (SpeedZ != 0f)
		{
			num += 5;
		}
		if (TimeExceeding != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeExceeding);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LandingDamageRequest other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.SpeedZ != 0f)
			{
				SpeedZ = other.SpeedZ;
			}
			if (other.TimeExceeding != 0)
			{
				TimeExceeding = other.TimeExceeding;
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
			case 53u:
				SpeedZ = input.ReadFloat();
				break;
			case 56u:
				TimeExceeding = input.ReadInt32();
				break;
			case 120u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
