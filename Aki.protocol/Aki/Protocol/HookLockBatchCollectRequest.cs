using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HookLockBatchCollectRequest)]
public sealed class HookLockBatchCollectRequest : IMessage<HookLockBatchCollectRequest>, IMessage, IEquatable<HookLockBatchCollectRequest>, IDeepCloneable<HookLockBatchCollectRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 8;

	private int instId_;

	public const int EntityIdFieldNumber = 15;

	private long entityId_;

	public const int BatchIdsFieldNumber = 14;

	private static readonly FieldCodec<long> _repeated_batchIds_codec = FieldCodec.ForInt64(114u);

	private readonly RepeatedField<long> batchIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> BatchIds => batchIds_;

	public static HookLockBatchCollectRequest Create()
	{
		return new HookLockBatchCollectRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HookLockBatchCollectRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HookLockBatchCollectRequest(HookLockBatchCollectRequest other)
		: this()
	{
		instId_ = other.instId_;
		entityId_ = other.entityId_;
		batchIds_ = other.batchIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HookLockBatchCollectRequest Clone()
	{
		return new HookLockBatchCollectRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HookLockBatchCollectRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HookLockBatchCollectRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (!batchIds_.Equals(other.batchIds_))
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		num ^= ((object)batchIds_).GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(InstId);
		}
		batchIds_.WriteTo(ref output, _repeated_batchIds_codec);
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(EntityId);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		num += batchIds_.CalculateSize(_repeated_batchIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HookLockBatchCollectRequest other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			batchIds_.Add((IEnumerable<long>)other.batchIds_);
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
			case 64u:
				InstId = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				batchIds_.AddEntriesFrom(ref input, _repeated_batchIds_codec);
				break;
			case 120u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
