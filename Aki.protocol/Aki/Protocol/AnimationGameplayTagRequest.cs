using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AnimationGameplayTagRequest)]
public sealed class AnimationGameplayTagRequest : IMessage<AnimationGameplayTagRequest>, IMessage, IEquatable<AnimationGameplayTagRequest>, IDeepCloneable<AnimationGameplayTagRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChangedTagIdFieldNumber = 15;

	private int changedTagId_;

	public const int IsAddFieldNumber = 6;

	private bool isAdd_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChangedTagId
	{
		get
		{
			return changedTagId_;
		}
		set
		{
			changedTagId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsAdd
	{
		get
		{
			return isAdd_;
		}
		set
		{
			isAdd_ = value;
		}
	}

	public static AnimationGameplayTagRequest Create()
	{
		return new AnimationGameplayTagRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationGameplayTagRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationGameplayTagRequest(AnimationGameplayTagRequest other)
		: this()
	{
		changedTagId_ = other.changedTagId_;
		isAdd_ = other.isAdd_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationGameplayTagRequest Clone()
	{
		return new AnimationGameplayTagRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AnimationGameplayTagRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AnimationGameplayTagRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChangedTagId != other.ChangedTagId)
		{
			return false;
		}
		if (IsAdd != other.IsAdd)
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
		if (ChangedTagId != 0)
		{
			num ^= ChangedTagId.GetHashCode();
		}
		if (IsAdd)
		{
			num ^= IsAdd.GetHashCode();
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
		if (IsAdd)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsAdd);
		}
		if (ChangedTagId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ChangedTagId);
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
		if (ChangedTagId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangedTagId);
		}
		if (IsAdd)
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
	public void MergeFrom(AnimationGameplayTagRequest other)
	{
		if (other != null)
		{
			if (other.ChangedTagId != 0)
			{
				ChangedTagId = other.ChangedTagId;
			}
			if (other.IsAdd)
			{
				IsAdd = other.IsAdd;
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
			case 48u:
				IsAdd = input.ReadBool();
				break;
			case 120u:
				ChangedTagId = input.ReadInt32();
				break;
			}
		}
	}
}
