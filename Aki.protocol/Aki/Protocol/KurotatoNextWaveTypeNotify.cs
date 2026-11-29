using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoNextWaveTypeNotify)]
public sealed class KurotatoNextWaveTypeNotify : IMessage<KurotatoNextWaveTypeNotify>, IMessage, IEquatable<KurotatoNextWaveTypeNotify>, IDeepCloneable<KurotatoNextWaveTypeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NextWaveTypeFieldNumber = 13;

	private KurotatoNextWaveType nextWaveType_;

	public const int NextWaveIdFieldNumber = 6;

	private int nextWaveId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoNextWaveType NextWaveType
	{
		get
		{
			return nextWaveType_;
		}
		set
		{
			nextWaveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NextWaveId
	{
		get
		{
			return nextWaveId_;
		}
		set
		{
			nextWaveId_ = value;
		}
	}

	public static KurotatoNextWaveTypeNotify Create()
	{
		return new KurotatoNextWaveTypeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoNextWaveTypeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoNextWaveTypeNotify(KurotatoNextWaveTypeNotify other)
		: this()
	{
		nextWaveType_ = other.nextWaveType_;
		nextWaveId_ = other.nextWaveId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoNextWaveTypeNotify Clone()
	{
		return new KurotatoNextWaveTypeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoNextWaveTypeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoNextWaveTypeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NextWaveType != other.NextWaveType)
		{
			return false;
		}
		if (NextWaveId != other.NextWaveId)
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
		if (NextWaveType != KurotatoNextWaveType.Default)
		{
			num ^= NextWaveType.GetHashCode();
		}
		if (NextWaveId != 0)
		{
			num ^= NextWaveId.GetHashCode();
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
		if (NextWaveId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(NextWaveId);
		}
		if (NextWaveType != KurotatoNextWaveType.Default)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)NextWaveType);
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
		if (NextWaveType != KurotatoNextWaveType.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NextWaveType);
		}
		if (NextWaveId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextWaveId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoNextWaveTypeNotify other)
	{
		if (other != null)
		{
			if (other.NextWaveType != KurotatoNextWaveType.Default)
			{
				NextWaveType = other.NextWaveType;
			}
			if (other.NextWaveId != 0)
			{
				NextWaveId = other.NextWaveId;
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
			case 48u:
				NextWaveId = input.ReadInt32();
				break;
			case 104u:
				NextWaveType = (KurotatoNextWaveType)input.ReadEnum();
				break;
			}
		}
	}
}
