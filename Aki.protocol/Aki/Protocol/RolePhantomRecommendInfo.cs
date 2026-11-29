using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RolePhantomRecommendInfo : IMessage<RolePhantomRecommendInfo>, IMessage, IEquatable<RolePhantomRecommendInfo>, IDeepCloneable<RolePhantomRecommendInfo>, IBufferMessage
{
	private static readonly MessageParser<RolePhantomRecommendInfo> _parser = new MessageParser<RolePhantomRecommendInfo>((Func<RolePhantomRecommendInfo>)(() => new RolePhantomRecommendInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomFetterRecommendInfosFieldNumber = 1;

	private static readonly FieldCodec<PhantomFetterRecommendInfo> _repeated_phantomFetterRecommendInfos_codec = FieldCodec.ForMessage<PhantomFetterRecommendInfo>(10u, PhantomFetterRecommendInfo.Parser);

	private readonly RepeatedField<PhantomFetterRecommendInfo> phantomFetterRecommendInfos_ = new RepeatedField<PhantomFetterRecommendInfo>();

	public const int CostPhantomAttrRecommendInfosFieldNumber = 2;

	private static readonly FieldCodec<CostPhantomAttrRecommendInfo> _repeated_costPhantomAttrRecommendInfos_codec = FieldCodec.ForMessage<CostPhantomAttrRecommendInfo>(18u, CostPhantomAttrRecommendInfo.Parser);

	private readonly RepeatedField<CostPhantomAttrRecommendInfo> costPhantomAttrRecommendInfos_ = new RepeatedField<CostPhantomAttrRecommendInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RolePhantomRecommendInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomFetterRecommendInfo> PhantomFetterRecommendInfos => phantomFetterRecommendInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CostPhantomAttrRecommendInfo> CostPhantomAttrRecommendInfos => costPhantomAttrRecommendInfos_;

	public static RolePhantomRecommendInfo Create()
	{
		return new RolePhantomRecommendInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePhantomRecommendInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePhantomRecommendInfo(RolePhantomRecommendInfo other)
		: this()
	{
		phantomFetterRecommendInfos_ = other.phantomFetterRecommendInfos_.Clone();
		costPhantomAttrRecommendInfos_ = other.costPhantomAttrRecommendInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePhantomRecommendInfo Clone()
	{
		return new RolePhantomRecommendInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RolePhantomRecommendInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RolePhantomRecommendInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomFetterRecommendInfos_.Equals(other.phantomFetterRecommendInfos_))
		{
			return false;
		}
		if (!costPhantomAttrRecommendInfos_.Equals(other.costPhantomAttrRecommendInfos_))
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
		num ^= ((object)phantomFetterRecommendInfos_).GetHashCode();
		num ^= ((object)costPhantomAttrRecommendInfos_).GetHashCode();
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
		phantomFetterRecommendInfos_.WriteTo(ref output, _repeated_phantomFetterRecommendInfos_codec);
		costPhantomAttrRecommendInfos_.WriteTo(ref output, _repeated_costPhantomAttrRecommendInfos_codec);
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
		num += phantomFetterRecommendInfos_.CalculateSize(_repeated_phantomFetterRecommendInfos_codec);
		num += costPhantomAttrRecommendInfos_.CalculateSize(_repeated_costPhantomAttrRecommendInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RolePhantomRecommendInfo other)
	{
		if (other != null)
		{
			phantomFetterRecommendInfos_.Add((IEnumerable<PhantomFetterRecommendInfo>)other.phantomFetterRecommendInfos_);
			costPhantomAttrRecommendInfos_.Add((IEnumerable<CostPhantomAttrRecommendInfo>)other.costPhantomAttrRecommendInfos_);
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
				phantomFetterRecommendInfos_.AddEntriesFrom(ref input, _repeated_phantomFetterRecommendInfos_codec);
				break;
			case 18u:
				costPhantomAttrRecommendInfos_.AddEntriesFrom(ref input, _repeated_costPhantomAttrRecommendInfos_codec);
				break;
			}
		}
	}
}
