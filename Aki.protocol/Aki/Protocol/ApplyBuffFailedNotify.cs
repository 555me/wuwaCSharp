using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Aki.Protocol.BattleDefine;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ApplyBuffFailedNotify)]
public sealed class ApplyBuffFailedNotify : IMessage<ApplyBuffFailedNotify>, IMessage, IEquatable<ApplyBuffFailedNotify>, IDeepCloneable<ApplyBuffFailedNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BuffIdFieldNumber = 13;

	private long buffId_;

	public const int StackCountFieldNumber = 7;

	private int stackCount_;

	public const int InstigatorIdFieldNumber = 10;

	private long instigatorId_;

	public const int TransferContextIdFieldNumber = 2;

	private TransferContextId transferContextId_;

	public const int SourceStackKeyFieldNumber = 4;

	private long sourceStackKey_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BuffId
	{
		get
		{
			return buffId_;
		}
		set
		{
			buffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StackCount
	{
		get
		{
			return stackCount_;
		}
		set
		{
			stackCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InstigatorId
	{
		get
		{
			return instigatorId_;
		}
		set
		{
			instigatorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransferContextId TransferContextId
	{
		get
		{
			return transferContextId_;
		}
		set
		{
			transferContextId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SourceStackKey
	{
		get
		{
			return sourceStackKey_;
		}
		set
		{
			sourceStackKey_ = value;
		}
	}

	public static ApplyBuffFailedNotify Create()
	{
		return new ApplyBuffFailedNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyBuffFailedNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyBuffFailedNotify(ApplyBuffFailedNotify other)
		: this()
	{
		buffId_ = other.buffId_;
		stackCount_ = other.stackCount_;
		instigatorId_ = other.instigatorId_;
		transferContextId_ = ((other.transferContextId_ != null) ? other.transferContextId_.Clone() : null);
		sourceStackKey_ = other.sourceStackKey_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyBuffFailedNotify Clone()
	{
		return new ApplyBuffFailedNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ApplyBuffFailedNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ApplyBuffFailedNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuffId != other.BuffId)
		{
			return false;
		}
		if (StackCount != other.StackCount)
		{
			return false;
		}
		if (InstigatorId != other.InstigatorId)
		{
			return false;
		}
		if (!object.Equals(TransferContextId, other.TransferContextId))
		{
			return false;
		}
		if (SourceStackKey != other.SourceStackKey)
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
		if (BuffId != 0L)
		{
			num ^= BuffId.GetHashCode();
		}
		if (StackCount != 0)
		{
			num ^= StackCount.GetHashCode();
		}
		if (InstigatorId != 0L)
		{
			num ^= InstigatorId.GetHashCode();
		}
		if (transferContextId_ != null)
		{
			num ^= TransferContextId.GetHashCode();
		}
		if (SourceStackKey != 0L)
		{
			num ^= SourceStackKey.GetHashCode();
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
		if (transferContextId_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)TransferContextId);
		}
		if (SourceStackKey != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(SourceStackKey);
		}
		if (StackCount != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(StackCount);
		}
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(InstigatorId);
		}
		if (BuffId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(BuffId);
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
		if (BuffId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BuffId);
		}
		if (StackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackCount);
		}
		if (InstigatorId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstigatorId);
		}
		if (transferContextId_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransferContextId);
		}
		if (SourceStackKey != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SourceStackKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ApplyBuffFailedNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.BuffId != 0L)
		{
			BuffId = other.BuffId;
		}
		if (other.StackCount != 0)
		{
			StackCount = other.StackCount;
		}
		if (other.InstigatorId != 0L)
		{
			InstigatorId = other.InstigatorId;
		}
		if (other.transferContextId_ != null)
		{
			if (transferContextId_ == null)
			{
				TransferContextId = new TransferContextId();
			}
			TransferContextId.MergeFrom(other.TransferContextId);
		}
		if (other.SourceStackKey != 0L)
		{
			SourceStackKey = other.SourceStackKey;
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
			case 18u:
				if (transferContextId_ == null)
				{
					TransferContextId = new TransferContextId();
				}
				input.ReadMessage((IMessage)(object)TransferContextId);
				break;
			case 32u:
				SourceStackKey = input.ReadInt64();
				break;
			case 56u:
				StackCount = input.ReadInt32();
				break;
			case 80u:
				InstigatorId = input.ReadInt64();
				break;
			case 104u:
				BuffId = input.ReadInt64();
				break;
			}
		}
	}
}
