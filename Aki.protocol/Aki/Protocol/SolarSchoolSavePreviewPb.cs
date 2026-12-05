using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolSavePreviewPb : IMessage<SolarSchoolSavePreviewPb>, IMessage, IEquatable<SolarSchoolSavePreviewPb>, IDeepCloneable<SolarSchoolSavePreviewPb>, IBufferMessage
{
	private static readonly MessageParser<SolarSchoolSavePreviewPb> _parser = new MessageParser<SolarSchoolSavePreviewPb>((Func<SolarSchoolSavePreviewPb>)(() => new SolarSchoolSavePreviewPb()));

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int slotId_;

	public const int CycleCountFieldNumber = 2;

	private int cycleCount_;

	public const int AttrFieldNumber = 3;

	private static readonly FieldCodec<SolarSchoolAttrPb> _repeated_attr_codec = FieldCodec.ForMessage<SolarSchoolAttrPb>(26u, SolarSchoolAttrPb.Parser);

	private readonly RepeatedField<SolarSchoolAttrPb> attr_ = new RepeatedField<SolarSchoolAttrPb>();

	public const int GameDayFieldNumber = 4;

	private int gameDay_;

	public const int LastSaveTimeFieldNumber = 5;

	private long lastSaveTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SolarSchoolSavePreviewPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotId
	{
		get
		{
			return slotId_;
		}
		set
		{
			slotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CycleCount
	{
		get
		{
			return cycleCount_;
		}
		set
		{
			cycleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolAttrPb> Attr => attr_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GameDay
	{
		get
		{
			return gameDay_;
		}
		set
		{
			gameDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LastSaveTime
	{
		get
		{
			return lastSaveTime_;
		}
		set
		{
			lastSaveTime_ = value;
		}
	}

	public static SolarSchoolSavePreviewPb Create()
	{
		return new SolarSchoolSavePreviewPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSavePreviewPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSavePreviewPb(SolarSchoolSavePreviewPb other)
		: this()
	{
		slotId_ = other.slotId_;
		cycleCount_ = other.cycleCount_;
		attr_ = other.attr_.Clone();
		gameDay_ = other.gameDay_;
		lastSaveTime_ = other.lastSaveTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSavePreviewPb Clone()
	{
		return new SolarSchoolSavePreviewPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolSavePreviewPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolSavePreviewPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SlotId != other.SlotId)
		{
			return false;
		}
		if (CycleCount != other.CycleCount)
		{
			return false;
		}
		if (!attr_.Equals(other.attr_))
		{
			return false;
		}
		if (GameDay != other.GameDay)
		{
			return false;
		}
		if (LastSaveTime != other.LastSaveTime)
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
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (CycleCount != 0)
		{
			num ^= CycleCount.GetHashCode();
		}
		num ^= ((object)attr_).GetHashCode();
		if (GameDay != 0)
		{
			num ^= GameDay.GetHashCode();
		}
		if (LastSaveTime != 0L)
		{
			num ^= LastSaveTime.GetHashCode();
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
		if (SlotId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SlotId);
		}
		if (CycleCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CycleCount);
		}
		attr_.WriteTo(ref output, _repeated_attr_codec);
		if (GameDay != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(GameDay);
		}
		if (LastSaveTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(LastSaveTime);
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (CycleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CycleCount);
		}
		num += attr_.CalculateSize(_repeated_attr_codec);
		if (GameDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameDay);
		}
		if (LastSaveTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastSaveTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolSavePreviewPb other)
	{
		if (other != null)
		{
			if (other.SlotId != 0)
			{
				SlotId = other.SlotId;
			}
			if (other.CycleCount != 0)
			{
				CycleCount = other.CycleCount;
			}
			attr_.Add((IEnumerable<SolarSchoolAttrPb>)other.attr_);
			if (other.GameDay != 0)
			{
				GameDay = other.GameDay;
			}
			if (other.LastSaveTime != 0L)
			{
				LastSaveTime = other.LastSaveTime;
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
				SlotId = input.ReadInt32();
				break;
			case 16u:
				CycleCount = input.ReadInt32();
				break;
			case 26u:
				attr_.AddEntriesFrom(ref input, _repeated_attr_codec);
				break;
			case 32u:
				GameDay = input.ReadInt32();
				break;
			case 40u:
				LastSaveTime = input.ReadInt64();
				break;
			}
		}
	}
}
