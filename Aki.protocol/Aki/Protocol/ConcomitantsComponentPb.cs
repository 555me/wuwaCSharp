using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ConcomitantsComponentPb : IMessage<ConcomitantsComponentPb>, IMessage, IEquatable<ConcomitantsComponentPb>, IDeepCloneable<ConcomitantsComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int VisionEntityIdsFieldNumber = 1;

	private static readonly FieldCodec<long> _repeated_visionEntityIds_codec = FieldCodec.ForInt64(10u);

	private readonly RepeatedField<long> visionEntityIds_ = new RepeatedField<long>();

	public const int CustomEntityIdsFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_customEntityIds_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> customEntityIds_ = new RepeatedField<long>();

	public const int PhantomRoleEidFieldNumber = 3;

	private long phantomRoleEid_;

	public const int WeakVisionEidFieldNumber = 4;

	private long weakVisionEid_;

	public const int CloneEntityIdFieldNumber = 5;

	private long cloneEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> VisionEntityIds => visionEntityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> CustomEntityIds => customEntityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PhantomRoleEid
	{
		get
		{
			return phantomRoleEid_;
		}
		set
		{
			phantomRoleEid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long WeakVisionEid
	{
		get
		{
			return weakVisionEid_;
		}
		set
		{
			weakVisionEid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CloneEntityId
	{
		get
		{
			return cloneEntityId_;
		}
		set
		{
			cloneEntityId_ = value;
		}
	}

	public static ConcomitantsComponentPb Create()
	{
		return new ConcomitantsComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConcomitantsComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConcomitantsComponentPb(ConcomitantsComponentPb other)
		: this()
	{
		visionEntityIds_ = other.visionEntityIds_.Clone();
		customEntityIds_ = other.customEntityIds_.Clone();
		phantomRoleEid_ = other.phantomRoleEid_;
		weakVisionEid_ = other.weakVisionEid_;
		cloneEntityId_ = other.cloneEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConcomitantsComponentPb Clone()
	{
		return new ConcomitantsComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConcomitantsComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConcomitantsComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!visionEntityIds_.Equals(other.visionEntityIds_))
		{
			return false;
		}
		if (!customEntityIds_.Equals(other.customEntityIds_))
		{
			return false;
		}
		if (PhantomRoleEid != other.PhantomRoleEid)
		{
			return false;
		}
		if (WeakVisionEid != other.WeakVisionEid)
		{
			return false;
		}
		if (CloneEntityId != other.CloneEntityId)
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
		num ^= ((object)visionEntityIds_).GetHashCode();
		num ^= ((object)customEntityIds_).GetHashCode();
		if (PhantomRoleEid != 0L)
		{
			num ^= PhantomRoleEid.GetHashCode();
		}
		if (WeakVisionEid != 0L)
		{
			num ^= WeakVisionEid.GetHashCode();
		}
		if (CloneEntityId != 0L)
		{
			num ^= CloneEntityId.GetHashCode();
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
		visionEntityIds_.WriteTo(ref output, _repeated_visionEntityIds_codec);
		customEntityIds_.WriteTo(ref output, _repeated_customEntityIds_codec);
		if (PhantomRoleEid != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(PhantomRoleEid);
		}
		if (WeakVisionEid != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(WeakVisionEid);
		}
		if (CloneEntityId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(CloneEntityId);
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
		num += visionEntityIds_.CalculateSize(_repeated_visionEntityIds_codec);
		num += customEntityIds_.CalculateSize(_repeated_customEntityIds_codec);
		if (PhantomRoleEid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PhantomRoleEid);
		}
		if (WeakVisionEid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(WeakVisionEid);
		}
		if (CloneEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CloneEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConcomitantsComponentPb other)
	{
		if (other != null)
		{
			visionEntityIds_.Add((IEnumerable<long>)other.visionEntityIds_);
			customEntityIds_.Add((IEnumerable<long>)other.customEntityIds_);
			if (other.PhantomRoleEid != 0L)
			{
				PhantomRoleEid = other.PhantomRoleEid;
			}
			if (other.WeakVisionEid != 0L)
			{
				WeakVisionEid = other.WeakVisionEid;
			}
			if (other.CloneEntityId != 0L)
			{
				CloneEntityId = other.CloneEntityId;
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
			case 10u:
				visionEntityIds_.AddEntriesFrom(ref input, _repeated_visionEntityIds_codec);
				break;
			case 16u:
			case 18u:
				customEntityIds_.AddEntriesFrom(ref input, _repeated_customEntityIds_codec);
				break;
			case 24u:
				PhantomRoleEid = input.ReadInt64();
				break;
			case 32u:
				WeakVisionEid = input.ReadInt64();
				break;
			case 40u:
				CloneEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
