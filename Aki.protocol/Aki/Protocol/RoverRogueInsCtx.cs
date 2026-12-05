using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueInsCtx : IMessage<RoverRogueInsCtx>, IMessage, IEquatable<RoverRogueInsCtx>, IDeepCloneable<RoverRogueInsCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoverIdFieldNumber = 1;

	private int roverId_;

	public const int ContinueLastProgressFieldNumber = 2;

	private bool continueLastProgress_;

	public const int EquippedLootIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_equippedLootIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> equippedLootIds_ = new RepeatedField<int>();

	public const int RoverRoleTypeFieldNumber = 4;

	private int roverRoleType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoverId
	{
		get
		{
			return roverId_;
		}
		set
		{
			roverId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ContinueLastProgress
	{
		get
		{
			return continueLastProgress_;
		}
		set
		{
			continueLastProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EquippedLootIds => equippedLootIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoverRoleType
	{
		get
		{
			return roverRoleType_;
		}
		set
		{
			roverRoleType_ = value;
		}
	}

	public static RoverRogueInsCtx Create()
	{
		return new RoverRogueInsCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInsCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInsCtx(RoverRogueInsCtx other)
		: this()
	{
		roverId_ = other.roverId_;
		continueLastProgress_ = other.continueLastProgress_;
		equippedLootIds_ = other.equippedLootIds_.Clone();
		roverRoleType_ = other.roverRoleType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInsCtx Clone()
	{
		return new RoverRogueInsCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueInsCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueInsCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoverId != other.RoverId)
		{
			return false;
		}
		if (ContinueLastProgress != other.ContinueLastProgress)
		{
			return false;
		}
		if (!equippedLootIds_.Equals(other.equippedLootIds_))
		{
			return false;
		}
		if (RoverRoleType != other.RoverRoleType)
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
		if (RoverId != 0)
		{
			num ^= RoverId.GetHashCode();
		}
		if (ContinueLastProgress)
		{
			num ^= ContinueLastProgress.GetHashCode();
		}
		num ^= ((object)equippedLootIds_).GetHashCode();
		if (RoverRoleType != 0)
		{
			num ^= RoverRoleType.GetHashCode();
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
		if (RoverId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoverId);
		}
		if (ContinueLastProgress)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(ContinueLastProgress);
		}
		equippedLootIds_.WriteTo(ref output, _repeated_equippedLootIds_codec);
		if (RoverRoleType != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoverRoleType);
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
		if (RoverId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoverId);
		}
		if (ContinueLastProgress)
		{
			num += 2;
		}
		num += equippedLootIds_.CalculateSize(_repeated_equippedLootIds_codec);
		if (RoverRoleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoverRoleType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueInsCtx other)
	{
		if (other != null)
		{
			if (other.RoverId != 0)
			{
				RoverId = other.RoverId;
			}
			if (other.ContinueLastProgress)
			{
				ContinueLastProgress = other.ContinueLastProgress;
			}
			equippedLootIds_.Add((IEnumerable<int>)other.equippedLootIds_);
			if (other.RoverRoleType != 0)
			{
				RoverRoleType = other.RoverRoleType;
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
				RoverId = input.ReadInt32();
				break;
			case 16u:
				ContinueLastProgress = input.ReadBool();
				break;
			case 24u:
			case 26u:
				equippedLootIds_.AddEntriesFrom(ref input, _repeated_equippedLootIds_codec);
				break;
			case 32u:
				RoverRoleType = input.ReadInt32();
				break;
			}
		}
	}
}
