using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolWeekSchedulePb : IMessage<SolarSchoolWeekSchedulePb>, IMessage, IEquatable<SolarSchoolWeekSchedulePb>, IDeepCloneable<SolarSchoolWeekSchedulePb>, IBufferMessage
{
	private static readonly MessageParser<SolarSchoolWeekSchedulePb> _parser = new MessageParser<SolarSchoolWeekSchedulePb>((Func<SolarSchoolWeekSchedulePb>)(() => new SolarSchoolWeekSchedulePb()));

	private UnknownFieldSet _unknownFields;

	public const int CellFieldNumber = 1;

	private static readonly FieldCodec<SolarSchoolSlotCellPb> _repeated_cell_codec = FieldCodec.ForMessage<SolarSchoolSlotCellPb>(10u, SolarSchoolSlotCellPb.Parser);

	private readonly RepeatedField<SolarSchoolSlotCellPb> cell_ = new RepeatedField<SolarSchoolSlotCellPb>();

	public const int InstanceIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_instanceId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> instanceId_ = new RepeatedField<int>();

	public const int SkippedWeekdayFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_skippedWeekday_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> skippedWeekday_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SolarSchoolWeekSchedulePb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolSlotCellPb> Cell => cell_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> InstanceId => instanceId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkippedWeekday => skippedWeekday_;

	public static SolarSchoolWeekSchedulePb Create()
	{
		return new SolarSchoolWeekSchedulePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolWeekSchedulePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolWeekSchedulePb(SolarSchoolWeekSchedulePb other)
		: this()
	{
		cell_ = other.cell_.Clone();
		instanceId_ = other.instanceId_.Clone();
		skippedWeekday_ = other.skippedWeekday_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolWeekSchedulePb Clone()
	{
		return new SolarSchoolWeekSchedulePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolWeekSchedulePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolWeekSchedulePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!cell_.Equals(other.cell_))
		{
			return false;
		}
		if (!instanceId_.Equals(other.instanceId_))
		{
			return false;
		}
		if (!skippedWeekday_.Equals(other.skippedWeekday_))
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
		num ^= ((object)cell_).GetHashCode();
		num ^= ((object)instanceId_).GetHashCode();
		num ^= ((object)skippedWeekday_).GetHashCode();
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
		cell_.WriteTo(ref output, _repeated_cell_codec);
		instanceId_.WriteTo(ref output, _repeated_instanceId_codec);
		skippedWeekday_.WriteTo(ref output, _repeated_skippedWeekday_codec);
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
		num += cell_.CalculateSize(_repeated_cell_codec);
		num += instanceId_.CalculateSize(_repeated_instanceId_codec);
		num += skippedWeekday_.CalculateSize(_repeated_skippedWeekday_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolWeekSchedulePb other)
	{
		if (other != null)
		{
			cell_.Add((IEnumerable<SolarSchoolSlotCellPb>)other.cell_);
			instanceId_.Add((IEnumerable<int>)other.instanceId_);
			skippedWeekday_.Add((IEnumerable<int>)other.skippedWeekday_);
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
			case 10u:
				cell_.AddEntriesFrom(ref input, _repeated_cell_codec);
				break;
			case 16u:
			case 18u:
				instanceId_.AddEntriesFrom(ref input, _repeated_instanceId_codec);
				break;
			case 24u:
			case 26u:
				skippedWeekday_.AddEntriesFrom(ref input, _repeated_skippedWeekday_codec);
				break;
			}
		}
	}
}
