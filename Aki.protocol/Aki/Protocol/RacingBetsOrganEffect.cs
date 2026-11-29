using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsOrganEffect : IMessage<RacingBetsOrganEffect>, IMessage, IEquatable<RacingBetsOrganEffect>, IDeepCloneable<RacingBetsOrganEffect>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OrganIdFieldNumber = 1;

	private int organId_;

	public const int SkillIdFieldNumber = 2;

	private int skillId_;

	public const int DangoIdFieldNumber = 3;

	private int dangoId_;

	public const int OrganPointFieldNumber = 4;

	private int organPoint_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OrganId
	{
		get
		{
			return organId_;
		}
		set
		{
			organId_ = value;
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
	public int DangoId
	{
		get
		{
			return dangoId_;
		}
		set
		{
			dangoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OrganPoint
	{
		get
		{
			return organPoint_;
		}
		set
		{
			organPoint_ = value;
		}
	}

	public static RacingBetsOrganEffect Create()
	{
		return new RacingBetsOrganEffect();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsOrganEffect()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsOrganEffect(RacingBetsOrganEffect other)
		: this()
	{
		organId_ = other.organId_;
		skillId_ = other.skillId_;
		dangoId_ = other.dangoId_;
		organPoint_ = other.organPoint_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsOrganEffect Clone()
	{
		return new RacingBetsOrganEffect(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsOrganEffect);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsOrganEffect other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OrganId != other.OrganId)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (DangoId != other.DangoId)
		{
			return false;
		}
		if (OrganPoint != other.OrganPoint)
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
		if (OrganId != 0)
		{
			num ^= OrganId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (DangoId != 0)
		{
			num ^= DangoId.GetHashCode();
		}
		if (OrganPoint != 0)
		{
			num ^= OrganPoint.GetHashCode();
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
		if (OrganId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(OrganId);
		}
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SkillId);
		}
		if (DangoId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(DangoId);
		}
		if (OrganPoint != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(OrganPoint);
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
		if (OrganId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OrganId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (DangoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DangoId);
		}
		if (OrganPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OrganPoint);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsOrganEffect other)
	{
		if (other != null)
		{
			if (other.OrganId != 0)
			{
				OrganId = other.OrganId;
			}
			if (other.SkillId != 0)
			{
				SkillId = other.SkillId;
			}
			if (other.DangoId != 0)
			{
				DangoId = other.DangoId;
			}
			if (other.OrganPoint != 0)
			{
				OrganPoint = other.OrganPoint;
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
				OrganId = input.ReadInt32();
				break;
			case 16u:
				SkillId = input.ReadInt32();
				break;
			case 24u:
				DangoId = input.ReadInt32();
				break;
			case 32u:
				OrganPoint = input.ReadInt32();
				break;
			}
		}
	}
}
