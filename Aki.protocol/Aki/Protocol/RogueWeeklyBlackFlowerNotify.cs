using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueWeeklyBlackFlowerNotify)]
public sealed class RogueWeeklyBlackFlowerNotify : IMessage<RogueWeeklyBlackFlowerNotify>, IMessage, IEquatable<RogueWeeklyBlackFlowerNotify>, IDeepCloneable<RogueWeeklyBlackFlowerNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityConfigIdFieldNumber = 12;

	private int entityConfigId_;

	public const int SilentAreaIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_silentAreaIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> silentAreaIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityConfigId
	{
		get
		{
			return entityConfigId_;
		}
		set
		{
			entityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SilentAreaIds => silentAreaIds_;

	public static RogueWeeklyBlackFlowerNotify Create()
	{
		return new RogueWeeklyBlackFlowerNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyBlackFlowerNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyBlackFlowerNotify(RogueWeeklyBlackFlowerNotify other)
		: this()
	{
		entityConfigId_ = other.entityConfigId_;
		silentAreaIds_ = other.silentAreaIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyBlackFlowerNotify Clone()
	{
		return new RogueWeeklyBlackFlowerNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyBlackFlowerNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyBlackFlowerNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityConfigId != other.EntityConfigId)
		{
			return false;
		}
		if (!silentAreaIds_.Equals(other.silentAreaIds_))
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
		if (EntityConfigId != 0)
		{
			num ^= EntityConfigId.GetHashCode();
		}
		num ^= ((object)silentAreaIds_).GetHashCode();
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
		silentAreaIds_.WriteTo(ref output, _repeated_silentAreaIds_codec);
		if (EntityConfigId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(EntityConfigId);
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
		if (EntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfigId);
		}
		num += silentAreaIds_.CalculateSize(_repeated_silentAreaIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyBlackFlowerNotify other)
	{
		if (other != null)
		{
			if (other.EntityConfigId != 0)
			{
				EntityConfigId = other.EntityConfigId;
			}
			silentAreaIds_.Add((IEnumerable<int>)other.silentAreaIds_);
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
			case 32u:
			case 34u:
				silentAreaIds_.AddEntriesFrom(ref input, _repeated_silentAreaIds_codec);
				break;
			case 96u:
				EntityConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
