using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RemoveSummonEntityRequest)]
public sealed class RemoveSummonEntityRequest : IMessage<RemoveSummonEntityRequest>, IMessage, IEquatable<RemoveSummonEntityRequest>, IDeepCloneable<RemoveSummonEntityRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SummonerIdFieldNumber = 9;

	private long summonerId_;

	public const int SkillIdFieldNumber = 4;

	private int skillId_;

	public const int RemoveTypeFieldNumber = 11;

	private ERemoveEntityType removeType_;

	public const int RemoveEntityIdsFieldNumber = 15;

	private static readonly FieldCodec<long> _repeated_removeEntityIds_codec = FieldCodec.ForInt64(122u);

	private readonly RepeatedField<long> removeEntityIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SummonerId
	{
		get
		{
			return summonerId_;
		}
		set
		{
			summonerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ERemoveEntityType RemoveType
	{
		get
		{
			return removeType_;
		}
		set
		{
			removeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> RemoveEntityIds => removeEntityIds_;

	public static RemoveSummonEntityRequest Create()
	{
		return new RemoveSummonEntityRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveSummonEntityRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveSummonEntityRequest(RemoveSummonEntityRequest other)
		: this()
	{
		summonerId_ = other.summonerId_;
		skillId_ = other.skillId_;
		removeType_ = other.removeType_;
		removeEntityIds_ = other.removeEntityIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveSummonEntityRequest Clone()
	{
		return new RemoveSummonEntityRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RemoveSummonEntityRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RemoveSummonEntityRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SummonerId != other.SummonerId)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (RemoveType != other.RemoveType)
		{
			return false;
		}
		if (!removeEntityIds_.Equals(other.removeEntityIds_))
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
		if (SummonerId != 0L)
		{
			num ^= SummonerId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (RemoveType != ERemoveEntityType.RemoveTypeForce)
		{
			num ^= RemoveType.GetHashCode();
		}
		num ^= ((object)removeEntityIds_).GetHashCode();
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
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(SkillId);
		}
		if (SummonerId != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(SummonerId);
		}
		if (RemoveType != ERemoveEntityType.RemoveTypeForce)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)RemoveType);
		}
		removeEntityIds_.WriteTo(ref output, _repeated_removeEntityIds_codec);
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
		if (SummonerId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SummonerId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (RemoveType != ERemoveEntityType.RemoveTypeForce)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RemoveType);
		}
		num += removeEntityIds_.CalculateSize(_repeated_removeEntityIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RemoveSummonEntityRequest other)
	{
		if (other != null)
		{
			if (other.SummonerId != 0L)
			{
				SummonerId = other.SummonerId;
			}
			if (other.SkillId != 0)
			{
				SkillId = other.SkillId;
			}
			if (other.RemoveType != ERemoveEntityType.RemoveTypeForce)
			{
				RemoveType = other.RemoveType;
			}
			removeEntityIds_.Add((IEnumerable<long>)other.removeEntityIds_);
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
				SkillId = input.ReadInt32();
				break;
			case 72u:
				SummonerId = input.ReadInt64();
				break;
			case 88u:
				RemoveType = (ERemoveEntityType)input.ReadEnum();
				break;
			case 120u:
			case 122u:
				removeEntityIds_.AddEntriesFrom(ref input, _repeated_removeEntityIds_codec);
				break;
			}
		}
	}
}
