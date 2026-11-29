using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneBlockSplitClientLoginPush)]
public sealed class SceneBlockSplitClientLoginPush : IMessage<SceneBlockSplitClientLoginPush>, IMessage, IEquatable<SceneBlockSplitClientLoginPush>, IDeepCloneable<SceneBlockSplitClientLoginPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DownloadBlockIdFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_downloadBlockId_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> downloadBlockId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DownloadBlockId => downloadBlockId_;

	public static SceneBlockSplitClientLoginPush Create()
	{
		return new SceneBlockSplitClientLoginPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitClientLoginPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitClientLoginPush(SceneBlockSplitClientLoginPush other)
		: this()
	{
		downloadBlockId_ = other.downloadBlockId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitClientLoginPush Clone()
	{
		return new SceneBlockSplitClientLoginPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneBlockSplitClientLoginPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneBlockSplitClientLoginPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!downloadBlockId_.Equals(other.downloadBlockId_))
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
		num ^= ((object)downloadBlockId_).GetHashCode();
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
		downloadBlockId_.WriteTo(ref output, _repeated_downloadBlockId_codec);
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
		num += downloadBlockId_.CalculateSize(_repeated_downloadBlockId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneBlockSplitClientLoginPush other)
	{
		if (other != null)
		{
			downloadBlockId_.Add((IEnumerable<int>)other.downloadBlockId_);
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
			if (num != 56 && num != 58)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				downloadBlockId_.AddEntriesFrom(ref input, _repeated_downloadBlockId_codec);
			}
		}
	}
}
