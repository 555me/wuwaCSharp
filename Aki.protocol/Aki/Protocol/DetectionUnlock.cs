using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DetectionUnlock : IMessage<DetectionUnlock>, IMessage, IEquatable<DetectionUnlock>, IDeepCloneable<DetectionUnlock>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MonsterDetectionIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_monsterDetectionIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> monsterDetectionIds_ = new RepeatedField<int>();

	public const int DungeonDetectionIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_dungeonDetectionIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> dungeonDetectionIds_ = new RepeatedField<int>();

	public const int SilentAreaDetectionIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_silentAreaDetectionIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> silentAreaDetectionIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MonsterDetectionIds => monsterDetectionIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DungeonDetectionIds => dungeonDetectionIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SilentAreaDetectionIds => silentAreaDetectionIds_;

	public static DetectionUnlock Create()
	{
		return new DetectionUnlock();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionUnlock()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionUnlock(DetectionUnlock other)
		: this()
	{
		monsterDetectionIds_ = other.monsterDetectionIds_.Clone();
		dungeonDetectionIds_ = other.dungeonDetectionIds_.Clone();
		silentAreaDetectionIds_ = other.silentAreaDetectionIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionUnlock Clone()
	{
		return new DetectionUnlock(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DetectionUnlock);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DetectionUnlock other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!monsterDetectionIds_.Equals(other.monsterDetectionIds_))
		{
			return false;
		}
		if (!dungeonDetectionIds_.Equals(other.dungeonDetectionIds_))
		{
			return false;
		}
		if (!silentAreaDetectionIds_.Equals(other.silentAreaDetectionIds_))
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
		num ^= ((object)monsterDetectionIds_).GetHashCode();
		num ^= ((object)dungeonDetectionIds_).GetHashCode();
		num ^= ((object)silentAreaDetectionIds_).GetHashCode();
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
		monsterDetectionIds_.WriteTo(ref output, _repeated_monsterDetectionIds_codec);
		dungeonDetectionIds_.WriteTo(ref output, _repeated_dungeonDetectionIds_codec);
		silentAreaDetectionIds_.WriteTo(ref output, _repeated_silentAreaDetectionIds_codec);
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
		num += monsterDetectionIds_.CalculateSize(_repeated_monsterDetectionIds_codec);
		num += dungeonDetectionIds_.CalculateSize(_repeated_dungeonDetectionIds_codec);
		num += silentAreaDetectionIds_.CalculateSize(_repeated_silentAreaDetectionIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DetectionUnlock other)
	{
		if (other != null)
		{
			monsterDetectionIds_.Add((IEnumerable<int>)other.monsterDetectionIds_);
			dungeonDetectionIds_.Add((IEnumerable<int>)other.dungeonDetectionIds_);
			silentAreaDetectionIds_.Add((IEnumerable<int>)other.silentAreaDetectionIds_);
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
			case 10u:
				monsterDetectionIds_.AddEntriesFrom(ref input, _repeated_monsterDetectionIds_codec);
				break;
			case 16u:
			case 18u:
				dungeonDetectionIds_.AddEntriesFrom(ref input, _repeated_dungeonDetectionIds_codec);
				break;
			case 24u:
			case 26u:
				silentAreaDetectionIds_.AddEntriesFrom(ref input, _repeated_silentAreaDetectionIds_codec);
				break;
			}
		}
	}
}
