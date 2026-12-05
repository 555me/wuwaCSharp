using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class VisionSkillComponentPb : IMessage<VisionSkillComponentPb>, IMessage, IEquatable<VisionSkillComponentPb>, IDeepCloneable<VisionSkillComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int VisionSkillInfosFieldNumber = 1;

	private static readonly FieldCodec<VisionSkillInformation> _repeated_visionSkillInfos_codec = FieldCodec.ForMessage<VisionSkillInformation>(10u, VisionSkillInformation.Parser);

	private readonly RepeatedField<VisionSkillInformation> visionSkillInfos_ = new RepeatedField<VisionSkillInformation>();

	public const int PhantomSkillInfoFieldNumber = 2;

	private VisionSkillInformation phantomSkillInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static VisionSkillComponentPb Create()
	{
		return new VisionSkillComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionSkillComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionSkillComponentPb(VisionSkillComponentPb other)
		: this()
	{
		visionSkillInfos_ = other.visionSkillInfos_.Clone();
		phantomSkillInfo_ = ((other.phantomSkillInfo_ != null) ? other.phantomSkillInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionSkillComponentPb Clone()
	{
		return new VisionSkillComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VisionSkillComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VisionSkillComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		visionSkillInfos_.WriteTo(ref output, _repeated_visionSkillInfos_codec);
		if (phantomSkillInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)PhantomSkillInfo);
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
	public void MergeFrom(VisionSkillComponentPb other)
	{
		if (other == null)
		{
			return;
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
			case 10u:
				visionSkillInfos_.AddEntriesFrom(ref input, _repeated_visionSkillInfos_codec);
				break;
			case 18u:
				if (phantomSkillInfo_ == null)
				{
					PhantomSkillInfo = new VisionSkillInformation();
				}
				input.ReadMessage((IMessage)(object)PhantomSkillInfo);
				break;
			}
		}
	}
}
