using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EndlessBattleRecord : IMessage<EndlessBattleRecord>, IMessage, IEquatable<EndlessBattleRecord>, IDeepCloneable<EndlessBattleRecord>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int FirstRecordFieldNumber = 2;

	private HalfEndlessBattleRecord firstRecord_;

	public const int SecondRecordFieldNumber = 3;

	private HalfEndlessBattleRecord secondRecord_;

	public const int SaveTimeFieldNumber = 4;

	private long saveTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HalfEndlessBattleRecord FirstRecord
	{
		get
		{
			return firstRecord_;
		}
		set
		{
			firstRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HalfEndlessBattleRecord SecondRecord
	{
		get
		{
			return secondRecord_;
		}
		set
		{
			secondRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SaveTime
	{
		get
		{
			return saveTime_;
		}
		set
		{
			saveTime_ = value;
		}
	}

	public static EndlessBattleRecord Create()
	{
		return new EndlessBattleRecord();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndlessBattleRecord()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndlessBattleRecord(EndlessBattleRecord other)
		: this()
	{
		id_ = other.id_;
		firstRecord_ = ((other.firstRecord_ != null) ? other.firstRecord_.Clone() : null);
		secondRecord_ = ((other.secondRecord_ != null) ? other.secondRecord_.Clone() : null);
		saveTime_ = other.saveTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndlessBattleRecord Clone()
	{
		return new EndlessBattleRecord(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EndlessBattleRecord);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EndlessBattleRecord other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (!object.Equals(FirstRecord, other.FirstRecord))
		{
			return false;
		}
		if (!object.Equals(SecondRecord, other.SecondRecord))
		{
			return false;
		}
		if (SaveTime != other.SaveTime)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (firstRecord_ != null)
		{
			num ^= FirstRecord.GetHashCode();
		}
		if (secondRecord_ != null)
		{
			num ^= SecondRecord.GetHashCode();
		}
		if (SaveTime != 0L)
		{
			num ^= SaveTime.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (firstRecord_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)FirstRecord);
		}
		if (secondRecord_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)SecondRecord);
		}
		if (SaveTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(SaveTime);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (firstRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FirstRecord);
		}
		if (secondRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SecondRecord);
		}
		if (SaveTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SaveTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EndlessBattleRecord other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.firstRecord_ != null)
		{
			if (firstRecord_ == null)
			{
				FirstRecord = new HalfEndlessBattleRecord();
			}
			FirstRecord.MergeFrom(other.FirstRecord);
		}
		if (other.secondRecord_ != null)
		{
			if (secondRecord_ == null)
			{
				SecondRecord = new HalfEndlessBattleRecord();
			}
			SecondRecord.MergeFrom(other.SecondRecord);
		}
		if (other.SaveTime != 0L)
		{
			SaveTime = other.SaveTime;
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
				Id = input.ReadInt32();
				break;
			case 18u:
				if (firstRecord_ == null)
				{
					FirstRecord = new HalfEndlessBattleRecord();
				}
				input.ReadMessage((IMessage)(object)FirstRecord);
				break;
			case 26u:
				if (secondRecord_ == null)
				{
					SecondRecord = new HalfEndlessBattleRecord();
				}
				input.ReadMessage((IMessage)(object)SecondRecord);
				break;
			case 32u:
				SaveTime = input.ReadInt64();
				break;
			}
		}
	}
}
