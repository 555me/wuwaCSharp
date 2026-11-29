using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BoardGridDynamicConfigChangeNotify)]
public sealed class BoardGridDynamicConfigChangeNotify : IMessage<BoardGridDynamicConfigChangeNotify>, IMessage, IEquatable<BoardGridDynamicConfigChangeNotify>, IDeepCloneable<BoardGridDynamicConfigChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BoardEntityIdFieldNumber = 7;

	private long boardEntityId_;

	public const int ChangedConfigsFieldNumber = 13;

	private static readonly FieldCodec<BoardGridDynamicConfig> _repeated_changedConfigs_codec = FieldCodec.ForMessage<BoardGridDynamicConfig>(106u, BoardGridDynamicConfig.Parser);

	private readonly RepeatedField<BoardGridDynamicConfig> changedConfigs_ = new RepeatedField<BoardGridDynamicConfig>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BoardEntityId
	{
		get
		{
			return boardEntityId_;
		}
		set
		{
			boardEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BoardGridDynamicConfig> ChangedConfigs => changedConfigs_;

	public static BoardGridDynamicConfigChangeNotify Create()
	{
		return new BoardGridDynamicConfigChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardGridDynamicConfigChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardGridDynamicConfigChangeNotify(BoardGridDynamicConfigChangeNotify other)
		: this()
	{
		boardEntityId_ = other.boardEntityId_;
		changedConfigs_ = other.changedConfigs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardGridDynamicConfigChangeNotify Clone()
	{
		return new BoardGridDynamicConfigChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoardGridDynamicConfigChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoardGridDynamicConfigChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BoardEntityId != other.BoardEntityId)
		{
			return false;
		}
		if (!changedConfigs_.Equals(other.changedConfigs_))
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
		if (BoardEntityId != 0L)
		{
			num ^= BoardEntityId.GetHashCode();
		}
		num ^= ((object)changedConfigs_).GetHashCode();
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
		if (BoardEntityId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(BoardEntityId);
		}
		changedConfigs_.WriteTo(ref output, _repeated_changedConfigs_codec);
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
		if (BoardEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BoardEntityId);
		}
		num += changedConfigs_.CalculateSize(_repeated_changedConfigs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BoardGridDynamicConfigChangeNotify other)
	{
		if (other != null)
		{
			if (other.BoardEntityId != 0L)
			{
				BoardEntityId = other.BoardEntityId;
			}
			changedConfigs_.Add((IEnumerable<BoardGridDynamicConfig>)other.changedConfigs_);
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
			case 56u:
				BoardEntityId = input.ReadInt64();
				break;
			case 106u:
				changedConfigs_.AddEntriesFrom(ref input, _repeated_changedConfigs_codec);
				break;
			}
		}
	}
}
