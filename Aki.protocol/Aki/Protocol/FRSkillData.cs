using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FRSkillData : IMessage<FRSkillData>, IMessage, IEquatable<FRSkillData>, IDeepCloneable<FRSkillData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurCanUseNumFieldNumber = 1;

	private int curCanUseNum_;

	public const int CurDayCanUseNumFieldNumber = 2;

	private int curDayCanUseNum_;

	public const int SkillIdFieldNumber = 3;

	private int skillId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurCanUseNum
	{
		get
		{
			return curCanUseNum_;
		}
		set
		{
			curCanUseNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurDayCanUseNum
	{
		get
		{
			return curDayCanUseNum_;
		}
		set
		{
			curDayCanUseNum_ = value;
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

	public static FRSkillData Create()
	{
		return new FRSkillData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRSkillData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRSkillData(FRSkillData other)
		: this()
	{
		curCanUseNum_ = other.curCanUseNum_;
		curDayCanUseNum_ = other.curDayCanUseNum_;
		skillId_ = other.skillId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRSkillData Clone()
	{
		return new FRSkillData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FRSkillData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FRSkillData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurCanUseNum != other.CurCanUseNum)
		{
			return false;
		}
		if (CurDayCanUseNum != other.CurDayCanUseNum)
		{
			return false;
		}
		if (SkillId != other.SkillId)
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
		if (CurCanUseNum != 0)
		{
			num ^= CurCanUseNum.GetHashCode();
		}
		if (CurDayCanUseNum != 0)
		{
			num ^= CurDayCanUseNum.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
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
		if (CurCanUseNum != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CurCanUseNum);
		}
		if (CurDayCanUseNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurDayCanUseNum);
		}
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)24);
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
		if (CurCanUseNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurCanUseNum);
		}
		if (CurDayCanUseNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurDayCanUseNum);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FRSkillData other)
	{
		if (other != null)
		{
			if (other.CurCanUseNum != 0)
			{
				CurCanUseNum = other.CurCanUseNum;
			}
			if (other.CurDayCanUseNum != 0)
			{
				CurDayCanUseNum = other.CurDayCanUseNum;
			}
			if (other.SkillId != 0)
			{
				SkillId = other.SkillId;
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
				CurCanUseNum = input.ReadInt32();
				break;
			case 16u:
				CurDayCanUseNum = input.ReadInt32();
				break;
			case 24u:
				SkillId = input.ReadInt32();
				break;
			}
		}
	}
}
