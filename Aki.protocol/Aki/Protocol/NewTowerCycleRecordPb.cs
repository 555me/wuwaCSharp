using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewTowerCycleRecordPb : IMessage<NewTowerCycleRecordPb>, IMessage, IEquatable<NewTowerCycleRecordPb>, IDeepCloneable<NewTowerCycleRecordPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CycleIdFieldNumber = 1;

	private int cycleId_;

	public const int NewTowerLevelRecordPbsFieldNumber = 2;

	private static readonly FieldCodec<NewTowerLevelRecordPb> _repeated_newTowerLevelRecordPbs_codec = FieldCodec.ForMessage<NewTowerLevelRecordPb>(18u, NewTowerLevelRecordPb.Parser);

	private readonly RepeatedField<NewTowerLevelRecordPb> newTowerLevelRecordPbs_ = new RepeatedField<NewTowerLevelRecordPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CycleId
	{
		get
		{
			return cycleId_;
		}
		set
		{
			cycleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NewTowerLevelRecordPb> NewTowerLevelRecordPbs => newTowerLevelRecordPbs_;

	public static NewTowerCycleRecordPb Create()
	{
		return new NewTowerCycleRecordPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerCycleRecordPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerCycleRecordPb(NewTowerCycleRecordPb other)
		: this()
	{
		cycleId_ = other.cycleId_;
		newTowerLevelRecordPbs_ = other.newTowerLevelRecordPbs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerCycleRecordPb Clone()
	{
		return new NewTowerCycleRecordPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerCycleRecordPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerCycleRecordPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CycleId != other.CycleId)
		{
			return false;
		}
		if (!newTowerLevelRecordPbs_.Equals(other.newTowerLevelRecordPbs_))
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
		if (CycleId != 0)
		{
			num ^= CycleId.GetHashCode();
		}
		num ^= ((object)newTowerLevelRecordPbs_).GetHashCode();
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
		if (CycleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CycleId);
		}
		newTowerLevelRecordPbs_.WriteTo(ref output, _repeated_newTowerLevelRecordPbs_codec);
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
		if (CycleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CycleId);
		}
		num += newTowerLevelRecordPbs_.CalculateSize(_repeated_newTowerLevelRecordPbs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerCycleRecordPb other)
	{
		if (other != null)
		{
			if (other.CycleId != 0)
			{
				CycleId = other.CycleId;
			}
			newTowerLevelRecordPbs_.Add((IEnumerable<NewTowerLevelRecordPb>)other.newTowerLevelRecordPbs_);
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
				CycleId = input.ReadInt32();
				break;
			case 18u:
				newTowerLevelRecordPbs_.AddEntriesFrom(ref input, _repeated_newTowerLevelRecordPbs_codec);
				break;
			}
		}
	}
}
