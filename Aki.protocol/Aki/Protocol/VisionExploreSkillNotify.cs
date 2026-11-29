using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.VisionExploreSkillNotify)]
public sealed class VisionExploreSkillNotify : IMessage<VisionExploreSkillNotify>, IMessage, IEquatable<VisionExploreSkillNotify>, IDeepCloneable<VisionExploreSkillNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ExploreSkillFieldNumber = 14;

	private int exploreSkill_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExploreSkill
	{
		get
		{
			return exploreSkill_;
		}
		set
		{
			exploreSkill_ = value;
		}
	}

	public static VisionExploreSkillNotify Create()
	{
		return new VisionExploreSkillNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionExploreSkillNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionExploreSkillNotify(VisionExploreSkillNotify other)
		: this()
	{
		exploreSkill_ = other.exploreSkill_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionExploreSkillNotify Clone()
	{
		return new VisionExploreSkillNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VisionExploreSkillNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VisionExploreSkillNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ExploreSkill != other.ExploreSkill)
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
		if (ExploreSkill != 0)
		{
			num ^= ExploreSkill.GetHashCode();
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
		if (ExploreSkill != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ExploreSkill);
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
		if (ExploreSkill != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExploreSkill);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VisionExploreSkillNotify other)
	{
		if (other != null)
		{
			if (other.ExploreSkill != 0)
			{
				ExploreSkill = other.ExploreSkill;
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
			if (num != 112)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				ExploreSkill = input.ReadInt32();
			}
		}
	}
}
