using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FRActionSelfDefineValue : IMessage<FRActionSelfDefineValue>, IMessage, IEquatable<FRActionSelfDefineValue>, IDeepCloneable<FRActionSelfDefineValue>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnitIncIdFieldNumber = 1;

	private int unitIncId_;

	public const int NFieldNumber = 2;

	private long n_;

	public const int MFieldNumber = 3;

	private long m_;

	public const int PFieldNumber = 4;

	private long p_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnitIncId
	{
		get
		{
			return unitIncId_;
		}
		set
		{
			unitIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long N
	{
		get
		{
			return n_;
		}
		set
		{
			n_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long M
	{
		get
		{
			return m_;
		}
		set
		{
			m_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long P
	{
		get
		{
			return p_;
		}
		set
		{
			p_ = value;
		}
	}

	public static FRActionSelfDefineValue Create()
	{
		return new FRActionSelfDefineValue();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionSelfDefineValue()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionSelfDefineValue(FRActionSelfDefineValue other)
		: this()
	{
		unitIncId_ = other.unitIncId_;
		n_ = other.n_;
		m_ = other.m_;
		p_ = other.p_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionSelfDefineValue Clone()
	{
		return new FRActionSelfDefineValue(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FRActionSelfDefineValue);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FRActionSelfDefineValue other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UnitIncId != other.UnitIncId)
		{
			return false;
		}
		if (N != other.N)
		{
			return false;
		}
		if (M != other.M)
		{
			return false;
		}
		if (P != other.P)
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
		if (UnitIncId != 0)
		{
			num ^= UnitIncId.GetHashCode();
		}
		if (N != 0L)
		{
			num ^= N.GetHashCode();
		}
		if (M != 0L)
		{
			num ^= M.GetHashCode();
		}
		if (P != 0L)
		{
			num ^= P.GetHashCode();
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
		if (UnitIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(UnitIncId);
		}
		if (N != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(N);
		}
		if (M != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(M);
		}
		if (P != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(P);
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
		if (UnitIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnitIncId);
		}
		if (N != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(N);
		}
		if (M != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(M);
		}
		if (P != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(P);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FRActionSelfDefineValue other)
	{
		if (other != null)
		{
			if (other.UnitIncId != 0)
			{
				UnitIncId = other.UnitIncId;
			}
			if (other.N != 0L)
			{
				N = other.N;
			}
			if (other.M != 0L)
			{
				M = other.M;
			}
			if (other.P != 0L)
			{
				P = other.P;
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
			case 8u:
				UnitIncId = input.ReadInt32();
				break;
			case 16u:
				N = input.ReadInt64();
				break;
			case 24u:
				M = input.ReadInt64();
				break;
			case 32u:
				P = input.ReadInt64();
				break;
			}
		}
	}
}
