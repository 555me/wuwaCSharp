using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GatherTaskSubmitInfo : IMessage<GatherTaskSubmitInfo>, IMessage, IEquatable<GatherTaskSubmitInfo>, IDeepCloneable<GatherTaskSubmitInfo>, IBufferMessage
{
	private static readonly MessageParser<GatherTaskSubmitInfo> _parser = new MessageParser<GatherTaskSubmitInfo>((Func<GatherTaskSubmitInfo>)(() => new GatherTaskSubmitInfo()));

	private UnknownFieldSet _unknownFields;

	public const int TaskIdFieldNumber = 1;

	private int taskId_;

	public const int GatherItemInfosFieldNumber = 2;

	private static readonly FieldCodec<GatherItemInfo> _repeated_gatherItemInfos_codec = FieldCodec.ForMessage<GatherItemInfo>(18u, GatherItemInfo.Parser);

	private readonly RepeatedField<GatherItemInfo> gatherItemInfos_ = new RepeatedField<GatherItemInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GatherTaskSubmitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TaskId
	{
		get
		{
			return taskId_;
		}
		set
		{
			taskId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GatherItemInfo> GatherItemInfos => gatherItemInfos_;

	public static GatherTaskSubmitInfo Create()
	{
		return new GatherTaskSubmitInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GatherTaskSubmitInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GatherTaskSubmitInfo(GatherTaskSubmitInfo other)
		: this()
	{
		taskId_ = other.taskId_;
		gatherItemInfos_ = other.gatherItemInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GatherTaskSubmitInfo Clone()
	{
		return new GatherTaskSubmitInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GatherTaskSubmitInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GatherTaskSubmitInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TaskId != other.TaskId)
		{
			return false;
		}
		if (!gatherItemInfos_.Equals(other.gatherItemInfos_))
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
		if (TaskId != 0)
		{
			num ^= TaskId.GetHashCode();
		}
		num ^= ((object)gatherItemInfos_).GetHashCode();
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
		if (TaskId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TaskId);
		}
		gatherItemInfos_.WriteTo(ref output, _repeated_gatherItemInfos_codec);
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
		if (TaskId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TaskId);
		}
		num += gatherItemInfos_.CalculateSize(_repeated_gatherItemInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GatherTaskSubmitInfo other)
	{
		if (other != null)
		{
			if (other.TaskId != 0)
			{
				TaskId = other.TaskId;
			}
			gatherItemInfos_.Add((IEnumerable<GatherItemInfo>)other.gatherItemInfos_);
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
				TaskId = input.ReadInt32();
				break;
			case 18u:
				gatherItemInfos_.AddEntriesFrom(ref input, _repeated_gatherItemInfos_codec);
				break;
			}
		}
	}
}
