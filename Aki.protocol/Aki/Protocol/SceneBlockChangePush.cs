using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneBlockChangePush)]
public sealed class SceneBlockChangePush : IMessage<SceneBlockChangePush>, IMessage, IEquatable<SceneBlockChangePush>, IDeepCloneable<SceneBlockChangePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DownloadBlockIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_downloadBlockId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> downloadBlockId_ = new RepeatedField<int>();

	public const int DeleteBlockIdFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_deleteBlockId_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> deleteBlockId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DownloadBlockId => downloadBlockId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DeleteBlockId => deleteBlockId_;

	public static SceneBlockChangePush Create()
	{
		return new SceneBlockChangePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockChangePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockChangePush(SceneBlockChangePush other)
		: this()
	{
		downloadBlockId_ = other.downloadBlockId_.Clone();
		deleteBlockId_ = other.deleteBlockId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockChangePush Clone()
	{
		return new SceneBlockChangePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneBlockChangePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneBlockChangePush other)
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
		if (!deleteBlockId_.Equals(other.deleteBlockId_))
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
		num ^= ((object)deleteBlockId_).GetHashCode();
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
		deleteBlockId_.WriteTo(ref output, _repeated_deleteBlockId_codec);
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
		num += deleteBlockId_.CalculateSize(_repeated_deleteBlockId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneBlockChangePush other)
	{
		if (other != null)
		{
			downloadBlockId_.Add((IEnumerable<int>)other.downloadBlockId_);
			deleteBlockId_.Add((IEnumerable<int>)other.deleteBlockId_);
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
			case 16u:
			case 18u:
				downloadBlockId_.AddEntriesFrom(ref input, _repeated_downloadBlockId_codec);
				break;
			case 80u:
			case 82u:
				deleteBlockId_.AddEntriesFrom(ref input, _repeated_deleteBlockId_codec);
				break;
			}
		}
	}
}
