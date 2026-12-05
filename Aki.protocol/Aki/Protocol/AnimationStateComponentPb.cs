using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AnimationStateComponentPb : IMessage<AnimationStateComponentPb>, IMessage, IEquatable<AnimationStateComponentPb>, IDeepCloneable<AnimationStateComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AnimationStatesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_animationStates_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> animationStates_ = new RepeatedField<int>();

	public const int SpecialStatesFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_specialStates_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> specialStates_ = new RepeatedField<int>();

	public const int BoneVisibleDatasFieldNumber = 3;

	private static readonly FieldCodec<BoneVisibleData> _repeated_boneVisibleDatas_codec = FieldCodec.ForMessage<BoneVisibleData>(26u, BoneVisibleData.Parser);

	private readonly RepeatedField<BoneVisibleData> boneVisibleDatas_ = new RepeatedField<BoneVisibleData>();

	public const int AnimationTagsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_animationTags_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> animationTags_ = new RepeatedField<int>();

	public const int ModelIdFieldNumber = 5;

	private int modelId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AnimationStates => animationStates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SpecialStates => specialStates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BoneVisibleData> BoneVisibleDatas => boneVisibleDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AnimationTags => animationTags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ModelId
	{
		get
		{
			return modelId_;
		}
		set
		{
			modelId_ = value;
		}
	}

	public static AnimationStateComponentPb Create()
	{
		return new AnimationStateComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateComponentPb(AnimationStateComponentPb other)
		: this()
	{
		animationStates_ = other.animationStates_.Clone();
		specialStates_ = other.specialStates_.Clone();
		boneVisibleDatas_ = other.boneVisibleDatas_.Clone();
		animationTags_ = other.animationTags_.Clone();
		modelId_ = other.modelId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateComponentPb Clone()
	{
		return new AnimationStateComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AnimationStateComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AnimationStateComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!animationStates_.Equals(other.animationStates_))
		{
			return false;
		}
		if (!specialStates_.Equals(other.specialStates_))
		{
			return false;
		}
		if (!boneVisibleDatas_.Equals(other.boneVisibleDatas_))
		{
			return false;
		}
		if (!animationTags_.Equals(other.animationTags_))
		{
			return false;
		}
		if (ModelId != other.ModelId)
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
		num ^= ((object)animationStates_).GetHashCode();
		num ^= ((object)specialStates_).GetHashCode();
		num ^= ((object)boneVisibleDatas_).GetHashCode();
		num ^= ((object)animationTags_).GetHashCode();
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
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
		animationStates_.WriteTo(ref output, _repeated_animationStates_codec);
		specialStates_.WriteTo(ref output, _repeated_specialStates_codec);
		boneVisibleDatas_.WriteTo(ref output, _repeated_boneVisibleDatas_codec);
		animationTags_.WriteTo(ref output, _repeated_animationTags_codec);
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ModelId);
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
		num += animationStates_.CalculateSize(_repeated_animationStates_codec);
		num += specialStates_.CalculateSize(_repeated_specialStates_codec);
		num += boneVisibleDatas_.CalculateSize(_repeated_boneVisibleDatas_codec);
		num += animationTags_.CalculateSize(_repeated_animationTags_codec);
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AnimationStateComponentPb other)
	{
		if (other != null)
		{
			animationStates_.Add((IEnumerable<int>)other.animationStates_);
			specialStates_.Add((IEnumerable<int>)other.specialStates_);
			boneVisibleDatas_.Add((IEnumerable<BoneVisibleData>)other.boneVisibleDatas_);
			animationTags_.Add((IEnumerable<int>)other.animationTags_);
			if (other.ModelId != 0)
			{
				ModelId = other.ModelId;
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
				animationStates_.AddEntriesFrom(ref input, _repeated_animationStates_codec);
				break;
			case 16u:
			case 18u:
				specialStates_.AddEntriesFrom(ref input, _repeated_specialStates_codec);
				break;
			case 26u:
				boneVisibleDatas_.AddEntriesFrom(ref input, _repeated_boneVisibleDatas_codec);
				break;
			case 32u:
			case 34u:
				animationTags_.AddEntriesFrom(ref input, _repeated_animationTags_codec);
				break;
			case 40u:
				ModelId = input.ReadInt32();
				break;
			}
		}
	}
}
