using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SheriffZoneInfo : IMessage<SheriffZoneInfo>, IMessage, IEquatable<SheriffZoneInfo>, IDeepCloneable<SheriffZoneInfo>, IBufferMessage
{
	private static readonly MessageParser<SheriffZoneInfo> _parser = new MessageParser<SheriffZoneInfo>((Func<SheriffZoneInfo>)(() => new SheriffZoneInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ZoneIdFieldNumber = 1;

	private int zoneId_;

	public const int AnomalyInfosFieldNumber = 2;

	private static readonly FieldCodec<SheriffAnomalyInfo> _repeated_anomalyInfos_codec = FieldCodec.ForMessage<SheriffAnomalyInfo>(18u, SheriffAnomalyInfo.Parser);

	private readonly RepeatedField<SheriffAnomalyInfo> anomalyInfos_ = new RepeatedField<SheriffAnomalyInfo>();

	public const int CriminalInfosFieldNumber = 3;

	private static readonly FieldCodec<SheriffCriminalInfo> _repeated_criminalInfos_codec = FieldCodec.ForMessage<SheriffCriminalInfo>(26u, SheriffCriminalInfo.Parser);

	private readonly RepeatedField<SheriffCriminalInfo> criminalInfos_ = new RepeatedField<SheriffCriminalInfo>();

	public const int ItemCountFieldNumber = 4;

	private long itemCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SheriffZoneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ZoneId
	{
		get
		{
			return zoneId_;
		}
		set
		{
			zoneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SheriffAnomalyInfo> AnomalyInfos => anomalyInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SheriffCriminalInfo> CriminalInfos => criminalInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ItemCount
	{
		get
		{
			return itemCount_;
		}
		set
		{
			itemCount_ = value;
		}
	}

	public static SheriffZoneInfo Create()
	{
		return new SheriffZoneInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffZoneInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffZoneInfo(SheriffZoneInfo other)
		: this()
	{
		zoneId_ = other.zoneId_;
		anomalyInfos_ = other.anomalyInfos_.Clone();
		criminalInfos_ = other.criminalInfos_.Clone();
		itemCount_ = other.itemCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffZoneInfo Clone()
	{
		return new SheriffZoneInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SheriffZoneInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SheriffZoneInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ZoneId != other.ZoneId)
		{
			return false;
		}
		if (!anomalyInfos_.Equals(other.anomalyInfos_))
		{
			return false;
		}
		if (!criminalInfos_.Equals(other.criminalInfos_))
		{
			return false;
		}
		if (ItemCount != other.ItemCount)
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
		if (ZoneId != 0)
		{
			num ^= ZoneId.GetHashCode();
		}
		num ^= ((object)anomalyInfos_).GetHashCode();
		num ^= ((object)criminalInfos_).GetHashCode();
		if (ItemCount != 0L)
		{
			num ^= ItemCount.GetHashCode();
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
		if (ZoneId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ZoneId);
		}
		anomalyInfos_.WriteTo(ref output, _repeated_anomalyInfos_codec);
		criminalInfos_.WriteTo(ref output, _repeated_criminalInfos_codec);
		if (ItemCount != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(ItemCount);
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
		if (ZoneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ZoneId);
		}
		num += anomalyInfos_.CalculateSize(_repeated_anomalyInfos_codec);
		num += criminalInfos_.CalculateSize(_repeated_criminalInfos_codec);
		if (ItemCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ItemCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SheriffZoneInfo other)
	{
		if (other != null)
		{
			if (other.ZoneId != 0)
			{
				ZoneId = other.ZoneId;
			}
			anomalyInfos_.Add((IEnumerable<SheriffAnomalyInfo>)other.anomalyInfos_);
			criminalInfos_.Add((IEnumerable<SheriffCriminalInfo>)other.criminalInfos_);
			if (other.ItemCount != 0L)
			{
				ItemCount = other.ItemCount;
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
				ZoneId = input.ReadInt32();
				break;
			case 18u:
				anomalyInfos_.AddEntriesFrom(ref input, _repeated_anomalyInfos_codec);
				break;
			case 26u:
				criminalInfos_.AddEntriesFrom(ref input, _repeated_criminalInfos_codec);
				break;
			case 32u:
				ItemCount = input.ReadInt64();
				break;
			}
		}
	}
}
