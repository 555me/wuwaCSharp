using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseMonsterPbGroup : IMessage<TrapDefenseMonsterPbGroup>, IMessage, IEquatable<TrapDefenseMonsterPbGroup>, IDeepCloneable<TrapDefenseMonsterPbGroup>, IBufferMessage
{
	private static readonly MessageParser<TrapDefenseMonsterPbGroup> _parser = new MessageParser<TrapDefenseMonsterPbGroup>((Func<TrapDefenseMonsterPbGroup>)(() => new TrapDefenseMonsterPbGroup()));

	private UnknownFieldSet _unknownFields;

	public const int MonsterConfigIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_monsterConfigIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> monsterConfigIds_ = new RepeatedField<int>();

	public const int PreviewDelayTimeFieldNumber = 2;

	private float previewDelayTime_;

	public const int PreviewIntervalTimeFieldNumber = 3;

	private float previewIntervalTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrapDefenseMonsterPbGroup> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MonsterConfigIds => monsterConfigIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PreviewDelayTime
	{
		get
		{
			return previewDelayTime_;
		}
		set
		{
			previewDelayTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PreviewIntervalTime
	{
		get
		{
			return previewIntervalTime_;
		}
		set
		{
			previewIntervalTime_ = value;
		}
	}

	public static TrapDefenseMonsterPbGroup Create()
	{
		return new TrapDefenseMonsterPbGroup();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseMonsterPbGroup()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseMonsterPbGroup(TrapDefenseMonsterPbGroup other)
		: this()
	{
		monsterConfigIds_ = other.monsterConfigIds_.Clone();
		previewDelayTime_ = other.previewDelayTime_;
		previewIntervalTime_ = other.previewIntervalTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseMonsterPbGroup Clone()
	{
		return new TrapDefenseMonsterPbGroup(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseMonsterPbGroup);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseMonsterPbGroup other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!monsterConfigIds_.Equals(other.monsterConfigIds_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PreviewDelayTime, other.PreviewDelayTime))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PreviewIntervalTime, other.PreviewIntervalTime))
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
		num ^= ((object)monsterConfigIds_).GetHashCode();
		if (PreviewDelayTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PreviewDelayTime);
		}
		if (PreviewIntervalTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PreviewIntervalTime);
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
		monsterConfigIds_.WriteTo(ref output, _repeated_monsterConfigIds_codec);
		if (PreviewDelayTime != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(PreviewDelayTime);
		}
		if (PreviewIntervalTime != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(PreviewIntervalTime);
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
		num += monsterConfigIds_.CalculateSize(_repeated_monsterConfigIds_codec);
		if (PreviewDelayTime != 0f)
		{
			num += 5;
		}
		if (PreviewIntervalTime != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseMonsterPbGroup other)
	{
		if (other != null)
		{
			monsterConfigIds_.Add((IEnumerable<int>)other.monsterConfigIds_);
			if (other.PreviewDelayTime != 0f)
			{
				PreviewDelayTime = other.PreviewDelayTime;
			}
			if (other.PreviewIntervalTime != 0f)
			{
				PreviewIntervalTime = other.PreviewIntervalTime;
			}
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
				monsterConfigIds_.AddEntriesFrom(ref input, _repeated_monsterConfigIds_codec);
				break;
			case 21u:
				PreviewDelayTime = input.ReadFloat();
				break;
			case 29u:
				PreviewIntervalTime = input.ReadFloat();
				break;
			}
		}
	}
}
