using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SpringFestivalAtmosphereUpdateNotify)]
public sealed class SpringFestivalAtmosphereUpdateNotify : IMessage<SpringFestivalAtmosphereUpdateNotify>, IMessage, IEquatable<SpringFestivalAtmosphereUpdateNotify>, IDeepCloneable<SpringFestivalAtmosphereUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 12;

	private int activityId_;

	public const int AtmosphereFieldNumber = 2;

	private int atmosphere_;

	public const int AtmosphereLevelFieldNumber = 15;

	private int atmosphereLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Atmosphere
	{
		get
		{
			return atmosphere_;
		}
		set
		{
			atmosphere_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AtmosphereLevel
	{
		get
		{
			return atmosphereLevel_;
		}
		set
		{
			atmosphereLevel_ = value;
		}
	}

	public static SpringFestivalAtmosphereUpdateNotify Create()
	{
		return new SpringFestivalAtmosphereUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalAtmosphereUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalAtmosphereUpdateNotify(SpringFestivalAtmosphereUpdateNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		atmosphere_ = other.atmosphere_;
		atmosphereLevel_ = other.atmosphereLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalAtmosphereUpdateNotify Clone()
	{
		return new SpringFestivalAtmosphereUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SpringFestivalAtmosphereUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SpringFestivalAtmosphereUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (Atmosphere != other.Atmosphere)
		{
			return false;
		}
		if (AtmosphereLevel != other.AtmosphereLevel)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (Atmosphere != 0)
		{
			num ^= Atmosphere.GetHashCode();
		}
		if (AtmosphereLevel != 0)
		{
			num ^= AtmosphereLevel.GetHashCode();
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
		if (Atmosphere != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Atmosphere);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ActivityId);
		}
		if (AtmosphereLevel != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(AtmosphereLevel);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (Atmosphere != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Atmosphere);
		}
		if (AtmosphereLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AtmosphereLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SpringFestivalAtmosphereUpdateNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.Atmosphere != 0)
			{
				Atmosphere = other.Atmosphere;
			}
			if (other.AtmosphereLevel != 0)
			{
				AtmosphereLevel = other.AtmosphereLevel;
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
			case 16u:
				Atmosphere = input.ReadInt32();
				break;
			case 96u:
				ActivityId = input.ReadInt32();
				break;
			case 120u:
				AtmosphereLevel = input.ReadInt32();
				break;
			}
		}
	}
}
