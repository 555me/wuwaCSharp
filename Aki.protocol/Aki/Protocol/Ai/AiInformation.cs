using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Ai;

public sealed class AiInformation : IMessage<AiInformation>, IMessage, IEquatable<AiInformation>, IDeepCloneable<AiInformation>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AiBlackboardsFieldNumber = 1;

	private static readonly FieldCodec<BlackboardParam> _repeated_aiBlackboards_codec = FieldCodec.ForMessage<BlackboardParam>(10u, BlackboardParam.Parser);

	private readonly RepeatedField<BlackboardParam> aiBlackboards_ = new RepeatedField<BlackboardParam>();

	public const int HateListFieldNumber = 2;

	private static readonly FieldCodec<AiHateEntity> _repeated_hateList_codec = FieldCodec.ForMessage<AiHateEntity>(18u, AiHateEntity.Parser);

	private readonly RepeatedField<AiHateEntity> hateList_ = new RepeatedField<AiHateEntity>();

	public const int AiBlackboardCdFieldNumber = 3;

	private static readonly FieldCodec<Int2Long> _repeated_aiBlackboardCd_codec = FieldCodec.ForMessage<Int2Long>(26u, Int2Long.Parser);

	private readonly RepeatedField<Int2Long> aiBlackboardCd_ = new RepeatedField<Int2Long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BlackboardParam> AiBlackboards => aiBlackboards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AiHateEntity> HateList => hateList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Int2Long> AiBlackboardCd => aiBlackboardCd_;

	public static AiInformation Create()
	{
		return new AiInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiInformation(AiInformation other)
		: this()
	{
		aiBlackboards_ = other.aiBlackboards_.Clone();
		hateList_ = other.hateList_.Clone();
		aiBlackboardCd_ = other.aiBlackboardCd_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiInformation Clone()
	{
		return new AiInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AiInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AiInformation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!aiBlackboards_.Equals(other.aiBlackboards_))
		{
			return false;
		}
		if (!hateList_.Equals(other.hateList_))
		{
			return false;
		}
		if (!aiBlackboardCd_.Equals(other.aiBlackboardCd_))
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
		num ^= ((object)aiBlackboards_).GetHashCode();
		num ^= ((object)hateList_).GetHashCode();
		num ^= ((object)aiBlackboardCd_).GetHashCode();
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
		aiBlackboards_.WriteTo(ref output, _repeated_aiBlackboards_codec);
		hateList_.WriteTo(ref output, _repeated_hateList_codec);
		aiBlackboardCd_.WriteTo(ref output, _repeated_aiBlackboardCd_codec);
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
		num += aiBlackboards_.CalculateSize(_repeated_aiBlackboards_codec);
		num += hateList_.CalculateSize(_repeated_hateList_codec);
		num += aiBlackboardCd_.CalculateSize(_repeated_aiBlackboardCd_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AiInformation other)
	{
		if (other != null)
		{
			aiBlackboards_.Add((IEnumerable<BlackboardParam>)other.aiBlackboards_);
			hateList_.Add((IEnumerable<AiHateEntity>)other.hateList_);
			aiBlackboardCd_.Add((IEnumerable<Int2Long>)other.aiBlackboardCd_);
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
				aiBlackboards_.AddEntriesFrom(ref input, _repeated_aiBlackboards_codec);
				break;
			case 18u:
				hateList_.AddEntriesFrom(ref input, _repeated_hateList_codec);
				break;
			case 26u:
				aiBlackboardCd_.AddEntriesFrom(ref input, _repeated_aiBlackboardCd_codec);
				break;
			}
		}
	}
}
