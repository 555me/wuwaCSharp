using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResGainDataTotalNotify)]
public sealed class RogueResGainDataTotalNotify : IMessage<RogueResGainDataTotalNotify>, IMessage, IEquatable<RogueResGainDataTotalNotify>, IDeepCloneable<RogueResGainDataTotalNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RogueResGainDatasFieldNumber = 5;

	private static readonly FieldCodec<RogueResGainData> _repeated_rogueResGainDatas_codec = FieldCodec.ForMessage<RogueResGainData>(42u, RogueResGainData.Parser);

	private readonly RepeatedField<RogueResGainData> rogueResGainDatas_ = new RepeatedField<RogueResGainData>();

	public const int ElementUnitsFieldNumber = 8;

	private static readonly FieldCodec<ElementUnit> _repeated_elementUnits_codec = FieldCodec.ForMessage<ElementUnit>(66u, ElementUnit.Parser);

	private readonly RepeatedField<ElementUnit> elementUnits_ = new RepeatedField<ElementUnit>();

	public const int RoleBondInfosFieldNumber = 14;

	private static readonly FieldCodec<RoleBondInfo> _repeated_roleBondInfos_codec = FieldCodec.ForMessage<RoleBondInfo>(114u, RoleBondInfo.Parser);

	private readonly RepeatedField<RoleBondInfo> roleBondInfos_ = new RepeatedField<RoleBondInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueResGainData> RogueResGainDatas => rogueResGainDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ElementUnit> ElementUnits => elementUnits_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleBondInfo> RoleBondInfos => roleBondInfos_;

	public static RogueResGainDataTotalNotify Create()
	{
		return new RogueResGainDataTotalNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGainDataTotalNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGainDataTotalNotify(RogueResGainDataTotalNotify other)
		: this()
	{
		rogueResGainDatas_ = other.rogueResGainDatas_.Clone();
		elementUnits_ = other.elementUnits_.Clone();
		roleBondInfos_ = other.roleBondInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGainDataTotalNotify Clone()
	{
		return new RogueResGainDataTotalNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResGainDataTotalNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResGainDataTotalNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rogueResGainDatas_.Equals(other.rogueResGainDatas_))
		{
			return false;
		}
		if (!elementUnits_.Equals(other.elementUnits_))
		{
			return false;
		}
		if (!roleBondInfos_.Equals(other.roleBondInfos_))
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
		num ^= ((object)rogueResGainDatas_).GetHashCode();
		num ^= ((object)elementUnits_).GetHashCode();
		num ^= ((object)roleBondInfos_).GetHashCode();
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
		rogueResGainDatas_.WriteTo(ref output, _repeated_rogueResGainDatas_codec);
		elementUnits_.WriteTo(ref output, _repeated_elementUnits_codec);
		roleBondInfos_.WriteTo(ref output, _repeated_roleBondInfos_codec);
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
		num += rogueResGainDatas_.CalculateSize(_repeated_rogueResGainDatas_codec);
		num += elementUnits_.CalculateSize(_repeated_elementUnits_codec);
		num += roleBondInfos_.CalculateSize(_repeated_roleBondInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResGainDataTotalNotify other)
	{
		if (other != null)
		{
			rogueResGainDatas_.Add((IEnumerable<RogueResGainData>)other.rogueResGainDatas_);
			elementUnits_.Add((IEnumerable<ElementUnit>)other.elementUnits_);
			roleBondInfos_.Add((IEnumerable<RoleBondInfo>)other.roleBondInfos_);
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
			case 42u:
				rogueResGainDatas_.AddEntriesFrom(ref input, _repeated_rogueResGainDatas_codec);
				break;
			case 66u:
				elementUnits_.AddEntriesFrom(ref input, _repeated_elementUnits_codec);
				break;
			case 114u:
				roleBondInfos_.AddEntriesFrom(ref input, _repeated_roleBondInfos_codec);
				break;
			}
		}
	}
}
