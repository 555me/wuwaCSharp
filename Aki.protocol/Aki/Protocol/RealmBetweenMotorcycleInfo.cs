using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RealmBetweenMotorcycleInfo : IMessage<RealmBetweenMotorcycleInfo>, IMessage, IEquatable<RealmBetweenMotorcycleInfo>, IDeepCloneable<RealmBetweenMotorcycleInfo>, IBufferMessage
{
	private static readonly MessageParser<RealmBetweenMotorcycleInfo> _parser = new MessageParser<RealmBetweenMotorcycleInfo>((Func<RealmBetweenMotorcycleInfo>)(() => new RealmBetweenMotorcycleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int MotorcyclePlayIdFieldNumber = 1;

	private int motorcyclePlayId_;

	public const int HistorySoarScoreFieldNumber = 2;

	private int historySoarScore_;

	public const int ReceiveIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_receiveIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> receiveIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RealmBetweenMotorcycleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MotorcyclePlayId
	{
		get
		{
			return motorcyclePlayId_;
		}
		set
		{
			motorcyclePlayId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HistorySoarScore
	{
		get
		{
			return historySoarScore_;
		}
		set
		{
			historySoarScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ReceiveIds => receiveIds_;

	public static RealmBetweenMotorcycleInfo Create()
	{
		return new RealmBetweenMotorcycleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RealmBetweenMotorcycleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RealmBetweenMotorcycleInfo(RealmBetweenMotorcycleInfo other)
		: this()
	{
		motorcyclePlayId_ = other.motorcyclePlayId_;
		historySoarScore_ = other.historySoarScore_;
		receiveIds_ = other.receiveIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RealmBetweenMotorcycleInfo Clone()
	{
		return new RealmBetweenMotorcycleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RealmBetweenMotorcycleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RealmBetweenMotorcycleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MotorcyclePlayId != other.MotorcyclePlayId)
		{
			return false;
		}
		if (HistorySoarScore != other.HistorySoarScore)
		{
			return false;
		}
		if (!receiveIds_.Equals(other.receiveIds_))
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
		if (MotorcyclePlayId != 0)
		{
			num ^= MotorcyclePlayId.GetHashCode();
		}
		if (HistorySoarScore != 0)
		{
			num ^= HistorySoarScore.GetHashCode();
		}
		num ^= ((object)receiveIds_).GetHashCode();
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
		if (MotorcyclePlayId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MotorcyclePlayId);
		}
		if (HistorySoarScore != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HistorySoarScore);
		}
		receiveIds_.WriteTo(ref output, _repeated_receiveIds_codec);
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
		if (MotorcyclePlayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MotorcyclePlayId);
		}
		if (HistorySoarScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HistorySoarScore);
		}
		num += receiveIds_.CalculateSize(_repeated_receiveIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RealmBetweenMotorcycleInfo other)
	{
		if (other != null)
		{
			if (other.MotorcyclePlayId != 0)
			{
				MotorcyclePlayId = other.MotorcyclePlayId;
			}
			if (other.HistorySoarScore != 0)
			{
				HistorySoarScore = other.HistorySoarScore;
			}
			receiveIds_.Add((IEnumerable<int>)other.receiveIds_);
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
				MotorcyclePlayId = input.ReadInt32();
				break;
			case 16u:
				HistorySoarScore = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				receiveIds_.AddEntriesFrom(ref input, _repeated_receiveIds_codec);
				break;
			}
		}
	}
}
