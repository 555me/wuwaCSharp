using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class WeekCardInfo : IMessage<WeekCardInfo>, IMessage, IEquatable<WeekCardInfo>, IDeepCloneable<WeekCardInfo>, IBufferMessage
{
	private static readonly MessageParser<WeekCardInfo> _parser = new MessageParser<WeekCardInfo>((Func<WeekCardInfo>)(() => new WeekCardInfo()));

	private UnknownFieldSet _unknownFields;

	public const int WeekCardIdFieldNumber = 1;

	private int weekCardId_;

	public const int DaysFieldNumber = 2;

	private int days_;

	public const int BuyTimeStampFieldNumber = 3;

	private long buyTimeStamp_;

	public const int EndTimeStampFieldNumber = 4;

	private long endTimeStamp_;

	public const int WeekCardContentInfosFieldNumber = 5;

	private static readonly FieldCodec<WeekCardContentInfo> _repeated_weekCardContentInfos_codec = FieldCodec.ForMessage<WeekCardContentInfo>(42u, WeekCardContentInfo.Parser);

	private readonly RepeatedField<WeekCardContentInfo> weekCardContentInfos_ = new RepeatedField<WeekCardContentInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WeekCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeekCardId
	{
		get
		{
			return weekCardId_;
		}
		set
		{
			weekCardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Days
	{
		get
		{
			return days_;
		}
		set
		{
			days_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BuyTimeStamp
	{
		get
		{
			return buyTimeStamp_;
		}
		set
		{
			buyTimeStamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTimeStamp
	{
		get
		{
			return endTimeStamp_;
		}
		set
		{
			endTimeStamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WeekCardContentInfo> WeekCardContentInfos => weekCardContentInfos_;

	public static WeekCardInfo Create()
	{
		return new WeekCardInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeekCardInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeekCardInfo(WeekCardInfo other)
		: this()
	{
		weekCardId_ = other.weekCardId_;
		days_ = other.days_;
		buyTimeStamp_ = other.buyTimeStamp_;
		endTimeStamp_ = other.endTimeStamp_;
		weekCardContentInfos_ = other.weekCardContentInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeekCardInfo Clone()
	{
		return new WeekCardInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeekCardInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeekCardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WeekCardId != other.WeekCardId)
		{
			return false;
		}
		if (Days != other.Days)
		{
			return false;
		}
		if (BuyTimeStamp != other.BuyTimeStamp)
		{
			return false;
		}
		if (EndTimeStamp != other.EndTimeStamp)
		{
			return false;
		}
		if (!weekCardContentInfos_.Equals(other.weekCardContentInfos_))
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
		if (WeekCardId != 0)
		{
			num ^= WeekCardId.GetHashCode();
		}
		if (Days != 0)
		{
			num ^= Days.GetHashCode();
		}
		if (BuyTimeStamp != 0L)
		{
			num ^= BuyTimeStamp.GetHashCode();
		}
		if (EndTimeStamp != 0L)
		{
			num ^= EndTimeStamp.GetHashCode();
		}
		num ^= ((object)weekCardContentInfos_).GetHashCode();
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
		if (WeekCardId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WeekCardId);
		}
		if (Days != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Days);
		}
		if (BuyTimeStamp != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(BuyTimeStamp);
		}
		if (EndTimeStamp != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(EndTimeStamp);
		}
		weekCardContentInfos_.WriteTo(ref output, _repeated_weekCardContentInfos_codec);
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
		if (WeekCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekCardId);
		}
		if (Days != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Days);
		}
		if (BuyTimeStamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BuyTimeStamp);
		}
		if (EndTimeStamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTimeStamp);
		}
		num += weekCardContentInfos_.CalculateSize(_repeated_weekCardContentInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeekCardInfo other)
	{
		if (other != null)
		{
			if (other.WeekCardId != 0)
			{
				WeekCardId = other.WeekCardId;
			}
			if (other.Days != 0)
			{
				Days = other.Days;
			}
			if (other.BuyTimeStamp != 0L)
			{
				BuyTimeStamp = other.BuyTimeStamp;
			}
			if (other.EndTimeStamp != 0L)
			{
				EndTimeStamp = other.EndTimeStamp;
			}
			weekCardContentInfos_.Add((IEnumerable<WeekCardContentInfo>)other.weekCardContentInfos_);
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
				WeekCardId = input.ReadInt32();
				break;
			case 16u:
				Days = input.ReadInt32();
				break;
			case 24u:
				BuyTimeStamp = input.ReadInt64();
				break;
			case 32u:
				EndTimeStamp = input.ReadInt64();
				break;
			case 42u:
				weekCardContentInfos_.AddEntriesFrom(ref input, _repeated_weekCardContentInfos_codec);
				break;
			}
		}
	}
}
