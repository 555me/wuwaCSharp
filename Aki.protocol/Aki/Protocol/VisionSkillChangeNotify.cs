using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.VisionSkillChangeNotify)]
public sealed class VisionSkillChangeNotify : IMessage<VisionSkillChangeNotify>, IMessage, IEquatable<VisionSkillChangeNotify>, IDeepCloneable<VisionSkillChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 14;

	private long entityId_;

	public const int VisionSkillInfosFieldNumber = 9;

	private static readonly FieldCodec<VisionSkillInformation> _repeated_visionSkillInfos_codec = FieldCodec.ForMessage<VisionSkillInformation>(74u, VisionSkillInformation.Parser);

	private readonly RepeatedField<VisionSkillInformation> visionSkillInfos_ = new RepeatedField<VisionSkillInformation>();

	public const int PhantomSkillInfoFieldNumber = 8;

	private VisionSkillInformation phantomSkillInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<VisionSkillInformation> VisionSkillInfos => visionSkillInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionSkillInformation PhantomSkillInfo
	{
		get
		{
			return phantomSkillInfo_;
		}
		set
		{
			phantomSkillInfo_ = value;
		}
	}

	public static VisionSkillChangeNotify Create()
	{
		return new VisionSkillChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionSkillChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionSkillChangeNotify(VisionSkillChangeNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		visionSkillInfos_ = other.visionSkillInfos_.Clone();
		phantomSkillInfo_ = ((other.phantomSkillInfo_ != null) ? other.phantomSkillInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionSkillChangeNotify Clone()
	{
		return new VisionSkillChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VisionSkillChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VisionSkillChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (!visionSkillInfos_.Equals(other.visionSkillInfos_))
		{
			return false;
		}
		if (!object.Equals(PhantomSkillInfo, other.PhantomSkillInfo))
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		num ^= ((object)visionSkillInfos_).GetHashCode();
		if (phantomSkillInfo_ != null)
		{
			num ^= PhantomSkillInfo.GetHashCode();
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
		if (phantomSkillInfo_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)PhantomSkillInfo);
		}
		visionSkillInfos_.WriteTo(ref output, _repeated_visionSkillInfos_codec);
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(EntityId);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		num += visionSkillInfos_.CalculateSize(_repeated_visionSkillInfos_codec);
		if (phantomSkillInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomSkillInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VisionSkillChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		visionSkillInfos_.Add((IEnumerable<VisionSkillInformation>)other.visionSkillInfos_);
		if (other.phantomSkillInfo_ != null)
		{
			if (phantomSkillInfo_ == null)
			{
				PhantomSkillInfo = new VisionSkillInformation();
			}
			PhantomSkillInfo.MergeFrom(other.PhantomSkillInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 66u:
				if (phantomSkillInfo_ == null)
				{
					PhantomSkillInfo = new VisionSkillInformation();
				}
				input.ReadMessage((IMessage)(object)PhantomSkillInfo);
				break;
			case 74u:
				visionSkillInfos_.AddEntriesFrom(ref input, _repeated_visionSkillInfos_codec);
				break;
			case 112u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
