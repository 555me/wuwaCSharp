using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneSubLevelsRequest)]
public sealed class SceneSubLevelsRequest : IMessage<SceneSubLevelsRequest>, IMessage, IEquatable<SceneSubLevelsRequest>, IDeepCloneable<SceneSubLevelsRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ShowSubLevelsFieldNumber = 15;

	private static readonly FieldCodec<string> _repeated_showSubLevels_codec = FieldCodec.ForString(122u);

	private readonly RepeatedField<string> showSubLevels_ = new RepeatedField<string>();

	public const int HideSubLevelsFieldNumber = 9;

	private static readonly FieldCodec<string> _repeated_hideSubLevels_codec = FieldCodec.ForString(74u);

	private readonly RepeatedField<string> hideSubLevels_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> ShowSubLevels => showSubLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> HideSubLevels => hideSubLevels_;

	public static SceneSubLevelsRequest Create()
	{
		return new SceneSubLevelsRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneSubLevelsRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneSubLevelsRequest(SceneSubLevelsRequest other)
		: this()
	{
		showSubLevels_ = other.showSubLevels_.Clone();
		hideSubLevels_ = other.hideSubLevels_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneSubLevelsRequest Clone()
	{
		return new SceneSubLevelsRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneSubLevelsRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneSubLevelsRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!showSubLevels_.Equals(other.showSubLevels_))
		{
			return false;
		}
		if (!hideSubLevels_.Equals(other.hideSubLevels_))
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
		num ^= ((object)showSubLevels_).GetHashCode();
		num ^= ((object)hideSubLevels_).GetHashCode();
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
		hideSubLevels_.WriteTo(ref output, _repeated_hideSubLevels_codec);
		showSubLevels_.WriteTo(ref output, _repeated_showSubLevels_codec);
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
		num += showSubLevels_.CalculateSize(_repeated_showSubLevels_codec);
		num += hideSubLevels_.CalculateSize(_repeated_hideSubLevels_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneSubLevelsRequest other)
	{
		if (other != null)
		{
			showSubLevels_.Add((IEnumerable<string>)other.showSubLevels_);
			hideSubLevels_.Add((IEnumerable<string>)other.hideSubLevels_);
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
			case 74u:
				hideSubLevels_.AddEntriesFrom(ref input, _repeated_hideSubLevels_codec);
				break;
			case 122u:
				showSubLevels_.AddEntriesFrom(ref input, _repeated_showSubLevels_codec);
				break;
			}
		}
	}
}
