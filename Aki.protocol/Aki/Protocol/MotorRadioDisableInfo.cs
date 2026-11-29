using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorRadioDisableInfo : IMessage<MotorRadioDisableInfo>, IMessage, IEquatable<MotorRadioDisableInfo>, IDeepCloneable<MotorRadioDisableInfo>, IBufferMessage
{
	public enum RangeOneofCase
	{
		None = 0,
		ByAreaId = 2,
		ByAbsoluteRange = 3,
		ByRangeEntities = 4
	}

	private static readonly MessageParser<MotorRadioDisableInfo> _parser = new MessageParser<MotorRadioDisableInfo>((Func<MotorRadioDisableInfo>)(() => new MotorRadioDisableInfo()));

	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int ByAreaIdFieldNumber = 2;

	public const int ByAbsoluteRangeFieldNumber = 3;

	public const int ByRangeEntitiesFieldNumber = 4;

	private object range_;

	private RangeOneofCase rangeCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorRadioDisableInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRadioAreaIdRange ByAreaId
	{
		get
		{
			if (rangeCase_ != RangeOneofCase.ByAreaId)
			{
				return null;
			}
			return (MotorRadioAreaIdRange)range_;
		}
		set
		{
			range_ = value;
			rangeCase_ = ((value != null) ? RangeOneofCase.ByAreaId : RangeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRadioAbsoluteRange ByAbsoluteRange
	{
		get
		{
			if (rangeCase_ != RangeOneofCase.ByAbsoluteRange)
			{
				return null;
			}
			return (MotorRadioAbsoluteRange)range_;
		}
		set
		{
			range_ = value;
			rangeCase_ = ((value != null) ? RangeOneofCase.ByAbsoluteRange : RangeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRadioEntityRange ByRangeEntities
	{
		get
		{
			if (rangeCase_ != RangeOneofCase.ByRangeEntities)
			{
				return null;
			}
			return (MotorRadioEntityRange)range_;
		}
		set
		{
			range_ = value;
			rangeCase_ = ((value != null) ? RangeOneofCase.ByRangeEntities : RangeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RangeOneofCase RangeCase => rangeCase_;

	public static MotorRadioDisableInfo Create()
	{
		return new MotorRadioDisableInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRadioDisableInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRadioDisableInfo(MotorRadioDisableInfo other)
		: this()
	{
		instId_ = other.instId_;
		switch (other.RangeCase)
		{
		case RangeOneofCase.ByAreaId:
			ByAreaId = other.ByAreaId.Clone();
			break;
		case RangeOneofCase.ByAbsoluteRange:
			ByAbsoluteRange = other.ByAbsoluteRange.Clone();
			break;
		case RangeOneofCase.ByRangeEntities:
			ByRangeEntities = other.ByRangeEntities.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRadioDisableInfo Clone()
	{
		return new MotorRadioDisableInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRange()
	{
		rangeCase_ = RangeOneofCase.None;
		range_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorRadioDisableInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorRadioDisableInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (!object.Equals(ByAreaId, other.ByAreaId))
		{
			return false;
		}
		if (!object.Equals(ByAbsoluteRange, other.ByAbsoluteRange))
		{
			return false;
		}
		if (!object.Equals(ByRangeEntities, other.ByRangeEntities))
		{
			return false;
		}
		if (RangeCase != other.RangeCase)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (rangeCase_ == RangeOneofCase.ByAreaId)
		{
			num ^= ByAreaId.GetHashCode();
		}
		if (rangeCase_ == RangeOneofCase.ByAbsoluteRange)
		{
			num ^= ByAbsoluteRange.GetHashCode();
		}
		if (rangeCase_ == RangeOneofCase.ByRangeEntities)
		{
			num ^= ByRangeEntities.GetHashCode();
		}
		num ^= (int)rangeCase_;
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InstId);
		}
		if (rangeCase_ == RangeOneofCase.ByAreaId)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)ByAreaId);
		}
		if (rangeCase_ == RangeOneofCase.ByAbsoluteRange)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)ByAbsoluteRange);
		}
		if (rangeCase_ == RangeOneofCase.ByRangeEntities)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)ByRangeEntities);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (rangeCase_ == RangeOneofCase.ByAreaId)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ByAreaId);
		}
		if (rangeCase_ == RangeOneofCase.ByAbsoluteRange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ByAbsoluteRange);
		}
		if (rangeCase_ == RangeOneofCase.ByRangeEntities)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ByRangeEntities);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorRadioDisableInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.InstId != 0)
		{
			InstId = other.InstId;
		}
		switch (other.RangeCase)
		{
		case RangeOneofCase.ByAreaId:
			if (ByAreaId == null)
			{
				ByAreaId = new MotorRadioAreaIdRange();
			}
			ByAreaId.MergeFrom(other.ByAreaId);
			break;
		case RangeOneofCase.ByAbsoluteRange:
			if (ByAbsoluteRange == null)
			{
				ByAbsoluteRange = new MotorRadioAbsoluteRange();
			}
			ByAbsoluteRange.MergeFrom(other.ByAbsoluteRange);
			break;
		case RangeOneofCase.ByRangeEntities:
			if (ByRangeEntities == null)
			{
				ByRangeEntities = new MotorRadioEntityRange();
			}
			ByRangeEntities.MergeFrom(other.ByRangeEntities);
			break;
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
			case 8u:
				InstId = input.ReadInt32();
				break;
			case 18u:
			{
				MotorRadioAreaIdRange motorRadioAreaIdRange = new MotorRadioAreaIdRange();
				if (rangeCase_ == RangeOneofCase.ByAreaId)
				{
					motorRadioAreaIdRange.MergeFrom(ByAreaId);
				}
				input.ReadMessage((IMessage)(object)motorRadioAreaIdRange);
				ByAreaId = motorRadioAreaIdRange;
				break;
			}
			case 26u:
			{
				MotorRadioAbsoluteRange motorRadioAbsoluteRange = new MotorRadioAbsoluteRange();
				if (rangeCase_ == RangeOneofCase.ByAbsoluteRange)
				{
					motorRadioAbsoluteRange.MergeFrom(ByAbsoluteRange);
				}
				input.ReadMessage((IMessage)(object)motorRadioAbsoluteRange);
				ByAbsoluteRange = motorRadioAbsoluteRange;
				break;
			}
			case 34u:
			{
				MotorRadioEntityRange motorRadioEntityRange = new MotorRadioEntityRange();
				if (rangeCase_ == RangeOneofCase.ByRangeEntities)
				{
					motorRadioEntityRange.MergeFrom(ByRangeEntities);
				}
				input.ReadMessage((IMessage)(object)motorRadioEntityRange);
				ByRangeEntities = motorRadioEntityRange;
				break;
			}
			}
		}
	}
}
