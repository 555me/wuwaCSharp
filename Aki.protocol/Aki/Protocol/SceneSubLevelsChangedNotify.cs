using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneSubLevelsChangedNotify)]
public sealed class SceneSubLevelsChangedNotify : IMessage<SceneSubLevelsChangedNotify>, IMessage, IEquatable<SceneSubLevelsChangedNotify>, IDeepCloneable<SceneSubLevelsChangedNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NewLoadedFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_newLoaded_codec = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> newLoaded_ = new RepeatedField<string>();

	public const int NewUnloadedFieldNumber = 5;

	private static readonly FieldCodec<string> _repeated_newUnloaded_codec = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> newUnloaded_ = new RepeatedField<string>();

	public const int TeleportEntityIdFieldNumber = 13;

	private int teleportEntityId_;

	public const int HideSubLevelsFieldNumber = 6;

	private static readonly FieldCodec<string> _repeated_hideSubLevels_codec = FieldCodec.ForString(50u);

	private readonly RepeatedField<string> hideSubLevels_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> NewLoaded => newLoaded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> NewUnloaded => newUnloaded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TeleportEntityId
	{
		get
		{
			return teleportEntityId_;
		}
		set
		{
			teleportEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> HideSubLevels => hideSubLevels_;

	public static SceneSubLevelsChangedNotify Create()
	{
		return new SceneSubLevelsChangedNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneSubLevelsChangedNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneSubLevelsChangedNotify(SceneSubLevelsChangedNotify other)
		: this()
	{
		newLoaded_ = other.newLoaded_.Clone();
		newUnloaded_ = other.newUnloaded_.Clone();
		teleportEntityId_ = other.teleportEntityId_;
		hideSubLevels_ = other.hideSubLevels_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneSubLevelsChangedNotify Clone()
	{
		return new SceneSubLevelsChangedNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneSubLevelsChangedNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneSubLevelsChangedNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!newLoaded_.Equals(other.newLoaded_))
		{
			return false;
		}
		if (!newUnloaded_.Equals(other.newUnloaded_))
		{
			return false;
		}
		if (TeleportEntityId != other.TeleportEntityId)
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
		num ^= ((object)newLoaded_).GetHashCode();
		num ^= ((object)newUnloaded_).GetHashCode();
		if (TeleportEntityId != 0)
		{
			num ^= TeleportEntityId.GetHashCode();
		}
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
		newLoaded_.WriteTo(ref output, _repeated_newLoaded_codec);
		newUnloaded_.WriteTo(ref output, _repeated_newUnloaded_codec);
		hideSubLevels_.WriteTo(ref output, _repeated_hideSubLevels_codec);
		if (TeleportEntityId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TeleportEntityId);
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
		num += newLoaded_.CalculateSize(_repeated_newLoaded_codec);
		num += newUnloaded_.CalculateSize(_repeated_newUnloaded_codec);
		if (TeleportEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeleportEntityId);
		}
		num += hideSubLevels_.CalculateSize(_repeated_hideSubLevels_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneSubLevelsChangedNotify other)
	{
		if (other != null)
		{
			newLoaded_.Add((IEnumerable<string>)other.newLoaded_);
			newUnloaded_.Add((IEnumerable<string>)other.newUnloaded_);
			if (other.TeleportEntityId != 0)
			{
				TeleportEntityId = other.TeleportEntityId;
			}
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
			case 34u:
				newLoaded_.AddEntriesFrom(ref input, _repeated_newLoaded_codec);
				break;
			case 42u:
				newUnloaded_.AddEntriesFrom(ref input, _repeated_newUnloaded_codec);
				break;
			case 50u:
				hideSubLevels_.AddEntriesFrom(ref input, _repeated_hideSubLevels_codec);
				break;
			case 104u:
				TeleportEntityId = input.ReadInt32();
				break;
			}
		}
	}
}
