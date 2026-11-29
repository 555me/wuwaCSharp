using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.VacuumCleanerRequest)]
public sealed class VacuumCleanerRequest : IMessage<VacuumCleanerRequest>, IMessage, IEquatable<VacuumCleanerRequest>, IDeepCloneable<VacuumCleanerRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 8;

	private AdsorbType type_;

	public const int SceneOwnerIdFieldNumber = 3;

	private int sceneOwnerId_;

	public const int SkillIdFieldNumber = 14;

	private int skillId_;

	public const int AdsorbEntityIncIdFieldNumber = 13;

	private long adsorbEntityIncId_;

	public const int EntityIncIdsFieldNumber = 11;

	private static readonly FieldCodec<long> _repeated_entityIncIds_codec = FieldCodec.ForInt64(90u);

	private readonly RepeatedField<long> entityIncIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdsorbType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SceneOwnerId
	{
		get
		{
			return sceneOwnerId_;
		}
		set
		{
			sceneOwnerId_ = value;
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
	public long AdsorbEntityIncId
	{
		get
		{
			return adsorbEntityIncId_;
		}
		set
		{
			adsorbEntityIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> EntityIncIds => entityIncIds_;

	public static VacuumCleanerRequest Create()
	{
		return new VacuumCleanerRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VacuumCleanerRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VacuumCleanerRequest(VacuumCleanerRequest other)
		: this()
	{
		type_ = other.type_;
		sceneOwnerId_ = other.sceneOwnerId_;
		skillId_ = other.skillId_;
		adsorbEntityIncId_ = other.adsorbEntityIncId_;
		entityIncIds_ = other.entityIncIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VacuumCleanerRequest Clone()
	{
		return new VacuumCleanerRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VacuumCleanerRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VacuumCleanerRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (SceneOwnerId != other.SceneOwnerId)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (AdsorbEntityIncId != other.AdsorbEntityIncId)
		{
			return false;
		}
		if (!entityIncIds_.Equals(other.entityIncIds_))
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
		if (Type != AdsorbType.SceneAdsorb)
		{
			num ^= Type.GetHashCode();
		}
		if (SceneOwnerId != 0)
		{
			num ^= SceneOwnerId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (AdsorbEntityIncId != 0L)
		{
			num ^= AdsorbEntityIncId.GetHashCode();
		}
		num ^= ((object)entityIncIds_).GetHashCode();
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
		if (SceneOwnerId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SceneOwnerId);
		}
		if (Type != AdsorbType.SceneAdsorb)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)Type);
		}
		entityIncIds_.WriteTo(ref output, _repeated_entityIncIds_codec);
		if (AdsorbEntityIncId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(AdsorbEntityIncId);
		}
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(SkillId);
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
		if (Type != AdsorbType.SceneAdsorb)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (SceneOwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SceneOwnerId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (AdsorbEntityIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AdsorbEntityIncId);
		}
		num += entityIncIds_.CalculateSize(_repeated_entityIncIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VacuumCleanerRequest other)
	{
		if (other != null)
		{
			if (other.Type != AdsorbType.SceneAdsorb)
			{
				Type = other.Type;
			}
			if (other.SceneOwnerId != 0)
			{
				SceneOwnerId = other.SceneOwnerId;
			}
			if (other.SkillId != 0)
			{
				SkillId = other.SkillId;
			}
			if (other.AdsorbEntityIncId != 0L)
			{
				AdsorbEntityIncId = other.AdsorbEntityIncId;
			}
			entityIncIds_.Add((IEnumerable<long>)other.entityIncIds_);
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
			case 24u:
				SceneOwnerId = input.ReadInt32();
				break;
			case 64u:
				Type = (AdsorbType)input.ReadEnum();
				break;
			case 88u:
			case 90u:
				entityIncIds_.AddEntriesFrom(ref input, _repeated_entityIncIds_codec);
				break;
			case 104u:
				AdsorbEntityIncId = input.ReadInt64();
				break;
			case 112u:
				SkillId = input.ReadInt32();
				break;
			}
		}
	}
}
