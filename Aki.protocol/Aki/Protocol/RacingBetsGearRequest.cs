using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RacingBetsGearRequest)]
public sealed class RacingBetsGearRequest : IMessage<RacingBetsGearRequest>, IMessage, IEquatable<RacingBetsGearRequest>, IDeepCloneable<RacingBetsGearRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 12;

	private int activityId_;

	public const int LegMatchIdFieldNumber = 14;

	private int legMatchId_;

	public const int DangoIdFieldNumber = 5;

	private int dangoId_;

	public const int GearIdFieldNumber = 15;

	private int gearId_;

	public const int CashFieldNumber = 13;

	private int cash_;

	public const int OddsVersionFieldNumber = 9;

	private string oddsVersion_ = "";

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
	public int LegMatchId
	{
		get
		{
			return legMatchId_;
		}
		set
		{
			legMatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DangoId
	{
		get
		{
			return dangoId_;
		}
		set
		{
			dangoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GearId
	{
		get
		{
			return gearId_;
		}
		set
		{
			gearId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Cash
	{
		get
		{
			return cash_;
		}
		set
		{
			cash_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OddsVersion
	{
		get
		{
			return oddsVersion_;
		}
		set
		{
			oddsVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static RacingBetsGearRequest Create()
	{
		return new RacingBetsGearRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsGearRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsGearRequest(RacingBetsGearRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		legMatchId_ = other.legMatchId_;
		dangoId_ = other.dangoId_;
		gearId_ = other.gearId_;
		cash_ = other.cash_;
		oddsVersion_ = other.oddsVersion_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsGearRequest Clone()
	{
		return new RacingBetsGearRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsGearRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsGearRequest other)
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
		if (LegMatchId != other.LegMatchId)
		{
			return false;
		}
		if (DangoId != other.DangoId)
		{
			return false;
		}
		if (GearId != other.GearId)
		{
			return false;
		}
		if (Cash != other.Cash)
		{
			return false;
		}
		if (OddsVersion != other.OddsVersion)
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
		if (LegMatchId != 0)
		{
			num ^= LegMatchId.GetHashCode();
		}
		if (DangoId != 0)
		{
			num ^= DangoId.GetHashCode();
		}
		if (GearId != 0)
		{
			num ^= GearId.GetHashCode();
		}
		if (Cash != 0)
		{
			num ^= Cash.GetHashCode();
		}
		if (OddsVersion.Length != 0)
		{
			num ^= OddsVersion.GetHashCode();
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
		if (DangoId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(DangoId);
		}
		if (OddsVersion.Length != 0)
		{
			output.WriteRawTag((byte)74);
			output.WriteString(OddsVersion);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ActivityId);
		}
		if (Cash != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Cash);
		}
		if (LegMatchId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(LegMatchId);
		}
		if (GearId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(GearId);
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
		if (LegMatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LegMatchId);
		}
		if (DangoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DangoId);
		}
		if (GearId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GearId);
		}
		if (Cash != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cash);
		}
		if (OddsVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OddsVersion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsGearRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.LegMatchId != 0)
			{
				LegMatchId = other.LegMatchId;
			}
			if (other.DangoId != 0)
			{
				DangoId = other.DangoId;
			}
			if (other.GearId != 0)
			{
				GearId = other.GearId;
			}
			if (other.Cash != 0)
			{
				Cash = other.Cash;
			}
			if (other.OddsVersion.Length != 0)
			{
				OddsVersion = other.OddsVersion;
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
			case 40u:
				DangoId = input.ReadInt32();
				break;
			case 74u:
				OddsVersion = input.ReadString();
				break;
			case 96u:
				ActivityId = input.ReadInt32();
				break;
			case 104u:
				Cash = input.ReadInt32();
				break;
			case 112u:
				LegMatchId = input.ReadInt32();
				break;
			case 120u:
				GearId = input.ReadInt32();
				break;
			}
		}
	}
}
