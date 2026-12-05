using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoMonopolyBoardRecordPb : IMessage<DangoMonopolyBoardRecordPb>, IMessage, IEquatable<DangoMonopolyBoardRecordPb>, IDeepCloneable<DangoMonopolyBoardRecordPb>, IBufferMessage
{
	private static readonly MessageParser<DangoMonopolyBoardRecordPb> _parser = new MessageParser<DangoMonopolyBoardRecordPb>((Func<DangoMonopolyBoardRecordPb>)(() => new DangoMonopolyBoardRecordPb()));

	private UnknownFieldSet _unknownFields;

	public const int PropertyIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_propertyIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> propertyIds_ = new RepeatedField<int>();

	public const int DiceTimesFieldNumber = 2;

	private int diceTimes_;

	public const int PropertyTriggerTimesFieldNumber = 3;

	private static readonly Codec<int, int> _map_propertyTriggerTimes_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<int, int> propertyTriggerTimes_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoMonopolyBoardRecordPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PropertyIds => propertyIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DiceTimes
	{
		get
		{
			return diceTimes_;
		}
		set
		{
			diceTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> PropertyTriggerTimes => propertyTriggerTimes_;

	public static DangoMonopolyBoardRecordPb Create()
	{
		return new DangoMonopolyBoardRecordPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyBoardRecordPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyBoardRecordPb(DangoMonopolyBoardRecordPb other)
		: this()
	{
		propertyIds_ = other.propertyIds_.Clone();
		diceTimes_ = other.diceTimes_;
		propertyTriggerTimes_ = other.propertyTriggerTimes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyBoardRecordPb Clone()
	{
		return new DangoMonopolyBoardRecordPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoMonopolyBoardRecordPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoMonopolyBoardRecordPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!propertyIds_.Equals(other.propertyIds_))
		{
			return false;
		}
		if (DiceTimes != other.DiceTimes)
		{
			return false;
		}
		if (!PropertyTriggerTimes.Equals(other.PropertyTriggerTimes))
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
		num ^= ((object)propertyIds_).GetHashCode();
		if (DiceTimes != 0)
		{
			num ^= DiceTimes.GetHashCode();
		}
		num ^= ((object)PropertyTriggerTimes).GetHashCode();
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
		propertyIds_.WriteTo(ref output, _repeated_propertyIds_codec);
		if (DiceTimes != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DiceTimes);
		}
		propertyTriggerTimes_.WriteTo(ref output, _map_propertyTriggerTimes_codec);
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
		num += propertyIds_.CalculateSize(_repeated_propertyIds_codec);
		if (DiceTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiceTimes);
		}
		num += propertyTriggerTimes_.CalculateSize(_map_propertyTriggerTimes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoMonopolyBoardRecordPb other)
	{
		if (other != null)
		{
			propertyIds_.Add((IEnumerable<int>)other.propertyIds_);
			if (other.DiceTimes != 0)
			{
				DiceTimes = other.DiceTimes;
			}
			propertyTriggerTimes_.MergeFrom((IDictionary<int, int>)other.propertyTriggerTimes_);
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
			case 10u:
				propertyIds_.AddEntriesFrom(ref input, _repeated_propertyIds_codec);
				break;
			case 16u:
				DiceTimes = input.ReadInt32();
				break;
			case 26u:
				propertyTriggerTimes_.AddEntriesFrom(ref input, _map_propertyTriggerTimes_codec);
				break;
			}
		}
	}
}
