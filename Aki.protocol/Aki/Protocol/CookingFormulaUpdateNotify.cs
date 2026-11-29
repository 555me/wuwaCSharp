using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CookingFormulaUpdateNotify)]
public sealed class CookingFormulaUpdateNotify : IMessage<CookingFormulaUpdateNotify>, IMessage, IEquatable<CookingFormulaUpdateNotify>, IDeepCloneable<CookingFormulaUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FoodFormulaInfosFieldNumber = 13;

	private static readonly FieldCodec<SingleFoodFormulaInfo> _repeated_foodFormulaInfos_codec = FieldCodec.ForMessage<SingleFoodFormulaInfo>(106u, SingleFoodFormulaInfo.Parser);

	private readonly RepeatedField<SingleFoodFormulaInfo> foodFormulaInfos_ = new RepeatedField<SingleFoodFormulaInfo>();

	public const int ProcessedFoodFormulaInfosFieldNumber = 9;

	private static readonly FieldCodec<SingleProcessedFoodFormulaInfo> _repeated_processedFoodFormulaInfos_codec = FieldCodec.ForMessage<SingleProcessedFoodFormulaInfo>(74u, SingleProcessedFoodFormulaInfo.Parser);

	private readonly RepeatedField<SingleProcessedFoodFormulaInfo> processedFoodFormulaInfos_ = new RepeatedField<SingleProcessedFoodFormulaInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SingleFoodFormulaInfo> FoodFormulaInfos => foodFormulaInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SingleProcessedFoodFormulaInfo> ProcessedFoodFormulaInfos => processedFoodFormulaInfos_;

	public static CookingFormulaUpdateNotify Create()
	{
		return new CookingFormulaUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookingFormulaUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookingFormulaUpdateNotify(CookingFormulaUpdateNotify other)
		: this()
	{
		foodFormulaInfos_ = other.foodFormulaInfos_.Clone();
		processedFoodFormulaInfos_ = other.processedFoodFormulaInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookingFormulaUpdateNotify Clone()
	{
		return new CookingFormulaUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CookingFormulaUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CookingFormulaUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!foodFormulaInfos_.Equals(other.foodFormulaInfos_))
		{
			return false;
		}
		if (!processedFoodFormulaInfos_.Equals(other.processedFoodFormulaInfos_))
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
		num ^= ((object)foodFormulaInfos_).GetHashCode();
		num ^= ((object)processedFoodFormulaInfos_).GetHashCode();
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
		processedFoodFormulaInfos_.WriteTo(ref output, _repeated_processedFoodFormulaInfos_codec);
		foodFormulaInfos_.WriteTo(ref output, _repeated_foodFormulaInfos_codec);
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
		num += foodFormulaInfos_.CalculateSize(_repeated_foodFormulaInfos_codec);
		num += processedFoodFormulaInfos_.CalculateSize(_repeated_processedFoodFormulaInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CookingFormulaUpdateNotify other)
	{
		if (other != null)
		{
			foodFormulaInfos_.Add((IEnumerable<SingleFoodFormulaInfo>)other.foodFormulaInfos_);
			processedFoodFormulaInfos_.Add((IEnumerable<SingleProcessedFoodFormulaInfo>)other.processedFoodFormulaInfos_);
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
			case 74u:
				processedFoodFormulaInfos_.AddEntriesFrom(ref input, _repeated_processedFoodFormulaInfos_codec);
				break;
			case 106u:
				foodFormulaInfos_.AddEntriesFrom(ref input, _repeated_foodFormulaInfos_codec);
				break;
			}
		}
	}
}
