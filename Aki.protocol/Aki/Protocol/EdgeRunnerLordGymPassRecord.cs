using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EdgeRunnerLordGymPassRecord : IMessage<EdgeRunnerLordGymPassRecord>, IMessage, IEquatable<EdgeRunnerLordGymPassRecord>, IDeepCloneable<EdgeRunnerLordGymPassRecord>, IBufferMessage
{
	private static readonly MessageParser<EdgeRunnerLordGymPassRecord> _parser = new MessageParser<EdgeRunnerLordGymPassRecord>((Func<EdgeRunnerLordGymPassRecord>)(() => new EdgeRunnerLordGymPassRecord()));

	private UnknownFieldSet _unknownFields;

	public const int LoadGymIdFieldNumber = 1;

	private int loadGymId_;

	public const int PassTimeFieldNumber = 2;

	private int passTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EdgeRunnerLordGymPassRecord> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LoadGymId
	{
		get
		{
			return loadGymId_;
		}
		set
		{
			loadGymId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PassTime
	{
		get
		{
			return passTime_;
		}
		set
		{
			passTime_ = value;
		}
	}

	public static EdgeRunnerLordGymPassRecord Create()
	{
		return new EdgeRunnerLordGymPassRecord();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerLordGymPassRecord()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerLordGymPassRecord(EdgeRunnerLordGymPassRecord other)
		: this()
	{
		loadGymId_ = other.loadGymId_;
		passTime_ = other.passTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerLordGymPassRecord Clone()
	{
		return new EdgeRunnerLordGymPassRecord(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EdgeRunnerLordGymPassRecord);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EdgeRunnerLordGymPassRecord other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LoadGymId != other.LoadGymId)
		{
			return false;
		}
		if (PassTime != other.PassTime)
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
		if (LoadGymId != 0)
		{
			num ^= LoadGymId.GetHashCode();
		}
		if (PassTime != 0)
		{
			num ^= PassTime.GetHashCode();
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
		if (LoadGymId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LoadGymId);
		}
		if (PassTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PassTime);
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
		if (LoadGymId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoadGymId);
		}
		if (PassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EdgeRunnerLordGymPassRecord other)
	{
		if (other != null)
		{
			if (other.LoadGymId != 0)
			{
				LoadGymId = other.LoadGymId;
			}
			if (other.PassTime != 0)
			{
				PassTime = other.PassTime;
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
				LoadGymId = input.ReadInt32();
				break;
			case 16u:
				PassTime = input.ReadInt32();
				break;
			}
		}
	}
}
