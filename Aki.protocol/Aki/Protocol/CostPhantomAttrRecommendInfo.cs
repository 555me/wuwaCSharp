using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CostPhantomAttrRecommendInfo : IMessage<CostPhantomAttrRecommendInfo>, IMessage, IEquatable<CostPhantomAttrRecommendInfo>, IDeepCloneable<CostPhantomAttrRecommendInfo>, IBufferMessage
{
	private static readonly MessageParser<CostPhantomAttrRecommendInfo> _parser = new MessageParser<CostPhantomAttrRecommendInfo>((Func<CostPhantomAttrRecommendInfo>)(() => new CostPhantomAttrRecommendInfo()));

	private UnknownFieldSet _unknownFields;

	public const int CostFieldNumber = 1;

	private int cost_;

	public const int MainAttrRecommendInfosFieldNumber = 2;

	private static readonly FieldCodec<PhantomAttrRecommendInfo> _repeated_mainAttrRecommendInfos_codec = FieldCodec.ForMessage<PhantomAttrRecommendInfo>(18u, PhantomAttrRecommendInfo.Parser);

	private readonly RepeatedField<PhantomAttrRecommendInfo> mainAttrRecommendInfos_ = new RepeatedField<PhantomAttrRecommendInfo>();

	public const int ViceAttrRecommendInfosFieldNumber = 3;

	private static readonly FieldCodec<PhantomAttrRecommendInfo> _repeated_viceAttrRecommendInfos_codec = FieldCodec.ForMessage<PhantomAttrRecommendInfo>(26u, PhantomAttrRecommendInfo.Parser);

	private readonly RepeatedField<PhantomAttrRecommendInfo> viceAttrRecommendInfos_ = new RepeatedField<PhantomAttrRecommendInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CostPhantomAttrRecommendInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Cost
	{
		get
		{
			return cost_;
		}
		set
		{
			cost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomAttrRecommendInfo> MainAttrRecommendInfos => mainAttrRecommendInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomAttrRecommendInfo> ViceAttrRecommendInfos => viceAttrRecommendInfos_;

	public static CostPhantomAttrRecommendInfo Create()
	{
		return new CostPhantomAttrRecommendInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CostPhantomAttrRecommendInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CostPhantomAttrRecommendInfo(CostPhantomAttrRecommendInfo other)
		: this()
	{
		cost_ = other.cost_;
		mainAttrRecommendInfos_ = other.mainAttrRecommendInfos_.Clone();
		viceAttrRecommendInfos_ = other.viceAttrRecommendInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CostPhantomAttrRecommendInfo Clone()
	{
		return new CostPhantomAttrRecommendInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CostPhantomAttrRecommendInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CostPhantomAttrRecommendInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Cost != other.Cost)
		{
			return false;
		}
		if (!mainAttrRecommendInfos_.Equals(other.mainAttrRecommendInfos_))
		{
			return false;
		}
		if (!viceAttrRecommendInfos_.Equals(other.viceAttrRecommendInfos_))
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
		if (Cost != 0)
		{
			num ^= Cost.GetHashCode();
		}
		num ^= ((object)mainAttrRecommendInfos_).GetHashCode();
		num ^= ((object)viceAttrRecommendInfos_).GetHashCode();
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
		if (Cost != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Cost);
		}
		mainAttrRecommendInfos_.WriteTo(ref output, _repeated_mainAttrRecommendInfos_codec);
		viceAttrRecommendInfos_.WriteTo(ref output, _repeated_viceAttrRecommendInfos_codec);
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
		if (Cost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cost);
		}
		num += mainAttrRecommendInfos_.CalculateSize(_repeated_mainAttrRecommendInfos_codec);
		num += viceAttrRecommendInfos_.CalculateSize(_repeated_viceAttrRecommendInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CostPhantomAttrRecommendInfo other)
	{
		if (other != null)
		{
			if (other.Cost != 0)
			{
				Cost = other.Cost;
			}
			mainAttrRecommendInfos_.Add((IEnumerable<PhantomAttrRecommendInfo>)other.mainAttrRecommendInfos_);
			viceAttrRecommendInfos_.Add((IEnumerable<PhantomAttrRecommendInfo>)other.viceAttrRecommendInfos_);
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
				Cost = input.ReadInt32();
				break;
			case 18u:
				mainAttrRecommendInfos_.AddEntriesFrom(ref input, _repeated_mainAttrRecommendInfos_codec);
				break;
			case 26u:
				viceAttrRecommendInfos_.AddEntriesFrom(ref input, _repeated_viceAttrRecommendInfos_codec);
				break;
			}
		}
	}
}
