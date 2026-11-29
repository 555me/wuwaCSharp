using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class WanderingTrailsFunFactInfo : IMessage<WanderingTrailsFunFactInfo>, IMessage, IEquatable<WanderingTrailsFunFactInfo>, IDeepCloneable<WanderingTrailsFunFactInfo>, IBufferMessage
{
	private static readonly MessageParser<WanderingTrailsFunFactInfo> _parser = new MessageParser<WanderingTrailsFunFactInfo>((Func<WanderingTrailsFunFactInfo>)(() => new WanderingTrailsFunFactInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int StateFieldNumber = 2;

	private WanderingTrailsState state_;

	public const int UnlockFinishedConditionIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockFinishedConditionIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockFinishedConditionIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WanderingTrailsFunFactInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsState State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockFinishedConditionIds => unlockFinishedConditionIds_;

	public static WanderingTrailsFunFactInfo Create()
	{
		return new WanderingTrailsFunFactInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsFunFactInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsFunFactInfo(WanderingTrailsFunFactInfo other)
		: this()
	{
		id_ = other.id_;
		state_ = other.state_;
		unlockFinishedConditionIds_ = other.unlockFinishedConditionIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsFunFactInfo Clone()
	{
		return new WanderingTrailsFunFactInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WanderingTrailsFunFactInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WanderingTrailsFunFactInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (!unlockFinishedConditionIds_.Equals(other.unlockFinishedConditionIds_))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (State != WanderingTrailsState.WanderingTrailsLocked)
		{
			num ^= State.GetHashCode();
		}
		num ^= ((object)unlockFinishedConditionIds_).GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (State != WanderingTrailsState.WanderingTrailsLocked)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)State);
		}
		unlockFinishedConditionIds_.WriteTo(ref output, _repeated_unlockFinishedConditionIds_codec);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (State != WanderingTrailsState.WanderingTrailsLocked)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		num += unlockFinishedConditionIds_.CalculateSize(_repeated_unlockFinishedConditionIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WanderingTrailsFunFactInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.State != WanderingTrailsState.WanderingTrailsLocked)
			{
				State = other.State;
			}
			unlockFinishedConditionIds_.Add((IEnumerable<int>)other.unlockFinishedConditionIds_);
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
				Id = input.ReadInt32();
				break;
			case 16u:
				State = (WanderingTrailsState)input.ReadEnum();
				break;
			case 24u:
			case 26u:
				unlockFinishedConditionIds_.AddEntriesFrom(ref input, _repeated_unlockFinishedConditionIds_codec);
				break;
			}
		}
	}
}
