using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ANStartPush)]
public sealed class ANStartPush : IMessage<ANStartPush>, IMessage, IEquatable<ANStartPush>, IDeepCloneable<ANStartPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillIdFieldNumber = 3;

	private long skillId_;

	public const int MontageIndexFieldNumber = 14;

	private int montageIndex_;

	public const int AnIndexFieldNumber = 13;

	private int anIndex_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AnIndex
	{
		get
		{
			return anIndex_;
		}
		set
		{
			anIndex_ = value;
		}
	}

	public static ANStartPush Create()
	{
		return new ANStartPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANStartPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANStartPush(ANStartPush other)
		: this()
	{
		skillId_ = other.skillId_;
		montageIndex_ = other.montageIndex_;
		anIndex_ = other.anIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANStartPush Clone()
	{
		return new ANStartPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ANStartPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ANStartPush other)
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
		if (AnIndex != other.AnIndex)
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
		if (AnIndex != 0)
		{
			num ^= AnIndex.GetHashCode();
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
			output.WriteRawTag((byte)24);
			output.WriteInt64(SkillId);
		}
		if (AnIndex != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(AnIndex);
		}
		if (MontageIndex != 0)
		{
			output.WriteRawTag((byte)112);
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
		if (AnIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AnIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ANStartPush other)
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
			if (other.AnIndex != 0)
			{
				AnIndex = other.AnIndex;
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
			case 24u:
				SkillId = input.ReadInt64();
				break;
			case 104u:
				AnIndex = input.ReadInt32();
				break;
			case 112u:
				MontageIndex = input.ReadInt32();
				break;
			}
		}
	}
}
