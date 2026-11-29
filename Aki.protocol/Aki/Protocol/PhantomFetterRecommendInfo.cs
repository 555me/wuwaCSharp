using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomFetterRecommendInfo : IMessage<PhantomFetterRecommendInfo>, IMessage, IEquatable<PhantomFetterRecommendInfo>, IDeepCloneable<PhantomFetterRecommendInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomFetterRecommendInfo> _parser = new MessageParser<PhantomFetterRecommendInfo>((Func<PhantomFetterRecommendInfo>)(() => new PhantomFetterRecommendInfo()));

	private UnknownFieldSet _unknownFields;

	public const int UsageFieldNumber = 2;

	private int usage_;

	public const int PhantomFetterGroupInfosFieldNumber = 3;

	private static readonly FieldCodec<PhantomFetterGroupInfo> _repeated_phantomFetterGroupInfos_codec = FieldCodec.ForMessage<PhantomFetterGroupInfo>(26u, PhantomFetterGroupInfo.Parser);

	private readonly RepeatedField<PhantomFetterGroupInfo> phantomFetterGroupInfos_ = new RepeatedField<PhantomFetterGroupInfo>();

	public const int CostCombinationInfosFieldNumber = 4;

	private static readonly FieldCodec<CostCombinationInfo> _repeated_costCombinationInfos_codec = FieldCodec.ForMessage<CostCombinationInfo>(34u, CostCombinationInfo.Parser);

	private readonly RepeatedField<CostCombinationInfo> costCombinationInfos_ = new RepeatedField<CostCombinationInfo>();

	public const int MainPhantomRecommendInfosFieldNumber = 5;

	private static readonly FieldCodec<MainPhantomRecommendInfo> _repeated_mainPhantomRecommendInfos_codec = FieldCodec.ForMessage<MainPhantomRecommendInfo>(42u, MainPhantomRecommendInfo.Parser);

	private readonly RepeatedField<MainPhantomRecommendInfo> mainPhantomRecommendInfos_ = new RepeatedField<MainPhantomRecommendInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomFetterRecommendInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Usage
	{
		get
		{
			return usage_;
		}
		set
		{
			usage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomFetterGroupInfo> PhantomFetterGroupInfos => phantomFetterGroupInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CostCombinationInfo> CostCombinationInfos => costCombinationInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MainPhantomRecommendInfo> MainPhantomRecommendInfos => mainPhantomRecommendInfos_;

	public static PhantomFetterRecommendInfo Create()
	{
		return new PhantomFetterRecommendInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomFetterRecommendInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomFetterRecommendInfo(PhantomFetterRecommendInfo other)
		: this()
	{
		usage_ = other.usage_;
		phantomFetterGroupInfos_ = other.phantomFetterGroupInfos_.Clone();
		costCombinationInfos_ = other.costCombinationInfos_.Clone();
		mainPhantomRecommendInfos_ = other.mainPhantomRecommendInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomFetterRecommendInfo Clone()
	{
		return new PhantomFetterRecommendInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomFetterRecommendInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomFetterRecommendInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Usage != other.Usage)
		{
			return false;
		}
		if (!phantomFetterGroupInfos_.Equals(other.phantomFetterGroupInfos_))
		{
			return false;
		}
		if (!costCombinationInfos_.Equals(other.costCombinationInfos_))
		{
			return false;
		}
		if (!mainPhantomRecommendInfos_.Equals(other.mainPhantomRecommendInfos_))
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
		if (Usage != 0)
		{
			num ^= Usage.GetHashCode();
		}
		num ^= ((object)phantomFetterGroupInfos_).GetHashCode();
		num ^= ((object)costCombinationInfos_).GetHashCode();
		num ^= ((object)mainPhantomRecommendInfos_).GetHashCode();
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
		if (Usage != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Usage);
		}
		phantomFetterGroupInfos_.WriteTo(ref output, _repeated_phantomFetterGroupInfos_codec);
		costCombinationInfos_.WriteTo(ref output, _repeated_costCombinationInfos_codec);
		mainPhantomRecommendInfos_.WriteTo(ref output, _repeated_mainPhantomRecommendInfos_codec);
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
		if (Usage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Usage);
		}
		num += phantomFetterGroupInfos_.CalculateSize(_repeated_phantomFetterGroupInfos_codec);
		num += costCombinationInfos_.CalculateSize(_repeated_costCombinationInfos_codec);
		num += mainPhantomRecommendInfos_.CalculateSize(_repeated_mainPhantomRecommendInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomFetterRecommendInfo other)
	{
		if (other != null)
		{
			if (other.Usage != 0)
			{
				Usage = other.Usage;
			}
			phantomFetterGroupInfos_.Add((IEnumerable<PhantomFetterGroupInfo>)other.phantomFetterGroupInfos_);
			costCombinationInfos_.Add((IEnumerable<CostCombinationInfo>)other.costCombinationInfos_);
			mainPhantomRecommendInfos_.Add((IEnumerable<MainPhantomRecommendInfo>)other.mainPhantomRecommendInfos_);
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
			case 16u:
				Usage = input.ReadInt32();
				break;
			case 26u:
				phantomFetterGroupInfos_.AddEntriesFrom(ref input, _repeated_phantomFetterGroupInfos_codec);
				break;
			case 34u:
				costCombinationInfos_.AddEntriesFrom(ref input, _repeated_costCombinationInfos_codec);
				break;
			case 42u:
				mainPhantomRecommendInfos_.AddEntriesFrom(ref input, _repeated_mainPhantomRecommendInfos_codec);
				break;
			}
		}
	}
}
