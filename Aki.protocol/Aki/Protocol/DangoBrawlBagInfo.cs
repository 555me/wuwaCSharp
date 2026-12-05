using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlBagInfo : IMessage<DangoBrawlBagInfo>, IMessage, IEquatable<DangoBrawlBagInfo>, IDeepCloneable<DangoBrawlBagInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NormalItemsFieldNumber = 1;

	private static readonly FieldCodec<DangoBrawlNormalBagItemInfo> _repeated_normalItems_codec = FieldCodec.ForMessage<DangoBrawlNormalBagItemInfo>(10u, DangoBrawlNormalBagItemInfo.Parser);

	private readonly RepeatedField<DangoBrawlNormalBagItemInfo> normalItems_ = new RepeatedField<DangoBrawlNormalBagItemInfo>();

	public const int BenchItemsFieldNumber = 2;

	private static readonly FieldCodec<DangoBrawlBenchItemInfo> _repeated_benchItems_codec = FieldCodec.ForMessage<DangoBrawlBenchItemInfo>(18u, DangoBrawlBenchItemInfo.Parser);

	private readonly RepeatedField<DangoBrawlBenchItemInfo> benchItems_ = new RepeatedField<DangoBrawlBenchItemInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoBrawlNormalBagItemInfo> NormalItems => normalItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoBrawlBenchItemInfo> BenchItems => benchItems_;

	public static DangoBrawlBagInfo Create()
	{
		return new DangoBrawlBagInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagInfo(DangoBrawlBagInfo other)
		: this()
	{
		normalItems_ = other.normalItems_.Clone();
		benchItems_ = other.benchItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagInfo Clone()
	{
		return new DangoBrawlBagInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlBagInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlBagInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!normalItems_.Equals(other.normalItems_))
		{
			return false;
		}
		if (!benchItems_.Equals(other.benchItems_))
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
		num ^= ((object)normalItems_).GetHashCode();
		num ^= ((object)benchItems_).GetHashCode();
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
		normalItems_.WriteTo(ref output, _repeated_normalItems_codec);
		benchItems_.WriteTo(ref output, _repeated_benchItems_codec);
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
		num += normalItems_.CalculateSize(_repeated_normalItems_codec);
		num += benchItems_.CalculateSize(_repeated_benchItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlBagInfo other)
	{
		if (other != null)
		{
			normalItems_.Add((IEnumerable<DangoBrawlNormalBagItemInfo>)other.normalItems_);
			benchItems_.Add((IEnumerable<DangoBrawlBenchItemInfo>)other.benchItems_);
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
				normalItems_.AddEntriesFrom(ref input, _repeated_normalItems_codec);
				break;
			case 18u:
				benchItems_.AddEntriesFrom(ref input, _repeated_benchItems_codec);
				break;
			}
		}
	}
}
