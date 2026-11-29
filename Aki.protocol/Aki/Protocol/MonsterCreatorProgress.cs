using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MonsterCreatorProgress : IMessage<MonsterCreatorProgress>, IMessage, IEquatable<MonsterCreatorProgress>, IDeepCloneable<MonsterCreatorProgress>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SlotsFieldNumber = 1;

	private static readonly FieldCodec<MonsterCreatorProgressSlot> _repeated_slots_codec = FieldCodec.ForMessage<MonsterCreatorProgressSlot>(10u, MonsterCreatorProgressSlot.Parser);

	private readonly RepeatedField<MonsterCreatorProgressSlot> slots_ = new RepeatedField<MonsterCreatorProgressSlot>();

	public const int TotalNumFieldNumber = 2;

	private int totalNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MonsterCreatorProgressSlot> Slots => slots_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalNum
	{
		get
		{
			return totalNum_;
		}
		set
		{
			totalNum_ = value;
		}
	}

	public static MonsterCreatorProgress Create()
	{
		return new MonsterCreatorProgress();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterCreatorProgress()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterCreatorProgress(MonsterCreatorProgress other)
		: this()
	{
		slots_ = other.slots_.Clone();
		totalNum_ = other.totalNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterCreatorProgress Clone()
	{
		return new MonsterCreatorProgress(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MonsterCreatorProgress);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MonsterCreatorProgress other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!slots_.Equals(other.slots_))
		{
			return false;
		}
		if (TotalNum != other.TotalNum)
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
		num ^= ((object)slots_).GetHashCode();
		if (TotalNum != 0)
		{
			num ^= TotalNum.GetHashCode();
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
		slots_.WriteTo(ref output, _repeated_slots_codec);
		if (TotalNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TotalNum);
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
		num += slots_.CalculateSize(_repeated_slots_codec);
		if (TotalNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MonsterCreatorProgress other)
	{
		if (other != null)
		{
			slots_.Add((IEnumerable<MonsterCreatorProgressSlot>)other.slots_);
			if (other.TotalNum != 0)
			{
				TotalNum = other.TotalNum;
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
			case 10u:
				slots_.AddEntriesFrom(ref input, _repeated_slots_codec);
				break;
			case 16u:
				TotalNum = input.ReadInt32();
				break;
			}
		}
	}
}
