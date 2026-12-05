using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MontagePlayNotify)]
public sealed class MontagePlayNotify : IMessage<MontagePlayNotify>, IMessage, IEquatable<MontagePlayNotify>, IDeepCloneable<MontagePlayNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillIdFieldNumber = 2;

	private long skillId_;

	public const int MontageIndexFieldNumber = 9;

	private int montageIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SkillId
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
	public int MontageIndex
	{
		get
		{
			return montageIndex_;
		}
		set
		{
			montageIndex_ = value;
		}
	}

	public static MontagePlayNotify Create()
	{
		return new MontagePlayNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MontagePlayNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MontagePlayNotify(MontagePlayNotify other)
		: this()
	{
		skillId_ = other.skillId_;
		montageIndex_ = other.montageIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MontagePlayNotify Clone()
	{
		return new MontagePlayNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MontagePlayNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MontagePlayNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (MontageIndex != other.MontageIndex)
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
		if (SkillId != 0L)
		{
			num ^= SkillId.GetHashCode();
		}
		if (MontageIndex != 0)
		{
			num ^= MontageIndex.GetHashCode();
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
		if (SkillId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(SkillId);
		}
		if (MontageIndex != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(MontageIndex);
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
		if (SkillId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SkillId);
		}
		if (MontageIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MontageIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MontagePlayNotify other)
	{
		if (other != null)
		{
			if (other.SkillId != 0L)
			{
				SkillId = other.SkillId;
			}
			if (other.MontageIndex != 0)
			{
				MontageIndex = other.MontageIndex;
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
			case 16u:
				SkillId = input.ReadInt64();
				break;
			case 72u:
				MontageIndex = input.ReadInt32();
				break;
			}
		}
	}
}
