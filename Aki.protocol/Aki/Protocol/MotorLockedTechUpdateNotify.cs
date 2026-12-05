using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorLockedTechUpdateNotify)]
public sealed class MotorLockedTechUpdateNotify : IMessage<MotorLockedTechUpdateNotify>, IMessage, IEquatable<MotorLockedTechUpdateNotify>, IDeepCloneable<MotorLockedTechUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeIdFieldNumber = 7;

	private int treeId_;

	public const int TechFieldNumber = 14;

	private static readonly FieldCodec<MotorTechPb> _repeated_tech_codec = FieldCodec.ForMessage<MotorTechPb>(114u, MotorTechPb.Parser);

	private readonly RepeatedField<MotorTechPb> tech_ = new RepeatedField<MotorTechPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TreeId
	{
		get
		{
			return treeId_;
		}
		set
		{
			treeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorTechPb> Tech => tech_;

	public static MotorLockedTechUpdateNotify Create()
	{
		return new MotorLockedTechUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorLockedTechUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorLockedTechUpdateNotify(MotorLockedTechUpdateNotify other)
		: this()
	{
		treeId_ = other.treeId_;
		tech_ = other.tech_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorLockedTechUpdateNotify Clone()
	{
		return new MotorLockedTechUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorLockedTechUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorLockedTechUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreeId != other.TreeId)
		{
			return false;
		}
		if (!tech_.Equals(other.tech_))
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
		if (TreeId != 0)
		{
			num ^= TreeId.GetHashCode();
		}
		num ^= ((object)tech_).GetHashCode();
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
		if (TreeId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(TreeId);
		}
		tech_.WriteTo(ref output, _repeated_tech_codec);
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
		if (TreeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreeId);
		}
		num += tech_.CalculateSize(_repeated_tech_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorLockedTechUpdateNotify other)
	{
		if (other != null)
		{
			if (other.TreeId != 0)
			{
				TreeId = other.TreeId;
			}
			tech_.Add((IEnumerable<MotorTechPb>)other.tech_);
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
			case 56u:
				TreeId = input.ReadInt32();
				break;
			case 114u:
				tech_.AddEntriesFrom(ref input, _repeated_tech_codec);
				break;
			}
		}
	}
}
