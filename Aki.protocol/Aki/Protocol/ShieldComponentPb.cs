using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ShieldComponentPb : IMessage<ShieldComponentPb>, IMessage, IEquatable<ShieldComponentPb>, IDeepCloneable<ShieldComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ShieldInfoPbListFieldNumber = 1;

	private static readonly FieldCodec<ShieldInfoPb> _repeated_shieldInfoPbList_codec = FieldCodec.ForMessage<ShieldInfoPb>(10u, ShieldInfoPb.Parser);

	private readonly RepeatedField<ShieldInfoPb> shieldInfoPbList_ = new RepeatedField<ShieldInfoPb>();

	public const int ShieldValueTotalFieldNumber = 2;

	private int shieldValueTotal_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ShieldInfoPb> ShieldInfoPbList => shieldInfoPbList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShieldValueTotal
	{
		get
		{
			return shieldValueTotal_;
		}
		set
		{
			shieldValueTotal_ = value;
		}
	}

	public static ShieldComponentPb Create()
	{
		return new ShieldComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldComponentPb(ShieldComponentPb other)
		: this()
	{
		shieldInfoPbList_ = other.shieldInfoPbList_.Clone();
		shieldValueTotal_ = other.shieldValueTotal_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldComponentPb Clone()
	{
		return new ShieldComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShieldComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShieldComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!shieldInfoPbList_.Equals(other.shieldInfoPbList_))
		{
			return false;
		}
		if (ShieldValueTotal != other.ShieldValueTotal)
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
		num ^= ((object)shieldInfoPbList_).GetHashCode();
		if (ShieldValueTotal != 0)
		{
			num ^= ShieldValueTotal.GetHashCode();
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
		shieldInfoPbList_.WriteTo(ref output, _repeated_shieldInfoPbList_codec);
		if (ShieldValueTotal != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ShieldValueTotal);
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
		num += shieldInfoPbList_.CalculateSize(_repeated_shieldInfoPbList_codec);
		if (ShieldValueTotal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShieldValueTotal);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShieldComponentPb other)
	{
		if (other != null)
		{
			shieldInfoPbList_.Add((IEnumerable<ShieldInfoPb>)other.shieldInfoPbList_);
			if (other.ShieldValueTotal != 0)
			{
				ShieldValueTotal = other.ShieldValueTotal;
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
				shieldInfoPbList_.AddEntriesFrom(ref input, _repeated_shieldInfoPbList_codec);
				break;
			case 16u:
				ShieldValueTotal = input.ReadInt32();
				break;
			}
		}
	}
}
