using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlDamageInfo : IMessage<DangoBrawlDamageInfo>, IMessage, IEquatable<DangoBrawlDamageInfo>, IDeepCloneable<DangoBrawlDamageInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DamagesFieldNumber = 1;

	private static readonly FieldCodec<DangoBrawlDamageSegment> _repeated_damages_codec = FieldCodec.ForMessage<DangoBrawlDamageSegment>(10u, DangoBrawlDamageSegment.Parser);

	private readonly RepeatedField<DangoBrawlDamageSegment> damages_ = new RepeatedField<DangoBrawlDamageSegment>();

	public const int IsCritFieldNumber = 2;

	private bool isCrit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoBrawlDamageSegment> Damages => damages_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCrit
	{
		get
		{
			return isCrit_;
		}
		set
		{
			isCrit_ = value;
		}
	}

	public static DangoBrawlDamageInfo Create()
	{
		return new DangoBrawlDamageInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlDamageInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlDamageInfo(DangoBrawlDamageInfo other)
		: this()
	{
		damages_ = other.damages_.Clone();
		isCrit_ = other.isCrit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlDamageInfo Clone()
	{
		return new DangoBrawlDamageInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlDamageInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlDamageInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!damages_.Equals(other.damages_))
		{
			return false;
		}
		if (IsCrit != other.IsCrit)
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
		num ^= ((object)damages_).GetHashCode();
		if (IsCrit)
		{
			num ^= IsCrit.GetHashCode();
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
		damages_.WriteTo(ref output, _repeated_damages_codec);
		if (IsCrit)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsCrit);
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
		num += damages_.CalculateSize(_repeated_damages_codec);
		if (IsCrit)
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
	public void MergeFrom(DangoBrawlDamageInfo other)
	{
		if (other != null)
		{
			damages_.Add((IEnumerable<DangoBrawlDamageSegment>)other.damages_);
			if (other.IsCrit)
			{
				IsCrit = other.IsCrit;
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
				damages_.AddEntriesFrom(ref input, _repeated_damages_codec);
				break;
			case 16u:
				IsCrit = input.ReadBool();
				break;
			}
		}
	}
}
