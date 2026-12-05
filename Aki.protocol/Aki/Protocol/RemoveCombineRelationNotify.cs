using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RemoveCombineRelationNotify)]
public sealed class RemoveCombineRelationNotify : IMessage<RemoveCombineRelationNotify>, IMessage, IEquatable<RemoveCombineRelationNotify>, IDeepCloneable<RemoveCombineRelationNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombinerEntityFieldNumber = 8;

	private long combinerEntity_;

	public const int TargetEntityFieldNumber = 14;

	private long targetEntity_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CombinerEntity
	{
		get
		{
			return combinerEntity_;
		}
		set
		{
			combinerEntity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetEntity
	{
		get
		{
			return targetEntity_;
		}
		set
		{
			targetEntity_ = value;
		}
	}

	public static RemoveCombineRelationNotify Create()
	{
		return new RemoveCombineRelationNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveCombineRelationNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveCombineRelationNotify(RemoveCombineRelationNotify other)
		: this()
	{
		combinerEntity_ = other.combinerEntity_;
		targetEntity_ = other.targetEntity_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveCombineRelationNotify Clone()
	{
		return new RemoveCombineRelationNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RemoveCombineRelationNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RemoveCombineRelationNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CombinerEntity != other.CombinerEntity)
		{
			return false;
		}
		if (TargetEntity != other.TargetEntity)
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
		if (CombinerEntity != 0L)
		{
			num ^= CombinerEntity.GetHashCode();
		}
		if (TargetEntity != 0L)
		{
			num ^= TargetEntity.GetHashCode();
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
		if (CombinerEntity != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(CombinerEntity);
		}
		if (TargetEntity != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(TargetEntity);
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
		if (CombinerEntity != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CombinerEntity);
		}
		if (TargetEntity != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntity);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RemoveCombineRelationNotify other)
	{
		if (other != null)
		{
			if (other.CombinerEntity != 0L)
			{
				CombinerEntity = other.CombinerEntity;
			}
			if (other.TargetEntity != 0L)
			{
				TargetEntity = other.TargetEntity;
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
			case 64u:
				CombinerEntity = input.ReadInt64();
				break;
			case 112u:
				TargetEntity = input.ReadInt64();
				break;
			}
		}
	}
}
