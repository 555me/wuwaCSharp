using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ExecuteQteNotify)]
public sealed class ExecuteQteNotify : IMessage<ExecuteQteNotify>, IMessage, IEquatable<ExecuteQteNotify>, IDeepCloneable<ExecuteQteNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DownEntityIdFieldNumber = 11;

	private long downEntityId_;

	public const int UpEntityIdFieldNumber = 12;

	private long upEntityId_;

	public const int QteIdFieldNumber = 4;

	private int qteId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DownEntityId
	{
		get
		{
			return downEntityId_;
		}
		set
		{
			downEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UpEntityId
	{
		get
		{
			return upEntityId_;
		}
		set
		{
			upEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QteId
	{
		get
		{
			return qteId_;
		}
		set
		{
			qteId_ = value;
		}
	}

	public static ExecuteQteNotify Create()
	{
		return new ExecuteQteNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExecuteQteNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExecuteQteNotify(ExecuteQteNotify other)
		: this()
	{
		downEntityId_ = other.downEntityId_;
		upEntityId_ = other.upEntityId_;
		qteId_ = other.qteId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExecuteQteNotify Clone()
	{
		return new ExecuteQteNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExecuteQteNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExecuteQteNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DownEntityId != other.DownEntityId)
		{
			return false;
		}
		if (UpEntityId != other.UpEntityId)
		{
			return false;
		}
		if (QteId != other.QteId)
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
		if (DownEntityId != 0L)
		{
			num ^= DownEntityId.GetHashCode();
		}
		if (UpEntityId != 0L)
		{
			num ^= UpEntityId.GetHashCode();
		}
		if (QteId != 0)
		{
			num ^= QteId.GetHashCode();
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
		if (QteId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(QteId);
		}
		if (DownEntityId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(DownEntityId);
		}
		if (UpEntityId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(UpEntityId);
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
		if (DownEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DownEntityId);
		}
		if (UpEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UpEntityId);
		}
		if (QteId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QteId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExecuteQteNotify other)
	{
		if (other != null)
		{
			if (other.DownEntityId != 0L)
			{
				DownEntityId = other.DownEntityId;
			}
			if (other.UpEntityId != 0L)
			{
				UpEntityId = other.UpEntityId;
			}
			if (other.QteId != 0)
			{
				QteId = other.QteId;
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
			case 32u:
				QteId = input.ReadInt32();
				break;
			case 88u:
				DownEntityId = input.ReadInt64();
				break;
			case 96u:
				UpEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
