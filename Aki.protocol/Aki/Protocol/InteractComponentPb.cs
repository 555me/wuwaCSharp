using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InteractComponentPb : IMessage<InteractComponentPb>, IMessage, IEquatable<InteractComponentPb>, IDeepCloneable<InteractComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DynamicInteractInfosFieldNumber = 1;

	private static readonly FieldCodec<DynamicInteractInfo> _repeated_dynamicInteractInfos_codec = FieldCodec.ForMessage<DynamicInteractInfo>(10u, DynamicInteractInfo.Parser);

	private readonly RepeatedField<DynamicInteractInfo> dynamicInteractInfos_ = new RepeatedField<DynamicInteractInfo>();

	public const int RandomInteractIndexFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_randomInteractIndex_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> randomInteractIndex_ = new RepeatedField<int>();

	public const int InteractingFieldNumber = 3;

	private bool interacting_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DynamicInteractInfo> DynamicInteractInfos => dynamicInteractInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RandomInteractIndex => randomInteractIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Interacting
	{
		get
		{
			return interacting_;
		}
		set
		{
			interacting_ = value;
		}
	}

	public static InteractComponentPb Create()
	{
		return new InteractComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InteractComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InteractComponentPb(InteractComponentPb other)
		: this()
	{
		dynamicInteractInfos_ = other.dynamicInteractInfos_.Clone();
		randomInteractIndex_ = other.randomInteractIndex_.Clone();
		interacting_ = other.interacting_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InteractComponentPb Clone()
	{
		return new InteractComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InteractComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InteractComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!dynamicInteractInfos_.Equals(other.dynamicInteractInfos_))
		{
			return false;
		}
		if (!randomInteractIndex_.Equals(other.randomInteractIndex_))
		{
			return false;
		}
		if (Interacting != other.Interacting)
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
		num ^= ((object)dynamicInteractInfos_).GetHashCode();
		num ^= ((object)randomInteractIndex_).GetHashCode();
		if (Interacting)
		{
			num ^= Interacting.GetHashCode();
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
		dynamicInteractInfos_.WriteTo(ref output, _repeated_dynamicInteractInfos_codec);
		randomInteractIndex_.WriteTo(ref output, _repeated_randomInteractIndex_codec);
		if (Interacting)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Interacting);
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
		num += dynamicInteractInfos_.CalculateSize(_repeated_dynamicInteractInfos_codec);
		num += randomInteractIndex_.CalculateSize(_repeated_randomInteractIndex_codec);
		if (Interacting)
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
	public void MergeFrom(InteractComponentPb other)
	{
		if (other != null)
		{
			dynamicInteractInfos_.Add((IEnumerable<DynamicInteractInfo>)other.dynamicInteractInfos_);
			randomInteractIndex_.Add((IEnumerable<int>)other.randomInteractIndex_);
			if (other.Interacting)
			{
				Interacting = other.Interacting;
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
			case 10u:
				dynamicInteractInfos_.AddEntriesFrom(ref input, _repeated_dynamicInteractInfos_codec);
				break;
			case 16u:
			case 18u:
				randomInteractIndex_.AddEntriesFrom(ref input, _repeated_randomInteractIndex_codec);
				break;
			case 24u:
				Interacting = input.ReadBool();
				break;
			}
		}
	}
}
