using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsDangoActionSkill : IMessage<RacingBetsDangoActionSkill>, IMessage, IEquatable<RacingBetsDangoActionSkill>, IDeepCloneable<RacingBetsDangoActionSkill>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DangoIdFieldNumber = 1;

	private int dangoId_;

	public const int SkillIdFieldNumber = 2;

	private int skillId_;

	public const int IsSuccessFieldNumber = 3;

	private bool isSuccess_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public bool IsSuccess
	{
		get
		{
			return isSuccess_;
		}
		set
		{
			isSuccess_ = value;
		}
	}

	public static RacingBetsDangoActionSkill Create()
	{
		return new RacingBetsDangoActionSkill();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionSkill()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionSkill(RacingBetsDangoActionSkill other)
		: this()
	{
		dangoId_ = other.dangoId_;
		skillId_ = other.skillId_;
		isSuccess_ = other.isSuccess_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionSkill Clone()
	{
		return new RacingBetsDangoActionSkill(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsDangoActionSkill);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsDangoActionSkill other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DangoId != other.DangoId)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (IsSuccess != other.IsSuccess)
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
		if (DangoId != 0)
		{
			num ^= DangoId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (IsSuccess)
		{
			num ^= IsSuccess.GetHashCode();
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
		if (DangoId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DangoId);
		}
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SkillId);
		}
		if (IsSuccess)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsSuccess);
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
		if (DangoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DangoId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (IsSuccess)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsDangoActionSkill other)
	{
		if (other != null)
		{
			if (other.DangoId != 0)
			{
				DangoId = other.DangoId;
			}
			if (other.SkillId != 0)
			{
				SkillId = other.SkillId;
			}
			if (other.IsSuccess)
			{
				IsSuccess = other.IsSuccess;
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
				DangoId = input.ReadInt32();
				break;
			case 16u:
				SkillId = input.ReadInt32();
				break;
			case 24u:
				IsSuccess = input.ReadBool();
				break;
			}
		}
	}
}
