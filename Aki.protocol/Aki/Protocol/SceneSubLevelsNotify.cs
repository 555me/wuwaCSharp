using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneSubLevelsNotify)]
public sealed class SceneSubLevelsNotify : IMessage<SceneSubLevelsNotify>, IMessage, IEquatable<SceneSubLevelsNotify>, IDeepCloneable<SceneSubLevelsNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurLoadedFieldNumber = 14;

	private static readonly FieldCodec<string> _repeated_curLoaded_codec = FieldCodec.ForString(114u);

	private readonly RepeatedField<string> curLoaded_ = new RepeatedField<string>();

	public const int CurHideLoadedFieldNumber = 7;

	private static readonly FieldCodec<string> _repeated_curHideLoaded_codec = FieldCodec.ForString(58u);

	private readonly RepeatedField<string> curHideLoaded_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> CurLoaded => curLoaded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> CurHideLoaded => curHideLoaded_;

	public static SceneSubLevelsNotify Create()
	{
		return new SceneSubLevelsNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneSubLevelsNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneSubLevelsNotify(SceneSubLevelsNotify other)
		: this()
	{
		curLoaded_ = other.curLoaded_.Clone();
		curHideLoaded_ = other.curHideLoaded_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneSubLevelsNotify Clone()
	{
		return new SceneSubLevelsNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneSubLevelsNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneSubLevelsNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!curLoaded_.Equals(other.curLoaded_))
		{
			return false;
		}
		if (!curHideLoaded_.Equals(other.curHideLoaded_))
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
		num ^= ((object)curLoaded_).GetHashCode();
		num ^= ((object)curHideLoaded_).GetHashCode();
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
		curHideLoaded_.WriteTo(ref output, _repeated_curHideLoaded_codec);
		curLoaded_.WriteTo(ref output, _repeated_curLoaded_codec);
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
		num += curLoaded_.CalculateSize(_repeated_curLoaded_codec);
		num += curHideLoaded_.CalculateSize(_repeated_curHideLoaded_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneSubLevelsNotify other)
	{
		if (other != null)
		{
			curLoaded_.Add((IEnumerable<string>)other.curLoaded_);
			curHideLoaded_.Add((IEnumerable<string>)other.curHideLoaded_);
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
			case 58u:
				curHideLoaded_.AddEntriesFrom(ref input, _repeated_curHideLoaded_codec);
				break;
			case 114u:
				curLoaded_.AddEntriesFrom(ref input, _repeated_curLoaded_codec);
				break;
			}
		}
	}
}
