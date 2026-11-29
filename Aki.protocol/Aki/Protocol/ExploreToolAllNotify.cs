using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ExploreToolAllNotify)]
public sealed class ExploreToolAllNotify : IMessage<ExploreToolAllNotify>, IMessage, IEquatable<ExploreToolAllNotify>, IDeepCloneable<ExploreToolAllNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_skillList_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> skillList_ = new RepeatedField<int>();

	public const int ExploreSkillFieldNumber = 13;

	private int exploreSkill_;

	public const int NewUnlockFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_newUnlock_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> newUnlock_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkillList => skillList_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> NewUnlock => newUnlock_;

	public static ExploreToolAllNotify Create()
	{
		return new ExploreToolAllNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreToolAllNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreToolAllNotify(ExploreToolAllNotify other)
		: this()
	{
		skillList_ = other.skillList_.Clone();
		exploreSkill_ = other.exploreSkill_;
		newUnlock_ = other.newUnlock_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreToolAllNotify Clone()
	{
		return new ExploreToolAllNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExploreToolAllNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExploreToolAllNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!skillList_.Equals(other.skillList_))
		{
			return false;
		}
		if (ExploreSkill != other.ExploreSkill)
		{
			return false;
		}
		if (!newUnlock_.Equals(other.newUnlock_))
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
		num ^= ((object)skillList_).GetHashCode();
		if (ExploreSkill != 0)
		{
			num ^= ExploreSkill.GetHashCode();
		}
		num ^= ((object)newUnlock_).GetHashCode();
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
		newUnlock_.WriteTo(ref output, _repeated_newUnlock_codec);
		skillList_.WriteTo(ref output, _repeated_skillList_codec);
		if (ExploreSkill != 0)
		{
			output.WriteRawTag((byte)104);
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
		num += skillList_.CalculateSize(_repeated_skillList_codec);
		if (ExploreSkill != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExploreSkill);
		}
		num += newUnlock_.CalculateSize(_repeated_newUnlock_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExploreToolAllNotify other)
	{
		if (other != null)
		{
			skillList_.Add((IEnumerable<int>)other.skillList_);
			if (other.ExploreSkill != 0)
			{
				ExploreSkill = other.ExploreSkill;
			}
			newUnlock_.Add((IEnumerable<int>)other.newUnlock_);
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
			case 48u:
			case 50u:
				newUnlock_.AddEntriesFrom(ref input, _repeated_newUnlock_codec);
				break;
			case 80u:
			case 82u:
				skillList_.AddEntriesFrom(ref input, _repeated_skillList_codec);
				break;
			case 104u:
				ExploreSkill = input.ReadInt32();
				break;
			}
		}
	}
}
